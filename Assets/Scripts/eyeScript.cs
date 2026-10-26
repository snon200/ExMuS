using UnityEngine;
using System.Collections;
using TMPro;

public class eyeScript : MonoBehaviour
{
    public PhotonView photonView;
    public SpriteRenderer spriteRenderer;
    public SpriteRenderer shadowRenderer;
    public Sprite state1;
    public Sprite state2;
    public Sprite blinkSprite;
    public Sprite shootSprite;
    public double damage;
    public int detectDistance;
    public float speed;
    public double health;
    public double maxHealth;
    public double shootDistance;
    public double walkDistance;
    public AudioSource audioSource;
    public AudioClip hurtSound;
    public AudioClip shootSound;
    public AudioClip deathSound;
    public AudioClip idleSound;
    public GameObject[] bloodEffects;
    public GameObject deathParticles;
    public GameObject damagePopupText;
    public ParticleSystem shootParticles;
    public Transform HPbar;

    public GameObject target;
    private GameObject[] players;
    
    private bool healthUpdated = false;
    private bool maxHealthUp = false;
    private Vector3 targetPosition;
    private Quaternion targetRotation;
    private bool knockBack = false;
    private float knockBackTime = 0;
    private Vector2 knockBackPos;
    private float knockBackAmount;
    private float originalVolume;
    private Vector3 originalScale;
    private float originalSpeed;
    private float shootTime = 0;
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

        speed = (float)(speed / (maxHealth / 50));
        originalSpeed = speed;
        damage = damage * (maxHealth / 50);
        walkDistance = 15 * (maxHealth / 75);
        shootDistance = walkDistance + 5;
        knockBackAmount = (float)(100 / maxHealth) / 1.2f;

        transform.localScale = new Vector3((float)(maxHealth / 50), (float)(maxHealth / 50), 1);
        originalScale = transform.localScale;

        targetBias = new Vector3(Random.Range(-25f, 25f), Random.Range(-25f, 25f), 1);

        StartCoroutine(findTarget());
        StartCoroutine(shoot());
        StartCoroutine(animate());
        StartCoroutine(blink());
        
