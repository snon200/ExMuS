using UnityEngine;
using System.Collections;

public class spawnWall : MonoBehaviour
{
    
    void Start()
    {
        if (GetComponent<PhotonView>().isMine)
            StartCoroutine(destroy());
    }

    IEnumerator destroy()
    {
        yield return new WaitForSeconds(6f);

        PhotonNetwork.Destroy(gameObject);
    }
}
