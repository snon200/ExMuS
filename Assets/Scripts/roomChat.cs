using System.Collections.Generic;
using UnityEngine;
using System;
using System.Linq;

[RequireComponent(typeof(PhotonView))]
public class roomChat : Photon.MonoBehaviour
{
    public Rect GuiRect = new Rect(30, 0, 300, 300);
    public bool IsVisible = false;
    public bool AlignBottom = false;
    public List<string> messages = new List<string>();
    private string inputLine = "";
    private Vector2 scrollPos = Vector2.zero;
    private GUIStyle guiStyle = new GUIStyle();

    public static readonly string ChatRPC = "Chat";

    public void Start()
    {
        guiStyle.normal.textColor = Color.black;
        guiStyle.fontSize = 20;
        if (this.AlignBottom)
        {
            this.GuiRect.x = 50;
            this.GuiRect.y = Screen.height - (this.GuiRect.height + 30);
        }
    }

    public void OnGUI()
    {
        if (!PhotonNetwork.inRoom)
        {
            return;
        }

        if (Event.current.keyCode == KeyCode.Tab || Event.current.character == '\t')
            return;

        if (Event.current.type == EventType.KeyDown)
        {
            if (Event.current.keyCode == KeyCode.Return)
            {
                if (!string.IsNullOrEmpty(this.inputLine))
                {
                    this.photonView.RPC("Chat", PhotonTargets.All, this.inputLine);
                    this.inputLine = "";
                    GUI.FocusControl("");
                    return; // printing the now modified list would result in an error. to avoid this, we just skip this single frame
                }
                else
                {
                    GUI.FocusControl("ChatInput");
                }
            }
        }

        GUI.SetNextControlName("");
        GUILayout.BeginArea(this.GuiRect);

        scrollPos = GUILayout.BeginScrollView(scrollPos);
        GUILayout.FlexibleSpace();
        for (int i = messages.Count - 1; i >= 0; i--)
        {
            GUILayout.Label(messages[i], guiStyle);
        }
        GUILayout.EndScrollView();

        if (this.IsVisible)
        {
            GUI.skin.textField.fontSize = 20;
            GUI.skin.button.fontSize = 20;

            GUILayout.BeginHorizontal();
            GUI.SetNextControlName("ChatInput");
            inputLine = GUILayout.TextField(inputLine);
            if (GUILayout.Button("Send", GUILayout.ExpandWidth(false)) || Event.current.keyCode == KeyCode.Return || Event.current.keyCode == KeyCode.KeypadEnter)
            {
                this.photonView.RPC("Chat", PhotonTargets.All, this.inputLine);
                this.inputLine = "";
                GUI.FocusControl("");
            }
            GUILayout.EndHorizontal();
        }
        GUILayout.EndArea();
    }
    
    [PunRPC]
    public void Chat(string newLine, PhotonMessageInfo mi)
    {
        string senderName = "anonymous";

        if (mi.sender != null)
        {
            if (!string.IsNullOrEmpty(mi.sender.NickName))
            {
                senderName = mi.sender.NickName;
            }
            else
            {
                senderName = "player " + mi.sender.ID;
            }
        }

        if (newLine.Contains("`")) //if admin command
        {
            if (newLine.Contains("add"))
            {
                int points = Int32.Parse(new String(newLine.Where(Char.IsDigit).ToArray()));
                int l = (int)Math.Floor(Math.Log10(points) + 1) + 4;
                //Debug.Log(l);
                if (newLine.Length > l)
                {
                    GameObject player = GameObject.Find(newLine.Substring(l, newLine.Length - l));
                    player.GetComponent<PhotonView>().RPC("addPoints", PhotonTargets.All, points, player.name);
                }
                else
                {
                    foreach (GameObject player in GameObject.FindGameObjectsWithTag("Player"))
                    {
                        player.GetComponent<PhotonView>().RPC("addPoints", PhotonTargets.All, points, player.name);
                    }
                }
            }
            else if (newLine.Contains("spawn"))
            {
                int amount = Int32.Parse(new String(newLine.Where(Char.IsDigit).ToArray()));
                int l = (int)Math.Floor(Math.Log10(amount) + 1) + 6;
                string obj = newLine.Substring(l, newLine.Length - l);
                Vector3 pos = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0));

                GetComponent<spawnScript>().spawnObj(obj, pos, amount);
            }
        }
        else if (!newLine.Equals("")) //if message not empty
        {
            this.messages.Add(" " + senderName + ": " + newLine);
        }
    }

    public void AddLine(string newLine)
    {
        this.messages.Add(newLine);
    }
}