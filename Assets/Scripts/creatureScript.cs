using UnityEngine;
using System.Collections;
using TMPro;

public class creatureScript : MonoBehaviour
{
    public PhotonView photonView;
    public SpriteRenderer spriteRenderer;
    public Sprite state1;
    public Sprite state2;
    public double damage;
    public int detectDistance;
    public float speed;
    public double health;
    public double maxHealth;
    public double jumpDistance;
    public AudioSource audioSource;
    public AudioClip hurtSound;
    public AudioClip biteSound;
    public AudioClip deathSound;
    public AudioClip idleSound;
    public GameObject[] bloodEffects;
    public GameObject deathParticles;
    public GameObject damagePopupText;
    public GameObject trailRendererObject;
    public Transform HPbar;

    public GameObject target;
    private GameObject[] players;
    private bool healthUpdated = false;
    private bool maxHealthUp = false;
    private Vector3 originalScale;
    private bool jumped = false;
    private Vector3 targetPosition;
    private float jumpTime = 1.5f;
    private Quaternion targetRotation;
    private bool knockBack = false;
    private float knockBackTime = 0;
    private Vector2 knockBackPos;
    private float knockBackAmount;
    private float damageTime = 0;
    private float originalVolume;
    private float originalSpeed;
    private Vector3 targetBias = new Vector3(0, 0, 1);
    private int lastDamagedBulletID = 0;

    private void Start()
    {
        if (GameObject.Find("NETWORK_SCRIPTS").GetComponent<roomMan>().sfx)
        {
            originalVolume = GameObject.Find("NETWORK_SCRIPTS").GetComponent<roomMan>().sfxVolume;

            audioSource.enabled = true;
        }
        else
        {
            audioSource.enabled = false;
        }
        StartCoroutine(playIdleSound());

        players = GameObject.FindGameObjectsWithTag("Player");
        health = maxHealth;
        
        speed = (float)(speed / (maxHealth / 25));
        originalSpeed = speed;
        damage = damage * (maxHealth / 50);
        jumpDistance = 15 * (maxHealth / 50);
        knockBackAmount = (float)(100 / maxHealth) / 1.8f;

        //set scale relative to max health
        transform.localScale = new Vector3((float)(maxHealth / 30), (float)(maxHealth / 30), 1);
        originalScale = transform.localScale;

        //set hp bar position relative to max health
        HPbar.position = new Vector3(HPbar.position.x, HPbar.position.y - (0.4f * (float)(maxHealth / 100)), 0);

        targetBias = new Vector3(Random.Range(-25f, 25f), Random.Range(-25f, 25f), 1);

        StartCoroutine(findTarget());
        StartCoroutine(moveToTarget());
        StartCoroutine(jump());
    }

    //play sound clip
    private void PlaySound(AudioClip audioClip, float volume = 0, float pitch = 1, bool loop = false)
    {
        if (volume == 0)
            volume = originalVolume;

        audioSource.loop = loop;
        audioSource.volume = volume;
        audioSource.pitch = pitch;
        audioSource.clip = audioClip;
        audioSource.Play();
    }

    private IEnumerator Knockback()
    {
        if (knockBackTime >= 1f) //knock back finished
        {
            knockBack = false;
            knockBackTime = 0;

            yield break;
        }
        else //knock back not finished
        {
            knockBack = true;
            if (knockBackTime == 0 && !jumped) //if knock back just started
                knockBackPos = transform.position - ((target.transform.position - transform.position).normalized * knockBackAmount); //set knock back position

            float knockbackTimeDiff = 6f;
            if (jumped) //if currently jumping
            {
                //speed up knock back
                knockbackTimeDiff = 20f;
                knockBackPos = transform.position - ((target.transform.position - transform.position).normalized * (knockBackAmount / 3f));

                //recalculate target position and rotation
                rotateToTarget(instant: true);
                targetPosition = target.transform.position - transform.up * 15f;
            }

            knockBackTime += knockbackTimeDiff * Time.deltaTime;
            transform.position = Vector2.Lerp(transform.position, knockBackPos, 6f * Time.deltaTime);

            yield return new WaitForEndOfFrame();
            StartCoroutine(Knockback());
        }
    }

