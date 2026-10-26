using UnityEngine;
using System;
using System.Collections;

public class explosionScript : MonoBehaviour
{
    public GameObject owner;
    public double damage;
    
    private float startScale = 0;
    private bool setScale = false;
    private float startTime = 0;
    [SerializeField] private PhotonView photonView;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private AudioSource audioSource;

    private void Start()
    {
        startTime = Time.time;

        if (!GameObject.Find("NETWORK_SCRIPTS").GetComponent<roomMan>().sfx)
            audioSource.volume = 0;

        if (photonView.isMine)
        {
            transform.localScale *= UnityEngine.Random.Range(0.7f, 1f);
            startScale = transform.localScale.x;
            audioSource.pitch /= startScale;
        }

        StartCoroutine(destroy());
    }

    private void Update()
    {
        if (transform.localScale.x <= startScale + 0.5f)
            transform.localScale *= 1.005f;

        spriteRenderer.color -= new Color32(1, 1, 1, 2);
    }

    IEnumerator destroy()
    {
        yield return new WaitForSeconds(audioSource.clip.length / Math.Abs(audioSource.pitch) * 2f);

        //Destroy(gameObject);
        photonView.RPC("destroyView", PhotonTargets.All);
    }

    private void SetScale()
    {
        transform.localScale *= startScale;
        audioSource.pitch /= startScale;
    }

    private ArrayList hitIds = new ArrayList(); //list of ids of objects hit by the explosion

    private void OnTriggerEnter2D(Collider2D coll)
    {
        if (Time.time < (startTime + 0.2f)) //if object hit by explosion when it exploded
        {
            if (!hitIds.Contains(coll.gameObject.GetInstanceID())) //if target wasn't hit already by the explosion
            {
                if (coll.gameObject.tag.Equals("Enemy"))
                {
                    if (coll.gameObject.name.Contains("enemy"))
                        coll.gameObject.GetComponent<enemyScript>().takeDamage(owner, damage, gameObject.GetInstanceID());
                    else if (coll.gameObject.name.Contains("creature"))
                        coll.gameObject.GetComponent<creatureScript>().takeDamage(owner, damage, gameObject.GetInstanceID());
                    else if (coll.gameObject.name.Contains("eye"))
                        coll.gameObject.GetComponent<eyeScript>().takeDamage(owner, damage, gameObject.GetInstanceID());
                    else if (coll.gameObject.name.Contains("bug"))
                        coll.gameObject.GetComponent<bugScript>().takeDamage(owner, damage, gameObject.GetInstanceID());
                }
                else if (coll.transform.root.tag.Equals("Player"))
                {
                    GameObject player = coll.transform.root.gameObject;
                    if (owner == null)
                        player.GetComponent<playerScript>().takeDamage("Player", damage);
                    else if (player != owner)
                        player.GetComponent<playerScript>().takeDamage(owner.tag, damage);
                }

                hitIds.Add(coll.gameObject.GetInstanceID());
            }
        }
    }

    [PunRPC]
    private void destroyView()
    {
        if (photonView.isMine)
            PhotonNetwork.Destroy(gameObject);
    }

    private void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        if (stream.isWriting)
        {
            stream.SendNext(startScale);
        }
        else
        {
            startScale = (float)stream.ReceiveNext();
            if (!setScale)
            {
                SetScale();
                setScale = true;
            }
        }
    }
}