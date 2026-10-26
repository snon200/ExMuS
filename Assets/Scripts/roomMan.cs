using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class roomMan : MonoBehaviour
{
    public string verNum = "0.1";
    public string roomName = "room01";
    public string playerName = "";

    public bool connected
    {
        set
        {
            Menu.loading = !value;
            menu1.loading = !value;
            menu2.loading = !value;
        }
        get
        {
            if (coop)
            {
                return !menu1.loading;
            }
            else
            {
                return !Menu.loading;
            }
        }
    }

    public bool inRoom = false;
    public Menu Menu;
    public GameObject UIPixelation;
    public InputField nameField;
    public roomChat chat;
    public GameObject mainCamera;
    public GameObject playerSpawn;
    public bool sfx = true;
    public float sfxVolume = 1f;
    public Color32 insideColor;
    public Color32 outlineColor;
    public Sprite[] faces;
    [HideInInspector] public int currFace;

    public GameObject deathScreen;
    private Image deathScreenPanel;
    private Text deathScreenText;
    private Text deathScreenScoreText;
    public GameObject deathScreen2;
    private Image deathScreenPanel2;
    private Text deathScreenText2;
    private Text deathScreenScoreText2;
    private float deathTime = 0;

    public string playerName2 = "";
    public Menu menu1;
    public Menu menu2;
    public InputField nameField1;
    public InputField nameField2;
    public Color32 insideColor2;
    public Color32 outlineColor2;
    [HideInInspector] public int currFace2;
    
    private spawnScript spawnScript;
    public bool coop = false;
    public GameObject MAP;
    public AudioSource audioSource;
    public AudioClip musicSound;
    public AudioClip deathSound;
    private float originalVolume = 0.1f;
    private bool interpolateDeathSound = false;
    private bool interpolateMusicSound = false;

    private bool loadingPlayer1
    {
        set
        {
            if (!coop)
            {
                Menu.loading = value;
            }
            else
            {
                menu1.loading = value;
            }
        }
        get
        {
            if (!coop)
            {
                return Menu.loading;
            }
            else
            {
                return menu1.loading;
            }
        }
    }

    private bool loadingPlayer2
    {
        set
        {
            menu2.loading = value;
        }
        get
        {
            return menu2.loading;
        }
    }

    private bool spawnPlayer1 = false;
    private bool spawnPlayer2 = false;

    public Menu AndroidMenu;
    public InputField AndroidNameField;

    private GameObject player1;
    private GameObject player2;

    private void Start()
    {
        if (Application.platform == RuntimePlatform.Android)
        {
            Application.targetFrameRate = 60;
            Screen.orientation = ScreenOrientation.LandscapeLeft;
            Menu.gameObject.SetActive(false);
            AndroidMenu.gameObject.SetActive(true);
            Menu = AndroidMenu;
            nameField = AndroidNameField;

            updateDeathScreen(1, AndroidMenu.deathScreen);
        }
        else
        {
            Menu.gameObject.SetActive(true);
            AndroidMenu.gameObject.SetActive(false);

            updateDeathScreen(1, Menu.deathScreen);
        }

        PhotonNetwork.ConnectUsingSettings(verNum);
        Menu.loading = true;
        menu1.loading = true;
        menu2.loading = true;

        //load player settings
        if (!PlayerPrefs.GetString("nickname").Equals("") && PlayerPrefs.GetString("nickname") != null)
        {
            nameField.text = PlayerPrefs.GetString("nickname");
            Menu.currFace = PlayerPrefs.GetInt("face") - 1;
            Menu.ChangeCharacterFace(true);
            Menu.hueSlider.value = PlayerPrefs.GetFloat("insideColorH");
            Menu.saturationSlider.value = PlayerPrefs.GetFloat("insideColorS");
            Menu.brightnessSlider.value = PlayerPrefs.GetFloat("insideColorV");
            Menu.setCharacterColor();
            Menu.characterArea(false);
            Menu.hueSlider.value = PlayerPrefs.GetFloat("outlineColorH");
            Menu.saturationSlider.value = PlayerPrefs.GetFloat("outlineColorS");
            Menu.brightnessSlider.value = PlayerPrefs.GetFloat("outlineColorV");
            Menu.setCharacterColor();
        }

        spawnScript = GetComponent<spawnScript>();
    }

    public void updateDeathScreen(int screen, GameObject deathscreen)
    {
        if(screen == 1)
        {
            deathScreen = deathscreen;
            deathScreenPanel = deathscreen.transform.GetChild(0).GetComponent<Image>();
            deathScreenText = deathscreen.transform.GetChild(1).GetComponent<Text>();
            deathScreenScoreText = deathScreen.transform.GetChild(2).GetComponent<Text>();
        }
        else
        {
            deathScreen2 = deathscreen;
            deathScreenPanel2 = deathscreen.transform.GetChild(0).GetComponent<Image>();
            deathScreenText2 = deathscreen.transform.GetChild(1).GetComponent<Text>();
            deathScreenScoreText2 = deathScreen.transform.GetChild(2).GetComponent<Text>();
        }
    }

    private void rotatePortals()
    {
        if (player1 != null || player2 != null)
        {
            foreach (GameObject portal in GameObject.FindGameObjectsWithTag("portal"))
            {
                if (portal.GetComponent<Renderer>().isVisible)
                {
                    Vector3 newRot = portal.transform.GetChild(2).rotation.eulerAngles;
                    portal.transform.GetChild(2).localRotation = Quaternion.Euler(new Vector3(newRot.x, newRot.y, newRot.z - 3f));
                }
            }
        }
    }

    private void findPlayer()
    {
        if (coop)
        {
            player1 = null;
            foreach (GameObject player in GameObject.FindGameObjectsWithTag("Player"))
            {
                if (player.GetComponent<PhotonView>().isMine)
                {
                    if (player1 == null)
                    {
                        player1 = player;
                    }
                    else
                    {
                        player2 = player;
                    }
                }
            }
        }
        else
        {
            foreach (GameObject player in GameObject.FindGameObjectsWithTag("Player"))
            {
                if (player.GetComponent<PhotonView>().isMine)
                {
                    player1 = player;
                }
            }
        }
    }

    private void Update()
    {
        if (inRoom)
        {
            if (!chat.enabled)
                chat.enabled = true;
        }
        else
        {
            if (chat.enabled)
                chat.enabled = false;
        }
    }

    private void FixedUpdate()
    {
        if (interpolateDeathSound)
            audioSource.volume -= 0.0001f;
        if (interpolateMusicSound && audioSource.volume < originalVolume)
            audioSource.volume += 0.0002f;
    }

    private void spawnPlayer(int screen)
    {
        ChangeCursor(GetComponent<changeCursor>().gameCursorTexture);
        if (screen == 1)
        {
            spawnScript.spawn("Player", playerSpawn, 1);
            menu1.cam1.SetActive(false);
            menu1.gameObject.SetActive(false);
            UIPixelation.SetActive(false);
            loadingPlayer1 = false;
        }
        else
        {
            spawnScript.spawn("Player", playerSpawn, 2);
            menu2.cam2.SetActive(false);
            menu2.gameObject.SetActive(false);
            UIPixelation.SetActive(false);
            loadingPlayer2 = false;
        }
    }

    public void Connect(int screen)
    {
        if (PhotonNetwork.insideLobby)
        {
            if (connected && (Time.time > deathTime + 7f || deathTime == 0))
            {
                if (screen == 1)
                {
                    if (nameField1.text.Length > 0 && nameField1.text.Length < 20)
                    {
                        insideColor = menu1.insideColor;
                        outlineColor = menu1.outlineColor;
                        faces = menu1.faces;
                        currFace = menu1.currFace;

                        loadingPlayer1 = true;
                        playerName = nameField1.text;

                        if (!inRoom)
                        {
                            spawnPlayer1 = true;
                            PhotonNetwork.JoinOrCreateRoom(roomName, null, null);
                        }
                        else
                        {
                            spawnPlayer(1);
                        }
                    }
                }
                else
                {
                    if (nameField2.text.Length > 0 && nameField2.text.Length < 20)
                    {
                        insideColor2 = menu2.insideColor;
                        outlineColor2 = menu2.outlineColor;
                        faces = menu2.faces;
                        currFace2 = menu2.currFace;

                        loadingPlayer2 = true;
                        playerName2 = nameField2.text;

                        if (!inRoom)
                        {
                            spawnPlayer2 = true;
                            PhotonNetwork.JoinOrCreateRoom(roomName, null, null);
                        }
                        else
                        {
                            spawnPlayer(2);
                        }
                    }
                }
            }
        }
        else
        {
            Debug.Log("not in lobby");

            loadingPlayer1 = true;
            loadingPlayer2 = true;
            PhotonNetwork.ConnectUsingSettings(verNum);
        }
    }

    public void Connect()
    {
        if (PhotonNetwork.insideLobby)
        {
            if (connected && (Time.time > deathTime + 7f || deathTime == 0))
            {
                if (nameField.text.Length > 0 && nameField.text.Length < 20)
                {
                    insideColor = Menu.insideColor;
                    outlineColor = Menu.outlineColor;
                    faces = Menu.faces;
                    currFace = Menu.currFace;

                    loadingPlayer1 = true;
                    if (!inRoom)
                    {
                        PhotonNetwork.JoinOrCreateRoom(roomName, null, null);
                    }
                    else
                    {
                        OnJoinedRoom();
                    }
                    playerName = nameField.text;
                    PhotonNetwork.player.NickName = playerName;

                    //save player settings
                    PlayerPrefs.SetString("nickname", playerName);
                    Menu.characterArea(true);
                    PlayerPrefs.SetFloat("insideColorH", Menu.hueSlider.value);
                    PlayerPrefs.SetFloat("insideColorS", Menu.saturationSlider.value);
                    PlayerPrefs.SetFloat("insideColorV", Menu.brightnessSlider.value);
                    Menu.characterArea(false);
                    PlayerPrefs.SetFloat("outlineColorH", Menu.hueSlider.value);
                    PlayerPrefs.SetFloat("outlineColorS", Menu.saturationSlider.value);
                    PlayerPrefs.SetFloat("outlineColorV", Menu.brightnessSlider.value);
                    PlayerPrefs.SetInt("face", currFace);
                }
            }
        }
        else
        {
            Debug.Log("not in lobby");

            loadingPlayer1 = true;
            PhotonNetwork.ConnectUsingSettings(verNum);
        }
    }
    
    public IEnumerator activeMenu(int screen)
    {
        if (coop)
        {
            if (screen == 1 && !deathScreen.activeSelf)
            {
                MAP.gameObject.SetActive(false);
                menu1.gameObject.SetActive(true);
                menu1.cam1.SetActive(true);
                UIPixelation.SetActive(true);
            }
            else if(!deathScreen2.activeSelf)
            {
                MAP.gameObject.SetActive(false);
                menu2.gameObject.SetActive(true);
                menu2.cam2.SetActive(true);
                UIPixelation.SetActive(true);
            }
        }
        else if(!deathScreen.activeSelf)
        {
            MAP.gameObject.SetActive(false);
            mainCamera.SetActive(true);
            Menu.gameObject.SetActive(true);
            UIPixelation.SetActive(true);

            PhotonNetwork.LeaveRoom();
            inRoom = false;
            connected = false;
        }

        if (screen == 1)
        {
            if (!deathScreen.activeSelf)
            {
                deathScreen.SetActive(true);
                deathScreenScoreText.text = $"Final Score: {GetComponent<Leaderboard>().lastScore}";
                deathTime = Time.time;

                deathScreenPanel.color += new Color32(0, 0, 0, 255);
                deathScreenText.color += new Color32(0, 0, 0, 255);
                deathScreenScoreText.color += new Color32(0, 0, 0, 255);

                //play death sound
                audioSource.clip = deathSound;
                audioSource.Play();
                originalVolume = audioSource.volume;
                interpolateDeathSound = true;
                interpolateMusicSound = false;
            }
            
            deathScreenPanel.color -= new Color32(0, 0, 0, 5);
            deathScreenText.color -= new Color32(0, 0, 0, 5);
            deathScreenScoreText.color -= new Color32(0, 0, 0, 5);
        }
        else
        {
            if (!deathScreen2.activeSelf)
            {
                deathScreen2.SetActive(true);
                deathScreenScoreText2.text = $"Final Score: {GetComponent<Leaderboard>().lastScore}";
                deathTime = Time.time;
                
                deathScreenPanel2.color += new Color32(0, 0, 0, 255);
                deathScreenText2.color += new Color32(0, 0, 0, 255);
                deathScreenScoreText2.color += new Color32(0, 0, 0, 255);

                //play death sound
                audioSource.clip = deathSound;
                audioSource.Play();
                originalVolume = audioSource.volume;
                interpolateDeathSound = true;
                interpolateMusicSound = false;
            }

            deathScreenPanel2.color -= new Color32(0, 0, 0, 5);
            deathScreenText2.color -= new Color32(0, 0, 0, 5);
            deathScreenScoreText2.color -= new Color32(0, 0, 0, 5);
        }

        if ((screen == 1 && deathScreenPanel.color.a <= 0) ||
            (screen == 2 && deathScreenPanel2.color.a <= 0))
        {
            if (screen == 1)
                deathScreen.SetActive(false);
            else
                deathScreen2.SetActive(false);

            //play music after death screen ended
            audioSource.volume -= 0.05f;
            audioSource.clip = musicSound;
            audioSource.Play();
            interpolateMusicSound = true;
            interpolateDeathSound = false;

            ChangeCursor(GetComponent<changeCursor>().menuCursorTexture);
        }
        else
        {
            yield return new WaitForSeconds(0.05f);
            StartCoroutine(activeMenu(screen));
        }
    }

    public void activeMenu()
    {
        ChangeCursor(GetComponent<changeCursor>().menuCursorTexture);
        if (!coop)
        {
            PhotonNetwork.LeaveRoom();
            inRoom = false;
            connected = false;

            Menu.gameObject.SetActive(true);
            mainCamera.SetActive(true);
        }
    }

    private void ChangeCursor(Texture2D texture)
    {
        if(Application.platform != RuntimePlatform.Android)
            GetComponent<changeCursor>().cursorTexture = texture;
    }

    private void OnConnectedToMaster()
    {
        PhotonNetwork.JoinLobby(TypedLobby.Default);
    }

    private void OnJoinedLobby()
    {
        connected = true;
        Debug.Log("Joined Lobby");
    }

    private void OnJoinedRoom()
    {
        MAP.gameObject.SetActive(true);

        Debug.Log("Joined Room");
        inRoom = true;
        if (!coop)
        {
            ChangeCursor(GetComponent<changeCursor>().gameCursorTexture);

            spawnScript.spawn("Player", playerSpawn, 0);

            Menu.gameObject.SetActive(false);
            mainCamera.SetActive(false);
            UIPixelation.SetActive(false);
            loadingPlayer1 = false;

            if (sfx)
            {
                foreach (GameObject portal in GameObject.FindGameObjectsWithTag("portal"))
                {
                    portal.GetComponent<AudioSource>().Play();
                }
            }
        }
        else
        {
            if (spawnPlayer1)
            {
                spawnPlayer(1);
                spawnPlayer1 = false;
            }
            if (spawnPlayer2)
            {
                spawnPlayer(2);
                spawnPlayer2 = false;
            }
        }

        if (Application.platform != RuntimePlatform.Android)
        {
            //InvokeRepeating("rotatePortals", 0f, 0.1f);
            InvokeRepeating("findPlayer", 0f, 1f);
        }
    }
}