    private IEnumerator jump()
    {
        if (spriteRenderer.isVisible && target != null && target.activeSelf)
        {
            if ((target.transform.position - transform.position).sqrMagnitude <= (jumpDistance + 1f)) //inside jump range
            {
                if (jumpTime >= Random.Range(4.5f, 5.5f) && !jumped) //if able to jump again
                {
                    //start jump
                    jumped = true;
                    jumpTime = 0;
                    targetPosition = target.transform.position - transform.up * 15f;

                    trailRendererObject.SetActive(true);
                }
                else if (jumpTime <= 1.2f && jumped) //if currently jumping
                {
                    transform.position = Vector2.Lerp(transform.position, targetPosition, Time.fixedDeltaTime * Random.Range(0.35f, 0.45f));
                    jumped = true;

                    if (transform.localScale.y < originalScale.y + 0.1f)
                        transform.localScale = new Vector2(transform.localScale.x, transform.localScale.y + 0.05f);

                    spriteRenderer.sprite = state1;
                    transform.localScale *= 1.005f;

                    if ((targetPosition - transform.position).sqrMagnitude <= 0.5f)
                    {
                        jumped = false;
                    }
                }
                else //if finished jumping
                {
                    jumped = false;
                    if (transform.localScale.y > originalScale.y - 0.4f)
                        transform.localScale = new Vector2(transform.localScale.x, transform.localScale.y - 0.005f);

                    trailRendererObject.SetActive(false);
                }

                jumpTime += Time.fixedDeltaTime * Random.Range(1.25f, 1.35f);
            }

            //animate sprites if not jumping
            if (!jumped)
            {
                spriteRenderer.sprite = state2;
                if (transform.localScale.x > originalScale.x)
                {
                    transform.localScale /= 1.005f;
                }
            }

            yield return new WaitForEndOfFrame();
            StartCoroutine(jump());
        }
        else
        {
            yield return new WaitForSeconds(1f);
            StartCoroutine(jump());
        }
    }

    IEnumerator findTarget()
    {
        //if enemy is in view or target not found yet
        if (spriteRenderer.isVisible || target == null)
        {
            photonView.RPC("UpdateTargetRPC", PhotonTargets.All, "");

            yield return new WaitForSeconds(1f);
            StartCoroutine(findTarget());
        }
        else
        {
            yield return new WaitForSeconds(5f);

            photonView.RPC("UpdateTargetRPC", PhotonTargets.All, "");

            StartCoroutine(findTarget());
        }
    }

    [PunRPC]
    private void UpdateTargetRPC(string newTarget)
    {
        //set specific target
        if (!newTarget.Equals(""))
        {
            target = GameObject.Find(newTarget).transform.Find("body").gameObject;
            return;
        }

        //search for new target
        players = GameObject.FindGameObjectsWithTag("Player");
        foreach (GameObject player in players)
        {
            if (!player.GetComponent<playerScript>().invisible)
            {
                Transform body = player.transform.Find("body");
                //Debug.Log("distance from " + player.name + " is " + (body.position - transform.position).sqrMagnitude.ToString());

                if (target == null) //if target not set yet
                {
                    target = body.gameObject;
                }
                else if (target != body.gameObject &&
                    ((body.position - transform.position).sqrMagnitude < (target.transform.position - transform.position).sqrMagnitude)) //if old target is farther than new target
                {
                    target = body.gameObject; //set new target
                }
            }
        }

        //scale speed with target's points
        if (target != null)
        {
            int targetPoints = target.transform.root.GetComponent<playerScript>().spentPoints;

            speed = originalSpeed + (targetPoints / 150);
        }
    }

