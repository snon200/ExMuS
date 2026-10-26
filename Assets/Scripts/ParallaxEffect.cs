using UnityEngine;

public class ParallaxEffect : MonoBehaviour
{
    private Vector2 startPos;
    private float length;
    public GameObject cam;
    public float parallexEffect;

    private void Start()
    {
        startPos = new Vector2(transform.position.x, transform.position.y);
        length = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    private void Update()
    {
        float tempX = (cam.transform.position.x * (1 - parallexEffect));
        float distX = (cam.transform.position.x * parallexEffect);

        float tempY = (cam.transform.position.y * (1 - parallexEffect));
        float distY = (cam.transform.position.y * parallexEffect);

        transform.position = new Vector3(startPos.x + distX, startPos.y + distY, transform.position.z);

        if (tempX > startPos.x + length)
            startPos.x += length;
        else if (tempX < startPos.x - length)
            startPos.x -= length;

        if (tempY > startPos.y + length)
            startPos.y += length;
        else if (tempY < startPos.y - length)
            startPos.y -= length;
    }
}