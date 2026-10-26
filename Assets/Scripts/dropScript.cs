using UnityEngine;
using System.Collections;

public class dropScript : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private SpriteRenderer glowRenderer;

    [SerializeField] private GameObject pickupPopupPrefab;
    [SerializeField] private GameObject lineRendererObject;

    private GameObject target;
    private playerScript playerScript;

    private LineRenderer lineRendererComponent;
    private Vector3[] linePositions = new Vector3[2];

    private void Start()
    {
        //set random color
        spriteRenderer.color = Random.ColorHSV(0f, 1f, 0.4f, 1f, 0.4f, 1f, 1f, 1f);
        glowRenderer.color = spriteRenderer.color;

        //set random size
        float size = Random.Range(1, 1.5f);
        transform.localScale = new Vector3(size, size, 1);

        StartCoroutine(findTarget());
        StartCoroutine(moveToTarget());

        lineRendererComponent = lineRendererObject.GetComponent<LineRenderer>();
    }

    IEnumerator findTarget()
    {
        //if view is visible or target not set
        if (spriteRenderer.isVisible || target == null)
        {
            foreach (GameObject player in GameObject.FindGameObjectsWithTag("Player"))
            {
                Transform body = player.transform.Find("body");
                if (target == null) //if target not set
                {
                    //set target player
                    target = body.gameObject;
                    playerScript = player.GetComponent<playerScript>();
                }
                else //if target is already set
                {
                    if ((body.position - transform.position).sqrMagnitude < (target.transform.position - transform.position).sqrMagnitude) //if found closer player
                    {
                        if (target != body.gameObject) //if player is not already targeted
                        {
                            //switch target player
                            target = body.gameObject;
                            playerScript = player.GetComponent<playerScript>();
                        }
                    }
                }
            }
        
            yield return new WaitForSeconds(0.1f);
            StartCoroutine(findTarget());
        }
        else
        {
            yield return new WaitForSeconds(2f);
            StartCoroutine(findTarget());
        }
    }

    //move towards player
    private IEnumerator moveToTarget()
    {
        //if view is visible and target is set
        if (target != null && playerScript != null && spriteRenderer.isVisible)
        {
            //if player is inside line renderer range
            if ((target.transform.position - transform.position).sqrMagnitude < (playerScript.pointMagnet * 2f))
            {
                if (!lineRendererObject.activeSelf) //if line not active
                    lineRendererObject.SetActive(true); //activate line

                //set line points
                linePositions[0] = transform.position;
                linePositions[1] = target.transform.position;
                lineRendererComponent.SetPositions(linePositions);


                //if player is inside point magnet range
                if ((target.transform.position - transform.position).sqrMagnitude < playerScript.pointMagnet)
                    transform.position = Vector2.MoveTowards(transform.position, target.transform.position, target.transform.parent.GetComponent<playerScript>().pointMagnet * Time.deltaTime); //move towards the player
                else //player outside point magnet range
                    transform.position = Vector2.MoveTowards(transform.position, target.transform.position, 0.1f * Time.deltaTime); //move slowly towards the player

                yield return new WaitForEndOfFrame();
                StartCoroutine(moveToTarget());
            }
            else //player is outside line range
            {
                if (lineRendererObject.activeSelf) //if line active
                    lineRendererObject.SetActive(false); //deactivate line

                yield return new WaitForSeconds(0.1f);
                StartCoroutine(moveToTarget());
            }
        }
        else
        {
            yield return new WaitForSeconds(2f);
            StartCoroutine(moveToTarget());
        }
    }

    private void OnTriggerEnter2D(Collider2D coll)
    {
        if (coll.gameObject == target && coll.transform.parent != null)
        {
            GameObject player = coll.transform.root.gameObject;
            playerScript = player.GetComponent<playerScript>();

            playerScript.audioSource.clip = player.GetComponent<playerScript>().pickupSound;
            playerScript.audioSource.pitch = 1f;
            playerScript.audioSource.Play();

            GetComponent<PhotonView>().RPC("pickup", PhotonTargets.All, player.name);

            GetComponent<PhotonView>().RPC("destroy", PhotonTargets.AllBuffered);
        }
    }

    [PunRPC]
    private void pickup(string name)
    {
        GameObject playerObj = GameObject.Find(name);

        if (playerObj.GetComponent<PhotonView>().isMine)
        {
            playerScript = playerObj.GetComponent<playerScript>();

            playerScript.FlashStatColor(Color.yellow, playerScript.pointsText);

            playerScript.points++;
            if (playerScript.health < playerScript.maxHealth)
                playerScript.health++;

            playerScript.hpBarView.RPC("setScale", PhotonTargets.All);
        }
    }

    [PunRPC]
    private void destroy()
    {
        GameObject popup = Instantiate(pickupPopupPrefab);
        popup.transform.position = transform.position;

        if (GetComponent<PhotonView>().isMine)
            PhotonNetwork.Destroy(gameObject);
    }
}