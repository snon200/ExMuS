using UnityEngine;
using System.Collections;

public class eyeShotScript : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip hitSound;
    public float destroyTime;
    public float speed;
    public double damage;

    [SerializeField] private SpriteRenderer spriteRenderer;
    private bool damageUp = false;
    private Vector3 originalScale;

    private void Start()
    {
        if (GameObject.Find("NETWORK_SCRIPTS").GetComponent<roomMan>().sfx)
            audioSource.volume = GameObject.Find("NETWORK_SCRIPTS").GetComponent<roomMan>().sfxVolume / 3f;

        transform.localScale *= (float)(damage / 15);
        originalScale = transform.localScale;

        StartCoroutine(die());
        StartCoroutine(AnimateSizeChange());
    }
    
    private void Update()
    {
        transform.position -= transform.up * Time.deltaTime * speed;
    }

    private bool changeAnim = false;
    private IEnumerator AnimateSizeChange()
    {
        if (changeAnim)
        {
            transform.localScale = transform.localScale * 1.02f;
            if (transform.localScale.x > originalScale.x * 1.3f)
                changeAnim = false;
        }
        else
        {
            transform.localScale = transform.localScale / 1.02f;
            if (transform.localScale.x < originalScale.x * 0.7)
                changeAnim = true;
        }

        yield return new WaitForEndOfFrame();
        StartCoroutine(AnimateSizeChange());
    }

    private IEnumerator die()
    {
        yield return new WaitForSeconds(destroyTime);

        Destroy(gameObject);
    }

    private void OnCollisionEnter2D(Collision2D coll)
    {
        if (coll.transform.root.tag.Equals("Player"))
        {
            audioSource.pitch = (float)(1 / (damage / 15));
            audioSource.Play();

            GameObject player = coll.transform.root.gameObject;
            player.GetComponent<playerScript>().takeDamage(gameObject.tag, damage);

            spriteRenderer.enabled = false;
            Destroy(gameObject, audioSource.clip.length / audioSource.pitch);
        }
    }

    private void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        if (stream.isWriting)
        {
            stream.SendNext(damage);
        }
        else
        {
            if (!damageUp || damage == 0)
            {
                damage = (double)stream.ReceiveNext();
                transform.localScale *= (float)(1 / (damage / 15));

                damageUp = true;
            }
        }
    }
}
