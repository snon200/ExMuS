using System.Collections.Generic;
using UnityEngine;
using System.Collections;

public class spawnScript : MonoBehaviour
{
    public int maxEnemies;
    public float spawnRate; //the lower the faster

    private int enemyCount = 0;
    private PortalScript[] portals = new PortalScript[0];
    private GameObject player;
    private playerScript playerScript;

    private void Start()
    {
        enemyCount = GameObject.FindGameObjectsWithTag("Enemy").Length;

        StartCoroutine(generateEnemies());
    }

    private IEnumerator generateEnemies()
    {
        if (player != null)
        {
            enemyCount = GameObject.FindGameObjectsWithTag("Enemy").Length; //set enemy count

            if (portals.Length == 0) //if portals not set yet
            {
                //set portal scripts array
                GameObject[] portalObjects = GameObject.FindGameObjectsWithTag("portal");

                portals = new PortalScript[portalObjects.Length];
                for (int i = 0; i < portalObjects.Length; i++)
                {
                    portals[i] = portalObjects[i].GetComponent<PortalScript>();
                }
            }
                

            if (enemyCount < ((maxEnemies * portals.Length) + ((playerScript.points + playerScript.spentPoints) / 30)))
            {
                foreach (PortalScript portal in portals)
                {
                    yield return new WaitForSeconds(0.2f);

                    int spawnChance = Random.Range(0, 100);
                    if (spawnChance <= portal.spawnChance)
                        spawn(portal.type1.ToString(), portal.gameObject, Random.Range(portal.minHealth1, portal.maxHealth1));
                    else
                        spawn(portal.type2.ToString(), portal.gameObject, Random.Range(portal.minHealth2, portal.maxHealth2));
                }
            }

            yield return new WaitForSeconds(spawnRate);
            StartCoroutine(generateEnemies());
        }
        else
        {
            foreach (GameObject newPlayer in GameObject.FindGameObjectsWithTag("Player"))
            {
                if (newPlayer.GetComponent<PhotonView>().isMine)
                {
                    player = newPlayer;
                    playerScript = player.GetComponent<playerScript>();
                }
            }

            yield return new WaitForSeconds(1f);
            StartCoroutine(generateEnemies());
        }
    }

    public void spawnObj(string obj, Vector3 pos, int amount)
    {
        List<GameObject> positions = new List<GameObject>();
        for (int i = 0; i < amount; i++)
        {
            bool overlapse = true;
            while (overlapse)
            {
                overlapse = false;
                foreach (GameObject newObj in positions)
                {
                    if (Vector2.Distance(pos, newObj.transform.position) < 0.2f)
                        overlapse = true;
                }
                if (overlapse)
                    pos = new Vector3(pos.x + Random.Range(-0.1f, 0.1f), pos.y + Random.Range(-0.1f, 0.1f), 0);
            }
            positions.Add(PhotonNetwork.Instantiate(obj, new Vector3(pos.x, pos.y, 0), new Quaternion(), 0));
        }
    }

    public void spawn(string obj, GameObject pos, double health)
    {
        SpriteRenderer posSpriteRenderer = pos.GetComponent<SpriteRenderer>();
        Vector3 spawnPos = pos.transform.position + new Vector3(
            Random.Range(-posSpriteRenderer.bounds.size.x / 2, posSpriteRenderer.bounds.size.x / 2),
            Random.Range(-posSpriteRenderer.bounds.size.y / 2, posSpriteRenderer.bounds.size.y / 2),
            0);

        if (obj.Equals("Player"))
        {
            GameObject newPlayer = PhotonNetwork.Instantiate(obj, new Vector3(spawnPos.x, spawnPos.y, 0), new Quaternion(), 0);

            if (GameObject.Find("NETWORK_SCRIPTS").GetComponent<roomMan>().coop)
            {
                if (health == 2)
                {
                    newPlayer.GetComponent<playerScript>().screen = 2;
                }
            }
        }
        else if (health != 0)
        {
            GameObject newObj;
            if (PhotonNetwork.isMasterClient)
            {
                newObj = PhotonNetwork.InstantiateSceneObject(obj, new Vector3(spawnPos.x, spawnPos.y, 0), new Quaternion(), 0, null);
            }
            else
            {
                newObj = PhotonNetwork.Instantiate(obj, new Vector3(spawnPos.x, spawnPos.y, 0), new Quaternion(), 0);
            }
            if (obj.Equals("enemy"))
            {
                newObj.GetComponent<enemyScript>().maxHealth = health;
            }
            else if(obj.Equals("creature"))
            {
                newObj.GetComponent<creatureScript>().maxHealth = health;
            }
            else if (obj.Equals("eye"))
            {
                newObj.GetComponent<eyeScript>().maxHealth = health;
            }
            else if (obj.Equals("bug"))
            {
                newObj.GetComponent<bugScript>().maxHealth = health;
            }
        }
    }
}