using UnityEngine;

public class SpriteShadow : MonoBehaviour
{
    public GameObject owner;
    public Vector2 offset;

    public bool setRotation;
    
    void LateUpdate()
    {
        transform.position = new Vector2(owner.transform.position.x + offset.x,
            owner.transform.position.y + offset.y);

        if (setRotation)
        {
            transform.rotation = owner.transform.rotation;
        }
    }
}