        StartCoroutine(moveToTarget());
        StartCoroutine(AnimSizeChange());
    }

    private bool changeAnim = false;
    private IEnumerator AnimSizeChange()
    {
        if (spriteRenderer.isVisible)
        {
            if (changeAnim)
            {
                transform.localScale = transform.localScale * 1.005f;
                if (transform.localScale.x > originalScale.x * 1.2f)
                    changeAnim = false;
            }
            else
            {
                transform.localScale = transform.localScale / 1.005f;
                if (transform.localScale.x < originalScale.x * 0.8)
                    changeAnim = true;
            }

            yield return new WaitForEndOfFrame();
            StartCoroutine(AnimSizeChange());
        }
        else
        {
            yield return new WaitForSeconds(1f);
            StartCoroutine(AnimSizeChange());
        }
    }

    IEnumerator shoot()
    {
        if (spriteRenderer.isVisible && target != null)
        {
            //if target is active and not knocked back and in shooting range
            if (target.activeSelf && !knockBack && (target.transform.position - transform.position).sqrMagnitude < shootDistance)
            {
                shootTime = Time.time;
                shootParticles.Play();

                //play shooting sound effect
                PlaySound(shootSound, pitch: (float)(0.5f / (maxHealth / 50)), volume: originalVolume / 2f);
                StartCoroutine(playIdleSound());

                //set shoot sprite
                spriteRenderer.sprite = shootSprite;
                shadowRenderer.sprite = shootSprite;

                //spawn new shot
                GameObject newShot = PhotonNetwork.Instantiate("eyeShot", transform.position, transform.rotation, 0);
                newShot.GetComponent<eyeShotScript>().damage = damage;
            }

            yield return new WaitForSeconds(1f);
            StartCoroutine(shoot());
        }
        else
        {
            yield return new WaitForSeconds(2f);
            StartCoroutine(shoot());
        }
    }

    IEnumerator animate()
    {
        if (spriteRenderer.isVisible)
        {
            if (Time.time > (shootTime + 0.5f)) //if finished shooting
            {
                if (spriteRenderer.sprite == state1)
                {
                    spriteRenderer.sprite = state2; //set body sprite
                    shadowRenderer.sprite = state2; //set shadow sprite
                }
                else
                {
                    spriteRenderer.sprite = state1; //set body sprite
                    shadowRenderer.sprite = state1; //set shadow sprite
                }
            }

            yield return new WaitForSeconds(Random.Range(0.1f, 0.15f));
            StartCoroutine(animate());
        }
        else
        {
            yield return new WaitForSeconds(1f);
            StartCoroutine(animate());
        }
    }

    IEnumerator blink()
    {
        if (spriteRenderer.isVisible)
        {
            if (spriteRenderer.sprite == state1)
            {
                if (Random.Range(0, 3) == 0)
                {
                    spriteRenderer.sprite = blinkSprite;
                    yield return new WaitForSeconds(0.1f);
                    StartCoroutine(blink());
                }
                else
                {
                    yield return new WaitForSeconds(0.2f);
                    StartCoroutine(blink());
                }
            }
            else if (spriteRenderer.sprite == blinkSprite)
            {
                spriteRenderer.sprite = state1;
                yield return new WaitForSeconds(0.2f);
                StartCoroutine(blink());
            }
            else
            {
                yield return null;
                StartCoroutine(blink());
            }
        }
        else
        {
            yield return new WaitForSeconds(1f);
            StartCoroutine(blink());
        }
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

            if (knockBackTime == 0) //if knock back just started
                knockBackPos = transform.position - ((target.transform.position - transform.position).normalized * knockBackAmount); //set knock back position

            knockBackTime += 6f * Time.deltaTime;

            transform.position = Vector2.Lerp(transform.position, knockBackPos, 6f * Time.deltaTime);

            yield return new WaitForEndOfFrame();
            StartCoroutine(Knockback());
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

    private IEnumerator moveToTarget()
    {
        if (target != null)
        {
            if (target.activeSelf) //if target is visible
            {
                float distanceFromTarget = (target.transform.position - transform.position).sqrMagnitude;
                float newDetectDistance = detectDistance;
                newDetectDistance += (target.transform.parent.GetComponent<playerScript>().spentPoints / 2);

                if (distanceFromTarget < newDetectDistance) //inside detection range
                {
                    rotateToTarget();
                    
                    if ((target.transform.position - transform.position).sqrMagnitude > walkDistance && !knockBack) //inside walk range and not knocked back
                        transform.position = Vector2.MoveTowards(transform.position, target.transform.position, speed * Time.deltaTime);

                    yield return new WaitForEndOfFrame();
                    StartCoroutine(moveToTarget());
                }
                else //outside detection range
                {
                    transform.position = Vector2.MoveTowards(transform.position, target.transform.position + targetBias, speed * 8f * Time.deltaTime);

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

    private void rotateToTarget()
    {
        Vector3 vectorToTarget = target.transform.position - transform.position;
        float angle = Mathf.Atan2(vectorToTarget.y, vectorToTarget.x) * Mathf.Rad2Deg + 90;
        targetRotation = Quaternion.AngleAxis(angle, Vector3.forward);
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

            //play hurt sound effect
            PlaySound(hurtSound, pitch: (float)(3 / (maxHealth / 50)));
            StartCoroutine(playIdleSound());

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
        PlaySound(deathSound, pitch:(float)(3 / (maxHealth / 50)));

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
        GetComponent<PolygonCollider2D>().enabled = false;
        StartCoroutine(checkDeath());
    }

    //destroy the object after the current sound effect ended
    private IEnumerator checkDeath()
    {
        Debug.Log("checkDeath");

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
            Debug.Log("not dead yet");
            yield return new WaitForEndOfFrame();
            StartCoroutine(checkDeath());
        }
    }

    //play idle sound after the current sound effect ended
    private IEnumerator playIdleSound()
    {
        if (!audioSource.isPlaying && audioSource.clip != deathSound) //if not playing any sound effect and not dead
        {
            PlaySound(idleSound, loop: true, volume: originalVolume / 5f); //play idle sound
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
            for (int i = 0; i < Random.Range(2, 5); i++)
                PhotonNetwork.Instantiate("pointDrop", new Vector2(transform.position.x + Random.Range(-0.15f, 0.15f), transform.position.y + Random.Range(-0.15f, 0.15f)), transform.rotation, 0);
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
        speed = (float)(3 / (maxHealth / 50));
        damage = 10 * (maxHealth / 50);
        if (!healthUpdated)
        {
            healthUpdated = true;
            health = maxHealth;
        }
        transform.localScale = new Vector3((float)(maxHealth / 25), (float)(maxHealth / 25), 1);
        originalScale = transform.localScale;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.tag.Equals("wall"))
            Physics2D.IgnoreCollision(collision.collider, GetComponent<PolygonCollider2D>());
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