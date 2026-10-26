using System.Collections;
using UnityEngine;

public class BulletCasing : MonoBehaviour
{
    private Vector3 startPos;
    private Vector3 targetPos1;
    private Vector3 targetPos2;
    private int currPos = 0;

    private float lifetime = 5f; //time before object is destroyed

    // Start is called before the first frame update
    void Start()
    {
        startPos = transform.position;
        targetPos1 = new Vector3(startPos.x + 0.6f, startPos.y + 0.2f, 0);
        targetPos2 = new Vector3(startPos.x + 0.8f, startPos.y - 0.7f, 0);

        StartCoroutine(DestroyLifetime());
    }

    // Update is called once per frame
    void Update()
    {
        AnimateDropping();
    }
    
    private void AnimateDropping()
    {
        if (currPos == 0) //first part of animation
        {
            //move towards target position
            transform.position = Vector3.Lerp(transform.position, targetPos1, 10f * Time.deltaTime);

            if (Vector3.Distance(transform.position, targetPos1) < 0.2f) //if close to target
                currPos = 1;
        }
        else if (currPos == 1) //second part of animation
        {
            //move towards target position
            transform.position = Vector3.Lerp(transform.position, targetPos2, 10f * Time.deltaTime);

            if (Vector3.Distance(transform.position, targetPos2) < 0.2f) //if close to target
                currPos = 2;
        }
    }

    private IEnumerator DestroyLifetime()
    {
        yield return new WaitForSeconds(lifetime);

        Destroy(gameObject);
    }
}
