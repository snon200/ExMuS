using UnityEngine;
using System.Collections;

public class PlayerCollision : MonoBehaviour
{
    [SerializeField] private Collider2D myCollider;

    //map
    private float mapExitTime = 0;
    public BoxCollider2D terrainCollider;

    //portals
    private GameObject[] portals;
    private float portalTeleportTime = 0;
    private int nearestPortalInd = 0;

    private playerScript playerScript;

    //check if player is on the terrain
    public bool inMap
    {
        get
        {
            if (terrainCollider != null)
                if (myCollider.IsTouching(terrainCollider))
                {
                    mapExitTime = 0;
                    return true;
                }

            return false;
        }

        set { }
    }

    private void Start()
    {
        if (GetComponent<PhotonView>().isMine)
        {
            playerScript = transform.root.GetComponent<playerScript>();

            terrainCollider = GameObject.FindGameObjectWithTag("background").GetComponent<BoxCollider2D>();

            portals = GameObject.FindGameObjectsWithTag("portal");
        }
    }

    private void OnEnable()
    {
        if (GetComponent<PhotonView>().isMine)
        {
            StartCoroutine(CheckInMap());
            StartCoroutine(FindNearestPortal());
            StartCoroutine(MoveTowardsPortal());
        }
    }

    //check if player is in map
    private IEnumerator CheckInMap()
    {
        if (inMap)
        {
            yield return new WaitForSeconds(2f);
            StartCoroutine(CheckInMap());
        }
        else
        {
            Debug.Log("not in map");
            if (mapExitTime == 0)
            {
                mapExitTime = Time.time;
            }
            if (Time.time >= (mapExitTime + 3f))
                transform.root.GetComponent<playerScript>().takeDamage("background", 0.2); //damage player

            yield return new WaitForEndOfFrame();
            StartCoroutine(CheckInMap());
        }
    }

    //find the index of the nearest portal
    private IEnumerator FindNearestPortal()
    {
        if (portals != null)
        {
            nearestPortalInd = 0;
            float minDistance = Vector2.Distance(transform.position, portals[0].transform.position);

            for (int i = 1; i < portals.Length; i++)
            {
                if (Vector2.Distance(transform.position, portals[i].transform.position) < minDistance)
                {
                    minDistance = Vector2.Distance(transform.position, portals[i].transform.position);
                    nearestPortalInd = i;
                }
            }
        }

        yield return new WaitForSeconds(5f);
        StartCoroutine(FindNearestPortal());
    }

    //slowly move the player towards the nearest portal
    private IEnumerator MoveTowardsPortal()
    {
        if (portals != null && Time.time > portalTeleportTime + 10f)
        {
            float distaceToPortal = Vector2.Distance(transform.position, portals[nearestPortalInd].transform.position);
            if (distaceToPortal < 15f) //if player is close enough to the portal
            {
                //move player towards portal, the closer to the portal the faster the pull
                transform.position = Vector2.Lerp(transform.position, portals[nearestPortalInd].transform.position, Mathf.Pow(Mathf.Abs(distaceToPortal - 15f) / 15f, 4) * Time.deltaTime);

                yield return new WaitForEndOfFrame();
                StartCoroutine(MoveTowardsPortal());
            }
            else
            {
                yield return new WaitForSeconds(3f);
                StartCoroutine(MoveTowardsPortal());
            }
        }
        else
        {
            yield return new WaitForSeconds(3f);
            StartCoroutine(MoveTowardsPortal());
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.tag.Equals("portal") && Time.time > portalTeleportTime + 5f) //if entered portal and cooldown passed
        {
            portalTeleportTime = Time.time;

            int nextPortal = -1;

            while (nextPortal == -1 || nextPortal == nearestPortalInd) //dont choose the same portal you entered
                nextPortal = Random.Range(0, collision.transform.parent.childCount); //choose random portal

            Debug.Log($"Teleport to portal {nextPortal}");
            transform.position = portals[nextPortal].transform.position; //set player position to chosen portal

            //enable player protection
            playerScript.invisible = true;
            playerScript.invisibleTime = Time.time + 1f;
        }
    }
}
