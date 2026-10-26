using UnityEngine;
using System.Collections;
using TMPro;

public class enemyScript : MonoBehaviour
{
    public PhotonView photonView;
    public SpriteRenderer spriteRenderer;
    public Sprite state1;
    public Sprite state2;
    public Sprite glitchSprite;
    public double damage;
    public float detectDistance;
    public float speed;
    public double health;
    public double maxHealth;
    public AudioSource audioSource;
    public AudioClip hurtSound;
    public AudioClip biteSound;
    public AudioClip deathSound;
    public AudioClip idleSound;
    public AudioClip glitchSound;
    public GameObject[] bloodEffects;
    public GameObject deathParticles;
    public GameObject damagePopupText;
    public Transform HPbar;
    public GameObject biteEffect;

    private double lastBiteTime;
    private bool touching = false;
    public GameObject target;
    private GameObject[] players;
    private bool healthUpdated = false;
    private bool maxHealthUp = false;
    private Vector3 originalScale;
    private bool knockBack = false;
    private float knockBackTime = 0;
    private Vector2 knockBackPos;
    private float knockBackAmount;
    private float originalVolume;
    private Vector3 movementBias = new Vector3(0, 0, 1);
    private float distanceFromTarget;
    private bool glitch = false; //monster is able to glitch
    private bool glitched = false; //monster is currently in glitch mode
    private float glitchTime = 0;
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
        lastBiteTime = Time.deltaTime;

        health = maxHealth;
        speed = (float)(speed / (maxHealth / 65));
        originalSpeed = speed;
        damage = damage * (maxHealth / 30);
        knockBackAmount = (float)(100 / maxHealth) / 1.5f;

        transform.localScale = new Vector3((float)(maxHealth / 50) * transform.localScale.x, (float)(maxHealth / 50) * transform.localScale.y, 1);
        originalScale = transform.localScale;
        
        movementBias = new Vector3(Random.Range(-2.5f, 2.5f), Random.Range(-2.5f, 2.5f), 1);
        targetBias = new Vector3(Random.Range(-25f, 25f), Random.Range(-25f, 25f), 1);

        //decide if monster is able to glitch
        if (Random.Range(0, 10) == 0)
            glitch = true;

        StartCoroutine(findTarget());
        StartCoroutine(moveToTarget());
        StartCoroutine(animate());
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

