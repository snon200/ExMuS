using UnityEngine;
using TMPro;

public class popupText : MonoBehaviour
{
    [SerializeField] private TextMeshPro textMeshPro;
    
    void Update()
    {
        textMeshPro.alpha -= 0.01f;
        transform.position = new Vector3(transform.position.x, transform.position.y + 0.006f, transform.position.z);

        if (textMeshPro.alpha <= 0)
            Destroy(gameObject);
    }
}
