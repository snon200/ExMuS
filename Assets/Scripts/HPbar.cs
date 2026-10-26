using UnityEngine;
using System.Collections;

public class HPbar : MonoBehaviour
{
    public Transform body;
    public playerScript playerScript;
    

    [PunRPC]
    public void setScale()
    {
        transform.localScale = new Vector3((float)playerScript.health / (float)playerScript.maxHealth, transform.localScale.y, transform.localScale.z);

        transform.parent.position = new Vector3(body.position.x + 0.45f,
                body.position.y - (0.4f * (float)(playerScript.maxHealth / 100)) - 0.2f, 0);
    }
}
