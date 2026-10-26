using UnityEngine;

public class FadeEffect : MonoBehaviour
{
    [SerializeField] private float fadeAmount;
    [SerializeField] private float androidFadeAddition;

    private float alpha = 255;

    private Material material;

    private void Start()
    {
        material = GetComponent<Renderer>().material;
    }

    private void Update()
    {
        material.SetColor("_Color", new Color32(255, 255, 255, (byte)alpha));

        alpha -= fadeAmount;
        if (Application.platform == RuntimePlatform.Android)
            alpha -= androidFadeAddition;

        if (alpha <= 0)
            Destroy(gameObject);
    }
}
