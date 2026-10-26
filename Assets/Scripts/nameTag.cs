using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class nameTag : MonoBehaviour {

    public GameObject player;
    public PhotonView photonView;

    private GameObject networkScripts;
    public string newName;
    private playerScript playerScript;
    private Transform playerBody;
    private Text textComponent;
    private roomMan roomMan;
    private bool set = false;
    
	private void Start () {
        textComponent = gameObject.GetComponent<Text>();
        playerScript = player.GetComponent<playerScript>();

        playerBody = player.transform.Find("body");

        networkScripts = GameObject.Find("NETWORK_SCRIPTS");
        roomMan = networkScripts.GetComponent<roomMan>();

        if (photonView.isMine)
        {
            if (PhotonNetwork.player.NickName != null && !roomMan.coop)
            {
                player.name = PhotonNetwork.player.NickName;
                newName = PhotonNetwork.player.NickName;
            }
            else
            {
                if(playerScript.screen == 1)
                {
                    player.name = roomMan.playerName;
                    newName = roomMan.playerName;
                }
                else
                {
                    player.name = roomMan.playerName2;
                    newName = roomMan.playerName2;
                }
            }
        }
	}
	
	private void Update () {
        if (photonView.isMine)
        {
            textComponent.text = newName + " - " + (playerScript.points + playerScript.spentPoints);
        }

        transform.parent.position = new Vector3(playerBody.position.x,
            playerBody.position.y + (0.2f * (float)(playerScript.maxHealth / 100)) - 0.2f, 0);

        if (!set)
        {
            set = true;

            textComponent = gameObject.GetComponent<Text>();
            playerScript = player.GetComponent<playerScript>();

            playerBody = player.transform.Find("body");

            networkScripts = GameObject.Find("NETWORK_SCRIPTS");
            roomMan = networkScripts.GetComponent<roomMan>();
        }
	}

    private void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        if (stream.isWriting)
        {
            try
            {
                if (!roomMan.coop)
                {
                    stream.SendNext(textComponent.text);
                    stream.SendNext(PhotonNetwork.player.NickName);
                }
                else
                {
                    stream.SendNext(textComponent.text);
                    if (playerScript.screen == 1)
                    {
                        stream.SendNext(roomMan.playerName);
                    }
                    else
                    {
                        stream.SendNext(roomMan.playerName2);
                    }
                }
            } catch (System.Exception) { }
        }
        else
        {
            textComponent.text = (string)stream.ReceiveNext();
            player.name = (string)stream.ReceiveNext();
        }
    }
}