    private IEnumerator animate()
    {
        if (spriteRenderer.isVisible) //if enemy is in view
        {
            if (!glitched || Time.time > (glitchTime + 1f)) //if not currently glitching or finished glitching
            {
                if (Time.time > (glitchTime + 1f)) //if glitch finished
                    glitched = false;

                //animate
                if (spriteRenderer.sprite.Equals(state1))
                {
                    if ((Time.time - lastBiteTime) >= Random.Range(0.15f, 2f))
                    {
                        lastBiteTime = Time.time;
                        spriteRenderer.sprite = state2;
                        if (touching)
                        {
                            if (target != null && target.transform.parent != null)
                            {
                                //on bite
                                transform.localScale *= 1.25f; //make enemy bigger
                                PlaySound(biteSound, pitch: (float)(1 / (maxHealth / 50)));

                                //bite effect
                                GameObject bite = Instantiate(biteEffect);
                                bite.transform.localRotation = transform.localRotation;
                                bite.transform.position = transform.position + transform.right * 0.5f;
                                bite.transform.localScale = transform.localScale * 1.5f;
                                
                                StartCoroutine(playIdleSound());

                                //deal damage
                                target.transform.root.gameObject.GetComponent<playerScript>().takeDamage(gameObject.tag, damage);
                            }
                        }
                    }
                    else
                    {
                        if (transform.localScale.x < originalScale.x * 1.3f)
                            transform.localScale *= 1.015f;
                    }
                }
                else if ((Time.time - lastBiteTime) >= 0.5f)
                {
                    lastBiteTime = Time.time;
                    spriteRenderer.sprite = state1;
                }
                else if (transform.localScale.x > originalScale.x)
                {
                    transform.localScale /= 1.006f;
                }

                yield return new WaitForEndOfFrame();
                StartCoroutine(animate());
            }
            else
            {
                yield return new WaitForSeconds(0.1f);
                StartCoroutine(animate());
            }
        }
        else
        {
            yield return new WaitForSeconds(1f);
            StartCoroutine(animate());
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
            Vector3 targetPos;
            float newDetectDistance = detectDistance;
            distanceFromTarget = (target.transform.position - transform.position).sqrMagnitude;
            newDetectDistance += (target.transform.root.GetComponent<playerScript>().spentPoints / 2);

            if (target.activeSelf) //if target not invisible
            {
                if (distanceFromTarget < newDetectDistance) //if target inside detection range
                {
                    rotateToTarget();

                    if (!knockBack && !touching)
                    {
                        //move more accurately towards the player as he gets closer
                        if (distanceFromTarget < 4f)
                            targetPos = target.transform.position;
                        else if (distanceFromTarget < 7f)
                            targetPos = target.transform.position + (movementBias / 4f);
                        else if (distanceFromTarget < 13f)
                            targetPos = target.transform.position + (movementBias / 3f);
                        else
                            targetPos = target.transform.position + movementBias;

                        targetPos = CheckPath(targetPos);

                        transform.position = Vector2.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);

                        if (!glitched) //if monster is not currently glitching
                        {
                            //if monster is able to glitch and is in target range
                            if (glitch && distanceFromTarget < 15f)
                            {
                                //glitch monster
                                GlitchMonster();
                            }
                        }
                    }

                    //check if touching the target
                    if ((target.transform.position - transform.position).sqrMagnitude > 2)
                    {
                        touching = false;
                    }

                    yield return new WaitForEndOfFrame();
                    StartCoroutine(moveToTarget());
                }
                else //target is outside detection range
                {
                    targetPos = target.transform.position + movementBias;
                    targetPos = CheckPath(targetPos);

                    transform.position = Vector2.MoveTowards(transform.position, targetPos + targetBias, speed * 8f * Time.deltaTime);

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

    //set rotation to face target
    private void rotateToTarget()
    {
        Vector3 vectorToTarget = target.transform.position - transform.position;
        float angle = Mathf.Atan2(vectorToTarget.y, vectorToTarget.x) * Mathf.Rad2Deg;
        Quaternion q = Quaternion.AngleAxis(angle, Vector3.forward);
        transform.rotation = Quaternion.Slerp(transform.rotation, q, Time.deltaTime * 2.5f);
    }

    //glitch monster
    private void GlitchMonster()
    {
        glitch = false;
        glitched = true;
        glitchTime = Time.time;
        spriteRenderer.sprite = glitchSprite;
        PlaySound(glitchSound, volume: originalVolume / 3f);
        StartCoroutine(playIdleSound());
        transform.position = target.transform.position - target.transform.up.normalized;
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
            PlaySound(hurtSound, pitch: (float)(2 / (maxHealth / 50)));
            StartCoroutine(playIdleSound());

            //enable knockback
            StartCoroutine(Knockback());

            //draw blood
            int rnd = 1;
            if (Application.platform == RuntimePlatform.Android)
                rnd = Random.Range(1, 3); //reduce amount of blood on mobile
            if (rnd == 1)
            {
                GameObject newBloodEffect = bloodEffects[Random.Range(0, bloodEffects.Length - 1)];
                Vector3 rot = transform.rotation.eulerAngles;
                Vector3 bloodRot = newBloodEffect.transform.rotation.eulerAngles;
                rot = new Vector3(rot.z + bloodRot.x, -90, 90);
                GameObject newObj = Instantiate(newBloodEffect, transform.position - transform.right / 2f, Quaternion.Euler(rot));
                newObj.transform.localScale *= 1 + (float)((maxHealth - 20) * 0.01f) + Random.Range(-0.15f, 0.15f);
            }

            //reduce health
            health -= damage;

            //blink to white sprite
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

            //check if dead
            if (health <= 0)
                Death();
        }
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

    private IEnumerator BlinkSprite()
    {
        spriteRenderer.enabled = false;
        transform.GetChild(1).gameObject.SetActive(true);

        yield return new WaitForSeconds(0.12f);

        spriteRenderer.enabled = true;
        transform.GetChild(1).gameObject.SetActive(false);
    }

    public void Death()
    {
        //apply hitstop
        if (photonView.isMine)
            GlobalEffects.instance.HitStop();

        //drop points
        drop();

        //play death sound
        PlaySound(deathSound, pitch:(float)(2 / (maxHealth / 50)));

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
        GetComponent<CircleCollider2D>().enabled = false;
        StartCoroutine(checkDeath());
    }

    //destroy the object after the current sound effect ended
    private IEnumerator checkDeath()
    {
        //if no sound is playing
        if (!audioSource.isPlaying)
        {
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
            for (int i = 0; i < Random.Range(1, 4); i++)
                PhotonNetwork.Instantiate("pointDrop", new Vector2(transform.position.x + Random.Range(-0.15f, 0.15f), transform.position.y + Random.Range(-0.15f, 0.15f)), transform.rotation, 0);
        }
    }

    private void OnCollisionEnter2D(Collision2D coll)
    {
        if (coll.gameObject == target)
        {
            touching = true;
        }
    }

    private void OnCollisionExit2D(Collision2D coll)
    {
        if (coll.gameObject == target)
        {
            touching = false;
        }
    }

    [PunRPC]
    private void destroy()
    {
        if (photonView.isMine)
            PhotonNetwork.Destroy(gameObject);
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
                speed = (float)(3 / (maxHealth / 50));
                damage = 10 * (maxHealth / 30);
                if (!healthUpdated)
                {
                    healthUpdated = true;
                    health = maxHealth;
                }
                //transform.localScale = new Vector3((float)(maxHealth / 50), (float)(maxHealth / 50), 1);
                //new
                transform.localScale = new Vector3((float)(maxHealth / 50) * transform.localScale.x, (float)(maxHealth / 50) * transform.localScale.y, 1);
                maxHealthUp = true;
            }
        }
    }
}