    private Vector3 targetPos;
    private IEnumerator moveToTarget()
    {
        if (target != null)
        {
            spriteRenderer.sprite = state2;
            float distanceFromTarget = (target.transform.position - transform.position).sqrMagnitude;
            float newDetectDistance = detectDistance;
            newDetectDistance += (target.transform.parent.GetComponent<playerScript>().spentPoints / 2);

            if (target.activeSelf) //if target not invisible
            {
                if (distanceFromTarget < newDetectDistance) //inside detection range
                {
                    if (!jumped)
                        rotateToTarget();

                    targetPos = CheckPath(target.transform.position);

                    if ((target.transform.position - transform.position).sqrMagnitude >= (jumpDistance - 2f) && !knockBack) //outside jump range
                        transform.position = Vector2.MoveTowards(transform.position, targetPos, speed * Time.deltaTime); //move towards player

                    yield return new WaitForEndOfFrame();
                    StartCoroutine(moveToTarget());
                }
                else //outside detection range
                {
                    targetPos = CheckPath(target.transform.position);

                    transform.position = Vector2.MoveTowards(transform.position, targetPos + targetBias, speed * 8f * Time.deltaTime); //move towards player

                    yield return new WaitForSeconds(1f);
                    StartCoroutine(moveToTarget());
                }
            }
            else //target is invisible
            {
                yield return new WaitForSeconds(0.5f);
                StartCoroutine(moveToTarget());
            }
        }
        else //target not found
        {
            yield return new WaitForSeconds(1f);
            StartCoroutine(moveToTarget());
        }
    }

    //check if path to target is clear otherwise return new target
    private Vector3 CheckPath(Vector3 targetPos)
    {
        //check collision with raycast
        RaycastHit2D hit = Physics2D.Raycast(transform.position, ((Vector2)(targetPos - transform.position)).normalized, 5f);
        Debug.DrawRay(transform.position, ((Vector2)(targetPos - transform.position)).normalized, Color.red, 1f);

        if (hit.collider != null && hit.collider.tag.Equals("wall")) //if wall is in the way
            return transform.position * 5f; //try to move to the side

        return targetPos;
    }

    private void rotateToTarget(bool instant = false)
    {
        //calculate target rotation
        Vector3 vectorToTarget = target.transform.position - transform.position;
        float angle = Mathf.Atan2(vectorToTarget.y, vectorToTarget.x) * Mathf.Rad2Deg + 90;
        targetRotation = Quaternion.AngleAxis(angle, Vector3.forward);

        if (instant) //rotate instantly
            transform.rotation = targetRotation;
        else //rotate gradually
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
    }

    public void takeDamage(GameObject obj, double damage, int bulletID)
    {
        Debug.Log("newBulletID - " + bulletID);
        Debug.Log("lastDamagedBulletID - " + lastDamagedBulletID);

        if (!bulletID.Equals(lastDamagedBulletID)) //if bullet didn't already damage this monster
        {
            lastDamagedBulletID = bulletID; //update id of the last bullet hit

            if (obj != null)
                photonView.RPC("UpdateTargetRPC", PhotonTargets.All, obj.name);
                //target = obj.transform.Find("body").gameObject;

            //play hurt sound
            PlaySound(hurtSound, pitch: (float)(3 / (maxHealth / 25)));
            StartCoroutine(playIdleSound());

            //knock back
            StartCoroutine(Knockback());

            //show blood effects
            int rnd = 1;
            if (Application.platform == RuntimePlatform.Android)
                rnd = Random.Range(1, 3);
            if (rnd == 1)
            {
                GameObject newBloodEffect = bloodEffects[Random.Range(0, bloodEffects.Length - 1)];
                Vector3 rot = transform.rotation.eulerAngles;
                Vector3 bloodRot = newBloodEffect.transform.rotation.eulerAngles;
                rot = new Vector3(rot.z, -90, 90);
                GameObject newObj = Instantiate(newBloodEffect, transform.position + transform.up / 2f, Quaternion.Euler(rot));
                newObj.transform.localScale *= 1 + (float)((maxHealth - 20) * 0.01f) + Random.Range(-0.15f, 0.15f);
            }

            health -= damage;

            StartCoroutine(BlinkSprite());

            //spawn damage popup text
            GameObject popupText = damagePopupText;
            popupText.GetComponent<TextMeshPro>().text = damage.ToString("0");
            popupText.GetComponent<TextMeshPro>().fontSize = (float)(damage / 5f);
            Instantiate(popupText, transform.position, Quaternion.Euler(0, 0, Random.Range(-15, 15)));

            //show hp bar
            if (showingHpBar)
                StopCoroutine(ShowHpBarCoroutine);
            ShowHpBarCoroutine = StartCoroutine(ShowHpBar());

            if (health <= 0)
                Death();
        }
    }

