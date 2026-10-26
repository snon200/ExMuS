using UnityEngine;
using System.Collections;

public class bulletScript : MonoBehaviour
{
    public PhotonView photonView;
    public float speed;
    public double damage;
    public float range;
    public Color32 insideColor;
    public Color32 outlineColor;
    public GameObject destroyParticles;

    private GameObject owner;
    public GameObject Owner
    {
        get { return owner; }

        set
        {
            owner = value;

            playerSc = owner.GetComponent<playerScript>();
            SetStats(); //set stats according to owner player
        }
    }

    private string type = "";
    public string Type
    {
        get { return type; }

        set
        {
            type = value;
            Debug.Log("Type: " + type);

            if (type.Equals("rocket")) //if rocket
                StartCoroutine(RocketRotation());
        }
    }

    private Vector3 spawnPos;
    private playerScript playerSc;
    [SerializeField] private SpriteRenderer outlineSpriteRenderer;
    [SerializeField] private SpriteRenderer insideSpriteRenderer;

    private void Start()
    {
        if (Type.Equals("sniper"))
            GetComponent<BoxCollider2D>().isTrigger = true;

        outlineSpriteRenderer.enabled = false;
        insideSpriteRenderer.enabled = false;
        spawnPos = transform.position;

        if (photonView.isMine)
        {
            Invoke(nameof(die), 10f); //destroy bullet after 10 seconds
            InvokeRepeating(nameof(checkDistance), 0, 0.1f); //check if bullet passed range
        }

        SetStats(); //set stats according to owner player
    }

    private void Update()
    {
        //move bullet
        transform.position += transform.up * Time.deltaTime * speed;
    }

    private Vector3 originalRot; //original bullet rotation
    private bool rocketRight; //if rocket is facing right

    //handle rocket movement rotation
    private IEnumerator RocketRotation()
    {
        originalRot = transform.rotation.eulerAngles; //set origianl rotation
        rocketRight = Random.Range(0, 2) == 0 ? true : false; //set random start orientation

        while (true)
        {
            if (rocketRight) //if rocket is facing right
                transform.rotation = Quaternion.Euler(new Vector3(originalRot.x, originalRot.y, originalRot.z - 30)); //rotate left
            else //if rocket is facing left
                transform.rotation = Quaternion.Euler(new Vector3(originalRot.x, originalRot.y, originalRot.z + 30)); //rotate right

            rocketRight = !rocketRight; //change direction
            yield return new WaitForSeconds(0.2f);
        }
    }

    //initialize owner stats
    private void SetStats()
    {
        transform.localScale = new Vector3(playerSc.bulletSize, playerSc.bulletSize, 1);
        range = playerSc.bulletRange;

        outlineSpriteRenderer.color = outlineColor;
        insideSpriteRenderer.color = insideColor;
        outlineSpriteRenderer.enabled = true;
        insideSpriteRenderer.enabled = true;
    }

    //check if bullet passed maximum range
    private void checkDistance()
    {
        if ((transform.position - spawnPos).sqrMagnitude >= range)
            die();
    }

    private void die()
    {
        photonView.RPC("Death", PhotonTargets.All);
    }

    [PunRPC]
    private void Death()
    {
        if (Type.Equals("rocket"))
            photonView.RPC("instantiateExplosion", PhotonTargets.All, transform.position, transform.rotation); //spawn explosion
        
        if (photonView.isMine)
        {
            //Debug.Log("Destroyed my bullet!");
            PhotonNetwork.Destroy(this.gameObject);
            Destroy(gameObject);
        }
    }

    [PunRPC]
    private void instantiateExplosion(Vector3 pos, Quaternion rot)
    {
        if (photonView.isMine)
        {
            GameObject explosion = PhotonNetwork.Instantiate("explosion", pos, rot, 0);

            //set scale according to bullet scale
            Debug.Log("explosion size: " + (1 + (transform.localScale.x / 2.5f)));
            explosion.transform.localScale *= (1 + (transform.localScale.x / 2.5f));

            explosion.GetComponent<explosionScript>().damage = damage;
            explosion.GetComponent<explosionScript>().owner = owner;
        }
    }

    private void DealDamage(Collider2D coll)
    {
        if (coll.gameObject.tag.Equals("Enemy")) //collided with monster
        {
            if (!Type.Equals("rocket"))
            {
                if (coll.gameObject.name.Contains("enemy"))
                {
                    coll.gameObject.GetComponent<enemyScript>().takeDamage(owner, damage, gameObject.GetInstanceID());
                }
                else if (coll.gameObject.name.Contains("creature"))
                {
                    coll.gameObject.GetComponent<creatureScript>().takeDamage(owner, damage, gameObject.GetInstanceID());
                }
                else if (coll.gameObject.name.Contains("eye"))
                {
                    coll.gameObject.GetComponent<eyeScript>().takeDamage(owner, damage, gameObject.GetInstanceID());
                }
                else if (coll.gameObject.name.Contains("bug"))
                {
                    coll.gameObject.GetComponent<bugScript>().takeDamage(owner, damage, gameObject.GetInstanceID());
                }

                //spawn destroy particles
                GameObject particles = Instantiate(destroyParticles);
                particles.transform.position = transform.position;
            }

            if (!Type.Equals("sniper"))
                photonView.RPC("Death", PhotonTargets.All);
        }
        else if (coll.transform.root.tag.Equals("Player")) //collided with player
        {
            GameObject player = coll.transform.root.gameObject;
            if (player != owner && owner != null) //if player is not the shooter
            {
                if (!Type.Equals("rocket") && photonView.isMine)
                    player.GetComponent<PhotonView>().RPC("takeDamage", PhotonTargets.All, owner.tag, damage);
            }

            if (coll.transform != this.transform) //if not collided with self
            {
                if (!Type.Equals("rocket"))
                {
                    //spawn destroy particles
                    GameObject particles = Instantiate(destroyParticles);
                    particles.transform.position = transform.position;
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        DealDamage(collision);
    }

    private void OnCollisionEnter2D(Collision2D coll)
    {
        DealDamage(coll.collider);
    }

    string newOwner, newType;
    private void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        if (stream.isWriting)
        {
            stream.SendNext(speed);
            stream.SendNext(damage);
            stream.SendNext(PhotonNetwork.player.NickName);
            stream.SendNext(Type);
            
            stream.SendNext(insideColor.r);
            stream.SendNext(insideColor.g);
            stream.SendNext(insideColor.b);
            stream.SendNext(outlineColor.r);
            stream.SendNext(outlineColor.g);
            stream.SendNext(outlineColor.b);
        }
        else
        {
            speed = (float)stream.ReceiveNext();
            damage = (double)stream.ReceiveNext();
            newOwner = (string)stream.ReceiveNext();
            if (owner == null)
                owner = GameObject.Find(newOwner);
            newType = (string)stream.ReceiveNext();
            if (Type.Equals(""))
                Type = newType;

            insideColor = new Color32((byte)stream.ReceiveNext(), (byte)stream.ReceiveNext(), (byte)stream.ReceiveNext(), 255);
            outlineColor = new Color32((byte)stream.ReceiveNext(), (byte)stream.ReceiveNext(), (byte)stream.ReceiveNext(), 255);
        }
    }
}