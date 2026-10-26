using UnityEngine;
using System.Collections;

public class changeCursor : MonoBehaviour
{
    public Texture2D cursorTexture;
    public Texture2D gameCursorTexture;
    public Texture2D menuCursorTexture;
    
    private Vector2 mouse;

    void Start()
    {
        Cursor.visible = false;
        cursorTexture = menuCursorTexture;
        if (Application.platform == RuntimePlatform.Android)
            enabled = false;
    }

    void Update()
    {
        mouse = new Vector2(Input.mousePosition.x, Screen.height - Input.mousePosition.y);
    }

    void OnGUI()
    {
        GUI.DrawTexture(new Rect(mouse.x - (cursorTexture.width / 2), mouse.y - (cursorTexture.height / 2), cursorTexture.width, cursorTexture.height), cursorTexture);
    }
}