    private IEnumerator BlinkSprite()
    {
        spriteRenderer.enabled = false;
        transform.GetChild(1).gameObject.SetActive(true);

        yield return new WaitForSeconds(0.12f);

        spriteRenderer.enabled = true;
        transform.GetChild(1).gameObject.SetActive(false);
    }

    private Coroutine ShowHpBarCoroutine;
    private bool showingHpBar = false;
    private IEnumerator ShowHpBar()
    {
        showingHpBar = true;
        HPbar.parent.gameObject.SetActive(true);
        HPbar.GetChild(0).localScale = new Vector3((float)health / (float)maxHealth, HPbar.GetChild(0).localScale.y, 1);

        yield return new WaitForSeconds(3f);

        showingHpBar = false;
        HPbar.parent.gameObject.SetActive(false);
    }

    public void Death()
    {
        if (photonView.isMine)
            GlobalEffects.instance.HitStop();

        //drop points
        drop();

        //play death sound
        PlaySound(deathSound, pitch:(float)(3 / (maxHealth / 25)));

        //spawn death particles
        Instantiate(deathParticles, transform.position, Quaternion.identity);

        //shake player screen
        try
        {
            target.transform.parent.GetComponent<playerScript>().cameraShake.shakeDuration = 0.7f * (float)(maxHealth / 50f);
            target.transform.parent.GetComponent<playerScript>().Kills++;
        }
        catch (System.Exception ex)
        {
            Debug.Log("Error camera shake: " + ex.ToString());
        }

        //destroy object
        transform.localScale = new Vector3(0, 0, 0);
        GetComponent<BoxCollider2D>().enabled = false;
        StartCoroutine(checkDeath());
    }

    //destroy the object after the current sound effect ended
    private IEnumerator checkDeath()
    {
        //if no sound is playing
        if (!audioSource.isPlaying)
        {
            Debug.Log("died");
            //if object is supposed to die
            photonView.RPC("destroy", PhotonTargets.All); //destroy the object

            yield break;
        }
        else
        {
            yield return new WaitForEndOfFrame();
            StartCoroutine(checkDeath());
        }
    }

    //play idle sound after the current sound effect ended
    private IEnumerator playIdleSound()
    {
        if (!audioSource.isPlaying && audioSource.clip != deathSound) //if not playing any sound effect and not dead
        {
            PlaySound(idleSound, volume: (originalVolume / 7f), loop: true); //play idle sound
            yield break;
        }
        else
        {
            yield return new WaitForSeconds(0.1f);
            StartCoroutine(playIdleSound());
        }
    }
    
    private void drop()
    {
        if (photonView.isMine)
        {
            Random.InitState(System.DateTime.Now.Millisecond);
            for (int i = 0; i < Random.Range(2, 4); i++)
                PhotonNetwork.Instantiate("pointDrop", new Vector2(transform.position.x + Random.Range(-0.15f, 0.15f), transform.position.y + Random.Range(-0.15f, 0.15f)), transform.rotation, 0);
        }
    }

    private void OnCollisionEnter2D(Collision2D coll)
    {
        if (coll.gameObject == target && target.transform.parent != null)
        {
            if (Time.time >= (damageTime + 0.5f) && spriteRenderer.sprite == state1)
            {
                damageTime = Time.time;

                //play bite sound
                PlaySound(biteSound, pitch:(float)(2 / (maxHealth / 25)));
                StartCoroutine(playIdleSound());

                target.transform.parent.gameObject.GetComponent<playerScript>().takeDamage(gameObject.tag, damage);
            }
        }
    }

    [PunRPC]
    private void destroy()
    {
        if (photonView.isMine)
            PhotonNetwork.Destroy(gameObject);
    }

    private void updateMaxHealth()
    {
        speed = (float)(4 / (maxHealth / 25));
        damage = 15 * (maxHealth / 50);
        if (!healthUpdated)
        {
            healthUpdated = true;
            health = maxHealth;
        }
        transform.localScale = new Vector3((float)(maxHealth / 30), (float)(maxHealth / 30), 1);
    }

    private void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        if (stream.isWriting)
        {
            stream.SendNext(maxHealth);
        }
        else
        {
            maxHealth = (double)stream.ReceiveNext();
            if (!maxHealthUp)
            {
                updateMaxHealth();
                maxHealthUp = true;
            }
        }
    }
}