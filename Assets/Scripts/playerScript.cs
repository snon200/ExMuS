using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;
using System.Collections.Generic;

public class playerScript : MonoBehaviour
{
    [Header("Components")]
    public PhotonView photonView;
    public Camera mainCamera;
    public GameObject body;
    public CircleCollider2D hitboxCollider;
    public Canvas nameTag;
    public Canvas upgradeMenu;
    public Canvas levelupMenu;
    public Button levelupUpgrade1;
    public Button levelupUpgrade2;
    public Button levelupUpgrade3;
    public PhotonView hpBarView;
    public GameObject pausePanel;
    public Image randomUpgradeButton;
    public Sprite unpressedButton;
    public Sprite pressedButton;

    [Header("Stats")]
    public float velocity;
    public float fireRate;
    public float damage;
    public double health = 100;
    public double damageFactor = 1f;
    public int magazine;
    public int points = 0;
    public double maxHealth = 100;
    public float pointMagnet;
    public float bulletSize = 1f;
    public float bulletRange;
    public float bulletSpeed;
    public float critChance;
    public int spentPoints = 0;
    public bool invisible = false;

    [Header("HUD")]
    public Transform xpBar;
    public TextMeshProUGUI hpText;
    public TextMeshProUGUI ammoText;
    public TextMeshProUGUI pointsText;
    public Camera minimapCam;
    public GameObject mapCam;
    public GameObject minimapObject;
    public GameObject mapObject;
    public Canvas hudCanvas;
    public RenderTexture minimapTexture;
    public RenderTexture minimapTexture2;
    public GameObject mapSelfObject;

    [Header("Sounds")]
    public AudioSource audioSource;
    public AudioClip shootSound;
    public AudioClip reloadSound;
    public AudioClip pickupSound;
    public AudioClip rocketShootSound;
    public AudioClip rocketReloadSound;
    public AudioClip sniperBoltActionSound;
    public AudioClip buySound;

    [Header("Effects")]
    public Texture damageTex;
    public GameObject damagePopupText;
    public GameObject fireParticles;

    public GameObject muzzleFlash;
    public GameObject spawnParticles;
    public GameObject stopParticles;

    [Header("Accessories")]
    public Sprite[] faces;
    public SpriteRenderer face;
    public int currFace;

    private float velocityFactor = 1f;

    private float shootTime = 0;
    private float shootPitch = 1f;

    private Vector2 newPos;
    private Vector2 velocityChange;
    private Vector2 prevVelocityChange;
    private GameObject networkScripts;
    private GameObject shooter;

    private float damageTime = 0;
    private bool showDamage = false;
    private float damageShowTime;

    private bool reloading = false;
    private float reloadTime;
    private float reloadSpeed = 1f;

    private GUIStyle textStyle = new GUIStyle();
    private GUIStyle textStyle2 = new GUIStyle();
    private GUIStyle textStyle3 = new GUIStyle();

    private float fov = 4.5f;

    private string[] GunTypes = { "gun", "doubleShot", "shotgun", "rocketLauncher", "machineGun", "sniper" };
    private Dictionary<string, string> statUpgrades = new Dictionary<string, string>(){ { "movementSpeed", "Movement Speed" }, { "fireRate", "Fire Rate" }, { "damage", "Damage" }, { "health", "Max Health" },
        { "bulletSpeed", "Bullet Speed" }, { "fov", "Field Of View" }, { "bulletRange", "Bullet Range" }, { "pointMagnet", "Point Magnet" }, { "reloadSpeed", "Reload Speed" }, { "critChance", "Crit Chance" } };

    private string gunType = "gun";
    private bool behindGun = false;
    private Color32 insideColor;
    private Color32 outlineColor;

    private bool teleport = false;
    private float teleportTime = 0;

    private bool build = false;
    private float buildTime = 0;

    private Vector2 mousePosition;

    private int ammo;
    private int ammoConsumption = 1;

    private bool recoil = false;
    private float recoilTime = 0;
    private Vector2 recoilPos;
    private float recoilAmount = 0.15f;

    private bool knockback = false;
    private float knockbackTime = 0;
    private Vector2 knockbackPos;
    private float knockbackAmount = 1.4f; //the lower the greater
    //private float knockbackAmount = 3f; //the lower the greater

    private bool android = false;
    private Vector2 moveVec;

    [Header("Bullet Casings")]
    public GameObject bulletCasingPrefab;
    public GameObject shotgunCasingPrefab;
    public GameObject rocketCasingPrefab;

    [Header("Misc")]
    public GameObject MobileStickController;
    public Joystick moveJoystick;
    public Joystick shootJoystick;
    public Button androidTeleportButton;
    public Button androidBuildButton;
    public Button androidInvisibleButton;

    public float invisibleTime = 0;
    private bool invisibleEnabled = false;
    private float invisiblePeriod = 2f;

    public int screen = 1;
    private bool coop = false;
    private KeyCode up = KeyCode.W;
    private KeyCode down = KeyCode.S;
    private KeyCode right = KeyCode.D;
    private KeyCode left = KeyCode.A;
    private KeyCode menu = KeyCode.Escape;
    private KeyCode upgrademenu = KeyCode.Tab;
    private KeyCode mapButton = KeyCode.M;
    private KeyCode droppoint = KeyCode.F;
    private KeyCode toggleshoot;
    private KeyCode reloadkey = KeyCode.R;
    private KeyCode teleportKey = KeyCode.Space;
    private KeyCode buildKey = KeyCode.Mouse1;
    private KeyCode invisibleKey = KeyCode.LeftShift;
    private KeyCode aimUp;
    private KeyCode aimDown;
    private KeyCode aimRight;
    private KeyCode aimLeft;
    private bool shootToggle = false;

    public Canvas pauseMenu;
    public GameObject singlePauseMenu;
    public GameObject screen1PauseMenu;
    public GameObject screen2PauseMenu;

    private int screenHeight;
    private int screenWidth;
    public CameraShake cameraShake;
    private GameObject[] players;

    public GameObject bodyShadow;
    public GameObject gunShadow;
    public GameObject hitSprite;

    private bool exit = false;
    private bool randomUpgrade = false;
    private GameObject[] portals;

    private float nextMilestone = 7; //next milestone of kills for level up
    private float prevMilestone = 0; //last completed milestone
    private static float milestoneIncrease = 1.8f; //amount of increase between milestones
    private int levelupReward = 4;
    private int kills; //current number of kills
    [HideInInspector] public int Kills {
        get { return kills; }
        set {
            kills = value;

            xpBar.localScale = new Vector3((kills - prevMilestone) / (nextMilestone - prevMilestone), 1, 1);

            if (kills >= nextMilestone || kills == 1) //if reached level up milestone
            {
                prevMilestone = kills;

                nextMilestone *= milestoneIncrease;
                toggleLevelupMenu();

                xpBar.localScale = new Vector3(0, 1, 1); //reset xp bar
                levelupReward++;
            }
        }
    }

    private void Start()
    {
        networkScripts = GameObject.Find("NETWORK_SCRIPTS");

        if (networkScripts.GetComponent<roomMan>().sfx)
        {
            audioSource.enabled = true;
            audioSource.volume = networkScripts.GetComponent<roomMan>().sfxVolume;
        }
        else
        {
            audioSource.enabled = false;
        }

        faces = networkScripts.GetComponent<roomMan>().faces;

        gunShadow = transform.Find("gunShadow").gameObject;
        gunShadow.GetComponent<SpriteShadow>().owner = body.transform.Find(gunType).gameObject;
        gunShadow.GetComponent<SpriteRenderer>().sprite = body.transform.Find(gunType).GetComponent<SpriteRenderer>().sprite;

        //enable spawn protection
        invisible = true;
        invisibleTime = Time.time;

        Instantiate(spawnParticles, transform);

        if (photonView.isMine)
        {
            screenHeight = Screen.height;
            screenWidth = Screen.width;

            if (Application.platform == RuntimePlatform.Android)
            {
                android = true;
                velocity += 0.002f;
                MobileStickController.GetComponent<Canvas>().targetDisplay = 0;
                upgradeMenu.transform.Find("abilities").Find("teleport").GetChild(3).GetComponent<Text>().text = "";
                upgradeMenu.transform.Find("abilities").Find("build").GetChild(3).GetComponent<Text>().text = "";
                upgradeMenu.transform.Find("abilities").Find("invisible").GetChild(3).GetComponent<Text>().text = "";
            }
            else
            {
                MobileStickController.SetActive(false);
            }

            mapSelfObject.SetActive(true);

           /* for (int i = 1; i < upgradeMenu.transform.childCount; i++)
            {
                upgradeMenu.transform.GetChild(i).localScale *= (float)screenWidth / (float)1366;
                upgradeMenu.transform.GetChild(i).localPosition = new Vector2(upgradeMenu.transform.GetChild(i).localPosition.x * ((float)screenWidth / (float)1366),
                    upgradeMenu.transform.GetChild(i).localPosition.y * ((float)screenHeight / (float)768));
            }*/

            if (networkScripts.GetComponent<roomMan>().coop)
            {
                coop = true;
                singlePauseMenu.SetActive(false);
                if (screen == 1)
                {
                    screen1PauseMenu.SetActive(true);
                    mainCamera.GetComponent<Camera>().rect = new Rect(new Vector2(0, 0.5f), new Vector2(1, 0.5f));
                    insideColor = networkScripts.GetComponent<roomMan>().insideColor;
                    outlineColor = networkScripts.GetComponent<roomMan>().outlineColor;
                    currFace = networkScripts.GetComponent<roomMan>().currFace;

                    menu = KeyCode.Escape;
                    toggleshoot = KeyCode.Space;
                    teleportKey = KeyCode.Alpha1;
                    buildKey = KeyCode.Alpha2;
                    invisibleKey = KeyCode.Alpha3;
                    aimUp = KeyCode.U;
                    aimDown = KeyCode.J;
                    aimRight = KeyCode.K;
                    aimLeft = KeyCode.H;

                    upgradeMenu.transform.Find("abilities").Find("teleport").GetChild(3).GetComponent<Text>().text = "(1)";
                    upgradeMenu.transform.Find("abilities").Find("build").GetChild(3).GetComponent<Text>().text = "(2)";
                    upgradeMenu.transform.Find("abilities").Find("invisible").GetChild(3).GetComponent<Text>().text = "(3)";

                    for (int i = 1; i < upgradeMenu.transform.childCount; i++)
                    {
                        upgradeMenu.transform.GetChild(i).localScale = new Vector2(upgradeMenu.transform.GetChild(i).localScale.x * 0.7f, upgradeMenu.transform.GetChild(i).localScale.y * 0.7f);
                        upgradeMenu.transform.GetChild(i).localPosition = new Vector2(upgradeMenu.transform.GetChild(i).localPosition.x, upgradeMenu.transform.GetChild(i).localPosition.y + screenHeight / 4);
                    }
                }
                else
                {
                    screen2PauseMenu.SetActive(true);
                    mainCamera.GetComponent<Camera>().rect = new Rect(new Vector2(0, 0), new Vector2(1, 0.5f));
                    minimapCam.GetComponent<Camera>().targetTexture = minimapTexture2;
                    minimapCam.transform.GetChild(0).GetChild(0).GetChild(0).GetComponent<RawImage>().texture = minimapTexture2;
                    insideColor = networkScripts.GetComponent<roomMan>().insideColor2;
                    outlineColor = networkScripts.GetComponent<roomMan>().outlineColor2;
                    currFace = networkScripts.GetComponent<roomMan>().currFace2;

                    up = KeyCode.UpArrow;
                    down = KeyCode.DownArrow;
                    right = KeyCode.RightArrow;
                    left = KeyCode.LeftArrow;
                    menu = KeyCode.End;
                    upgrademenu = KeyCode.Keypad4;
                    droppoint = KeyCode.Keypad6;
                    toggleshoot = KeyCode.KeypadEnter;
                    reloadkey = KeyCode.Keypad0;
                    teleportKey = KeyCode.Keypad7;
                    buildKey = KeyCode.Keypad8;
                    invisibleKey = KeyCode.Keypad9;
                    aimUp = KeyCode.Keypad5;
                    aimDown = KeyCode.Keypad2;
                    aimRight = KeyCode.Keypad3;
                    aimLeft = KeyCode.Keypad1;

                    upgradeMenu.transform.Find("abilities").Find("teleport").GetChild(3).GetComponent<Text>().text = "(numpad 7)";
                    upgradeMenu.transform.Find("abilities").Find("build").GetChild(3).GetComponent<Text>().text = "(numpad 8)";
                    upgradeMenu.transform.Find("abilities").Find("invisible").GetChild(3).GetComponent<Text>().text = "(numpad 9)";

                    for (int i = 1; i < upgradeMenu.transform.childCount; i++)
                    {
                        upgradeMenu.transform.GetChild(i).localScale = new Vector2(upgradeMenu.transform.GetChild(i).localScale.x * 0.7f, upgradeMenu.transform.GetChild(i).localScale.y * 0.7f);
                        upgradeMenu.transform.GetChild(i).localPosition = new Vector2(upgradeMenu.transform.GetChild(i).localPosition.x, upgradeMenu.transform.GetChild(i).localPosition.y - screenWidth / 4);
                    }
                }
            }
            else
            {
                insideColor = networkScripts.GetComponent<roomMan>().insideColor;
                outlineColor = networkScripts.GetComponent<roomMan>().outlineColor;
                currFace = networkScripts.GetComponent<roomMan>().currFace;
            }

            mainCamera.gameObject.SetActive(true);
            cameraShake = mainCamera.GetComponent<CameraShake>();
            players = GameObject.FindGameObjectsWithTag("Player");

            textStyle.normal.textColor = Color.black;
            textStyle.fontSize = (int)(screenHeight / 36f);
            textStyle2.alignment = TextAnchor.MiddleCenter;
            textStyle2.normal.textColor = Color.white;
            textStyle2.fontSize = (int)(screenHeight / 41f);
            textStyle3 = textStyle;
            textStyle3.alignment = TextAnchor.MiddleRight;
            newPos = transform.position;
            ammo = magazine;
            reloadTime = reloadSound.length;
            health = maxHealth;
            
            photonView.RPC("changeFace", PhotonTargets.AllBuffered, currFace);
            photonView.RPC("changeColor", PhotonTargets.AllBuffered, insideColor.r, insideColor.g, insideColor.b,
                            outlineColor.r, outlineColor.g, outlineColor.b);

            mapCam = GameObject.Find("MapCamera");
            mapCam.SetActive(false);
            setMinimap();

            StartCoroutine(onGuiData());

            portals = GameObject.FindGameObjectsWithTag("portal");

            Kills = 0; //initialize kills
        }
        else
        {
            MobileStickController.SetActive(false);
        }
    }

    //get single-input commands from user
    private void Update()
    {
        if (photonView.isMine)
        {
            if (!android)
            {
                if (Input.GetKeyDown(upgrademenu))
                {
                    toggleUpgradeMenu();
                    setMenuText();
                }

                if (Input.GetKeyDown(mapButton))
                {
                    ToggleMap();
                }

                if (Input.GetKeyDown(menu))
                {
                    if (pauseMenu.gameObject.activeSelf)
                    {
                        pauseMenu.gameObject.SetActive(false);
                    }
                    else
                    {
                        pauseMenu.gameObject.SetActive(true);
                        if (coop)
                        {
                            if (screen == 1)
                            {
                                screen1PauseMenu.transform.Find("No").GetComponent<Button>().Select();
                            }
                            else
                            {
                                screen2PauseMenu.transform.Find("No").GetComponent<Button>().Select();
                            }
                        }
                    }
                }

                if (Input.GetKeyDown(droppoint))
                {
                    if (points > 0)
                    {
                        points--;
                        Vector2 pos = Camera.main.ScreenToWorldPoint(new Vector2(Input.mousePosition.x, Input.mousePosition.y));
                        pos = new Vector2(pos.x + Random.Range(-0.1f, 0.1f), pos.y + Random.Range(-0.1f, 0.1f));
                        PhotonNetwork.Instantiate("pointDrop", new Vector2(pos.x, pos.y), new Quaternion(), 0);
                    }
                }

                if (teleport)
                {
                    if (Input.GetKeyDown(teleportKey) && Time.time >= (teleportTime + 2f))
                    {
                        teleportTime = Time.time;
                        body.transform.position = new Vector3(mainCamera.ScreenToWorldPoint(mousePosition).x, mainCamera.ScreenToWorldPoint(mousePosition).y, 0);
                    }
                }

                if (build)
                {
                    if (Input.GetKeyDown(buildKey) && Time.time >= (buildTime + 2f))
                    {
                        buildTime = Time.time;
                        if (coop)
                        {
                            PhotonNetwork.Instantiate("wall", mainCamera.ScreenToWorldPoint(mousePosition) - (body.transform.up * 2f), body.transform.rotation, 0);
                        }
                        else
                        {
                            PhotonNetwork.Instantiate("wall", mainCamera.ScreenToWorldPoint(Input.mousePosition), body.transform.rotation, 0);
                        }
                    }
                }

                if (invisibleEnabled)
                {
                    if (Input.GetKeyDown(invisibleKey) && Time.time >= (invisibleTime + 5f))
                    {
                        invisibleTime = Time.time;
                        invisible = true;
                    }
                }

                if (Input.GetKey(reloadkey))
                {
                    if (!reloading)
                    {
                        reload();
                    }
                }
            }
        }
    }

    //get/update continuous position-related commands
    private void FixedUpdate()
    {
        if (photonView.isMine)
        {
            rotation();

            if (cameraShake.shakeDuration == 0)
            {
                mainCamera.transform.position = Vector3.Lerp(mainCamera.transform.position, new Vector3(body.transform.position.x + body.transform.up.x / 3f,
                    body.transform.position.y + body.transform.up.y / 3f, mainCamera.transform.position.z), Time.deltaTime);
            }
            minimapCam.transform.position = new Vector3(body.transform.position.x, body.transform.position.y, minimapCam.transform.position.z);

            if (android)
            {
                moveVec = new Vector2(moveJoystick.Horizontal, moveJoystick.Vertical) * velocity * velocityFactor;
                newPos += moveVec;

                if (shootJoystick.Horizontal != 0 || shootJoystick.Vertical != 0 && !upgradeMenu.gameObject.activeSelf)
                {
                    TryShoot();
                }
            }
            else
            {
                if (Input.GetKey(left))
                {
                    if (Input.GetKey(down) || Input.GetKey(up))
                    {
                        newPos.x -= (velocity * velocityFactor) / 1.5f;
                    }
                    else
                    {
                        newPos.x -= velocity * velocityFactor;
                    }
                }
                if (Input.GetKey(right))
                {
                    if (Input.GetKey(down) || Input.GetKey(up))
                    {
                        newPos.x += (velocity * velocityFactor) / 1.5f;
                    }
                    else
                    {
                        newPos.x += velocity * velocityFactor;
                    }
                }
                if (Input.GetKey(up))
                {
                    if (Input.GetKey(left) || Input.GetKey(right))
                    {
                        newPos.y += (velocity * velocityFactor) / 1.5f;
                    }
                    else
                    {
                        newPos.y += velocity * velocityFactor;
                    }
                }
                if (Input.GetKey(down))
                {
                    if (Input.GetKey(left) || Input.GetKey(right))
                    {
                        newPos.y -= (velocity * velocityFactor) / 1.5f;
                    }
                    else
                    {
                        newPos.y -= velocity * velocityFactor;
                    }
                }
            }

            velocityChange = new Vector2(newPos.x - transform.position.x, newPos.y - transform.position.y);
            transform.position = Vector2.Lerp(transform.position, newPos, Time.deltaTime * 2f);

            if (!coop && !android)
            {
                if (Input.GetKey(KeyCode.Mouse0) && !upgradeMenu.gameObject.activeSelf)
                {
                    TryShoot();
                }
            }
            else if (!android)
            {
                if (Input.GetKeyDown(toggleshoot))
                {
                    if (shootToggle)
                    {
                        shootToggle = false;
                    }
                    else
                    {
                        shootToggle = true;
                    }
                }
                if (shootToggle && !upgradeMenu.gameObject.activeSelf)
                {
                    TryShoot();
                }
            }

            //if invisible and time is up and not in upgrade or levelup menu
            if (invisible = true && Time.time >= (invisibleTime + invisiblePeriod) &&
                !upgradeMenu.gameObject.activeSelf && !levelupMenu.gameObject.activeSelf && !mapObject.activeSelf)
            {
                //set invisible false
                invisible = false;
                body.SetActive(true);
                //nameTag.gameObject.SetActive(true);
            }
            else //if time is not up or still in upgrade menu
            {
                //set invisible true
                invisible = true;
                body.SetActive(false);
                //nameTag.gameObject.SetActive(false);
            }

            if (reloading)
            {
                if (Time.time >= (shootTime + reloadTime))
                {
                    reloading = false;
                    ammo = magazine;

                    FlashStatColor(new Color32(32, 138, 85, 255), ammoText);

                    //enable gun
                    body.transform.Find(gunType).gameObject.SetActive(true);
                    gunShadow.SetActive(true);
                }
            }

            if (health <= 0)
            {
                StartCoroutine(initiateDeath());
            }
            else if (health > maxHealth)
            {
                health = maxHealth;
            }

            if ((Time.time - damageTime) <= damageShowTime)
            {
                if (!showDamage)
                    showDamage = true;
            }
            else
            {
                if (showDamage)
                    showDamage = false;
            }

            if (knockback)
                Knockback();
            
            RotationAnim();
        }
        else
        {
            //MobileStickController.SetActive(false);

            //update invisibility
            if (invisible)
            {
                body.SetActive(false);
                nameTag.gameObject.SetActive(false);
            }
            else
            {
                body.SetActive(true);
                nameTag.gameObject.SetActive(true);
            }
        }

        //set nametag position
        nameTag.transform.position = new Vector3(body.transform.position.x, body.transform.position.y, nameTag.transform.position.z);

        //set gun position
        if (!recoil)
        {
            gunPosition();
        }
        else
        {
            Recoil();
        }
    }

    //try to initiate shooting if conditions allow it
    private void TryShoot()
    {
        if (ammo >= ammoConsumption && !reloading) //if enough ammo to shoot and not currently reloading
        {
            if (Time.time >= (shootTime + fireRate)) //if fire rate passed
            {
                shoot();
            }
        }
        else if (!reloading && Time.time >= (shootTime + 0.2f)) //if not enough ammo and not currently reloading
        {
            reload();
        }
    }

    private static float MAX_ROTATION = 40f; //max rotation allowed for the player
    private static float DIRECTION_TOLERANCE = 0.05f; //min velocity change needed to spawn particles
    //animate sprite rotation based on movement direction
    private void RotationAnim()
    {
        float newRotX = body.transform.rotation.eulerAngles.x;
        float newRotY = body.transform.rotation.eulerAngles.y;

        //slowly return to base rotation
        if (newRotX > 0)
            newRotX -= 1f;
        else
            newRotX += 1f;
        
        if (newRotY > 0)
            newRotY -= 1f;
        else
            newRotY += 1f;

        //set rotation amount
        Vector3 diffPos = new Vector3(newPos.x, newPos.y, 0) - transform.position;
        newRotX += diffPos.x * 20f;
        newRotY += diffPos.y * 20f;

        //set body rotation
        body.transform.rotation = Quaternion.Euler(Mathf.Clamp(newRotX, -MAX_ROTATION, MAX_ROTATION), Mathf.Clamp(newRotY, -MAX_ROTATION, MAX_ROTATION), body.transform.rotation.eulerAngles.z);

        //if changed direction
        if ((velocityChange.x - prevVelocityChange.x) > DIRECTION_TOLERANCE || (velocityChange.y - prevVelocityChange.y) > DIRECTION_TOLERANCE ||
            (velocityChange.x - prevVelocityChange.x) < -DIRECTION_TOLERANCE || (velocityChange.y - prevVelocityChange.y) < -DIRECTION_TOLERANCE)
        {
            //spawn stop particles
            Instantiate(stopParticles, body.transform);
        }
        prevVelocityChange = velocityChange;
    }

    public void exitToMenu()
    {
        exit = true;
        if (coop)
        {
            if (screen == 1)
            {
                networkScripts.GetComponent<roomMan>().menu1.gameObject.SetActive(true);
                networkScripts.GetComponent<roomMan>().menu1.GetComponent<Menu>().cam1.SetActive(true);
            }
            else
            {
                networkScripts.GetComponent<roomMan>().menu2.gameObject.SetActive(true);
                networkScripts.GetComponent<roomMan>().menu2.GetComponent<Menu>().cam2.SetActive(true);
            }
        }
        else
        {
            networkScripts.GetComponent<roomMan>().activeMenu();
        }

        StartCoroutine(initiateDeath());
    }

    public void exitPauseMenu()
    {
        pauseMenu.gameObject.SetActive(false);
    }

    private void setMinimap()
    {
        minimapObject.transform.GetChild(0).localScale /= ((float)1080 / (float)screenHeight);
        minimapObject.transform.GetChild(0).localPosition = new Vector3(minimapObject.transform.GetChild(0).localPosition.x / ((float)1080 / (float)screenHeight),
            minimapObject.transform.GetChild(0).localPosition.y / ((float)1080 / (float)screenHeight));
        minimapObject.transform.GetChild(1).localScale /= ((float)1080 / (float)screenHeight);
        minimapObject.transform.GetChild(1).localPosition = new Vector3(minimapObject.transform.GetChild(1).localPosition.x / ((float)1080 / (float)screenHeight),
            minimapObject.transform.GetChild(1).localPosition.y / ((float)1080 / (float)screenHeight));

        minimapCam.gameObject.SetActive(true);
        hudCanvas.gameObject.SetActive(true);
    }

    public void androidTeleport()
    {
        if (Time.time >= (teleportTime + 2f))
        {
            teleportTime = Time.time;
            //teleport player in the position of their aiming
            //body.transform.position = mainCamera.ScreenToWorldPoint(mousePosition) + (body.transform.up * 3f);

            //teleport player in the position of their movement
            body.transform.position += new Vector3(moveJoystick.Horizontal * 5f, moveJoystick.Vertical * 5f, 0);
        }
    }

    public void androidBuild()
    {
        if (Time.time >= (buildTime + 2f))
        {
            buildTime = Time.time;
            PhotonNetwork.Instantiate("wall", mainCamera.ScreenToWorldPoint(mousePosition) + (body.transform.up), body.transform.rotation, 0);
        }
    }

    public void androidInvisible()
    {
        if (Time.time >= (invisibleTime + 6f))
        {
            invisibleTime = Time.time;
            invisible = true;
        }
    }

    public void toggleLevelupMenu()
    {
        ToggleMenu(!levelupMenu.gameObject.activeSelf);

        if (!levelupMenu.gameObject.activeSelf) //on open levelup menu
        {
            setMenuText();

            //set random level up upgrades
            List<string> keyList = new List<string>(statUpgrades.Keys); //create list of keys from dictionary

            //remove previous upgrade listeners
            levelupUpgrade1.onClick.RemoveAllListeners();
            levelupUpgrade2.onClick.RemoveAllListeners();
            levelupUpgrade3.onClick.RemoveAllListeners();

            string upgrade1 = keyList[Random.Range(0, keyList.Count-1)];
            levelupUpgrade1.onClick.AddListener(delegate { toggleLevelupMenu(); }); //add toggle menu event
            for (int i = 0; i < levelupReward; i++)
                levelupUpgrade1.onClick.AddListener(delegate { upgrade(upgrade1); }); //add upgrade event
            levelupUpgrade1.transform.GetChild(0).GetComponent<Text>().text = statUpgrades[upgrade1]; //set upgrade text

            string upgrade2 = keyList[Random.Range(0, keyList.Count - 1)];
            levelupUpgrade2.onClick.AddListener(delegate { toggleLevelupMenu(); }); //add toggle menu event
            for (int i = 0; i < levelupReward; i++)
                levelupUpgrade2.onClick.AddListener(delegate { upgrade(upgrade2); }); //add upgrade event
            levelupUpgrade2.transform.GetChild(0).GetComponent<Text>().text = statUpgrades[upgrade2]; //set upgrade text

            string upgrade3 = keyList[Random.Range(0, keyList.Count - 1)];
            levelupUpgrade3.onClick.AddListener(delegate { toggleLevelupMenu(); }); //add toggle menu event
            for (int i = 0; i < levelupReward; i++)
                levelupUpgrade3.onClick.AddListener(delegate { upgrade(upgrade3); }); //add upgrade event
            levelupUpgrade3.transform.GetChild(0).GetComponent<Text>().text = statUpgrades[upgrade3]; //set upgrade text

            free = true; //set free upgrade
        }

        levelupMenu.gameObject.SetActive(!levelupMenu.gameObject.activeSelf);
    }

    public void toggleUpgradeMenu()
    {
        ToggleMenu(!upgradeMenu.gameObject.activeSelf);

        if (!upgradeMenu.gameObject.activeSelf) //on open upgrade menu
        {
            setMenuText();

            if (coop)
                upgradeMenu.transform.GetChild(1).GetChild(1).GetChild(0).GetComponent<Button>().Select();
        }

        upgradeMenu.gameObject.SetActive(!upgradeMenu.gameObject.activeSelf);
    }

    public void ToggleRandomUpgrade()
    {
        randomUpgrade = !randomUpgrade;

        if (randomUpgrade) //enable random upgrade
        {
            randomUpgradeButton.sprite = pressedButton;
            StartCoroutine(RandomUpgrade());
        }
        else //disable random upgrade
        {
            randomUpgradeButton.sprite = unpressedButton;
        }
    }

    private IEnumerator RandomUpgrade()
    {
        if (!randomUpgrade)
            yield break;

        if (points > 0)
        {
            if (points >= 50 && (!teleport || !build || !behindGun || !invisibleEnabled) && health > (maxHealth / 2) && !gunType.Equals("gun")) //if able to upgrade abilities and doesn't need hp and gun was already upgraded
            {
                int chooseUpgrade = Random.Range(0, 4);
                switch (chooseUpgrade)
                {
                    case 0:
                        upgrade("teleport");
                        break;
                    case 1:
                        upgrade("build");
                        break;
                    case 2:
                        upgrade("behindGun");
                        break;
                    case 3:
                        upgrade("invisible");
                        break;
                }
            }
            else if (points >= 30 && gunType.Equals("gun") && health > (maxHealth / 2)) //if able to upgrade weapon and doesn't need hp
            {
                int chooseUpgrade = Random.Range(0, 5);
                switch (chooseUpgrade)
                {
                    case 0:
                        upgrade("shotgun");
                        break;
                    case 1:
                        upgrade("doubleShot");
                        break;
                    case 2:
                        upgrade("rocketLauncher");
                        break;
                    case 3:
                        upgrade("machineGun");
                        break;
                    case 4:
                        upgrade("sniper");
                        break;
                }
            }
            else
            {
                int chooseUpgrade;
                if (health < (maxHealth / 2)) //player needs healing urgently
                    chooseUpgrade = Random.Range(0, 40);
                else if (health < (maxHealth - (maxHealth / 10))) //player needs healing
                    chooseUpgrade = Random.Range(0, 20);
                else //player doesn't need healing
                    chooseUpgrade = Random.Range(0, 12);

                int upgradeCount = 1;
                if (points >= 5)
                    upgradeCount = 5;
                for (int i = 0; i < upgradeCount; i++)
                {
                    switch (chooseUpgrade)
                    {
                        case 0:
                            upgrade("movementSpeed");
                            break;
                        case 1:
                            upgrade("fireRate");
                            break;
                        case 2:
                            upgrade("damage");
                            break;
                        case 3:
                            upgrade("health");
                            break;
                        case 4:
                            upgrade("bulletSpeed");
                            break;
                        case 5:
                            upgrade("ammo");
                            break;
                        case 6:
                            upgrade("bulletSize");
                            break;
                        case 7:
                            upgrade("fov");
                            break;
                        case 8:
                            upgrade("bulletRange");
                            break;
                        case 9:
                            upgrade("pointMagnet");
                            break;
                        case 10:
                            upgrade("reloadSpeed");
                            break;
                        case 11:
                            upgrade("critChance");
                            break;

                        default:
                            upgrade("heal1");
                            break;
                    }
                }
            }
        }

        yield return new WaitForSeconds(2f);
        StartCoroutine(RandomUpgrade());
    }

    [PunRPC]
    private void setGun(string newGunType)
    {
        for (int i = 1; i < body.transform.childCount; i++)
        {
            foreach (string type in GunTypes)
            {
                if (body.transform.GetChild(i).name.Equals(type) && !body.transform.GetChild(i).name.Equals(newGunType))
                    body.transform.GetChild(i).gameObject.SetActive(false);
            }
        }
        body.transform.Find(newGunType).gameObject.SetActive(true);

        //set gun shadow
        GameObject newGun = body.transform.Find(newGunType).gameObject;
        if (newGunType.Equals("gun") || newGunType.Equals("shotgun") || newGunType.Equals("machineGun"))
        {
            gunShadow.GetComponent<SpriteShadow>().owner = newGun;
            gunShadow.GetComponent<SpriteRenderer>().sprite = newGun.GetComponent<SpriteRenderer>().sprite;
            gunShadow.transform.GetChild(0).gameObject.SetActive(false);
        }
        else if(newGunType.Equals("doubleShot") || newGunType.Equals("rocketLauncher") || newGunType.Equals("sniper"))
        {
            gunShadow.GetComponent<SpriteShadow>().owner = newGun.transform.GetChild(0).gameObject;
            gunShadow.GetComponent<SpriteRenderer>().sprite = newGun.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite;
            gunShadow.transform.GetChild(0).gameObject.SetActive(true);
            gunShadow.transform.GetChild(0).GetComponent<SpriteShadow>().owner = newGun.transform.GetChild(1).gameObject;
            gunShadow.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = newGun.transform.GetChild(1).GetComponent<SpriteRenderer>().sprite;
        }

        photonView.RPC("changeGunSize", PhotonTargets.AllBuffered, "x", bulletSize);
    }

    private void selectGun()
    {
        photonView.RPC("setGun", PhotonTargets.AllBuffered, gunType);

        for (int i = 1; i < upgradeMenu.transform.Find("guns").childCount; i++)
        {
            upgradeMenu.transform.Find("guns").GetChild(i).GetChild(0).GetComponent<Image>().color = new Color32(170, 170, 170, 255);
        }
    }

    private void Knockback()
    {
        if (knockbackTime == 0)
            knockbackPos = body.transform.position - body.transform.up / knockbackAmount;
        knockbackTime += 6f * Time.deltaTime;
        if (knockbackTime >= 1.0f)
        {
            knockbackTime = 0;
            knockback = false;
        }
        else
        {
            body.transform.position = Vector2.Lerp(body.transform.position, knockbackPos, 6f * Time.deltaTime);
        }
    }

    private void Recoil()
    {
        for (int i = 1; i < body.transform.childCount; i++)
        {
            if (body.transform.GetChild(i).gameObject.activeSelf)
            {
                Transform gun = body.transform.GetChild(i);

                if (recoilTime == 0) //recoil started
                    recoilPos = new Vector2(gun.localPosition.x, gun.localPosition.y - recoilAmount); //set recoil position

                recoilTime += 3f * Time.deltaTime;

                if (recoilTime >= 1.5f) //recoil ended
                {
                    recoilTime = 0;
                    recoil = false;
                }
                else if (recoilTime >= 0.5f)
                {
                    gun.localPosition = Vector2.Lerp(gun.localPosition, new Vector2(recoilPos.x, recoilPos.y + recoilAmount), 3f * Time.deltaTime);
                }
                else if (recoilTime <= 0.5f)
                {
                    gun.localPosition = Vector2.Lerp(gun.localPosition, recoilPos, 6f * Time.deltaTime);
                }
            }
        }
    }

    private void gunPosition()
    {
        for (int i = 1; i < body.transform.childCount; i++)
        {
            if (body.transform.GetChild(i).gameObject.activeSelf)
            {
                Vector3 newPos;
                switch (body.transform.GetChild(i).name)
                {
                    case "doubleShot":
                        newPos = body.transform.position + body.transform.up * ((float)(maxHealth / 400) - 0.25f);
                        break;
                    case "gun":
                        newPos = body.transform.position + body.transform.up * ((float)(maxHealth / 350));
                        break;
                    case "behindGun":
                        newPos = body.transform.position - body.transform.up * ((float)(maxHealth / 350));
                        break;
                    case "shotgun":
                        newPos = body.transform.position + body.transform.up * ((float)(maxHealth / 350));
                        break;
                    case "rocketLauncher":
                        newPos = body.transform.position + body.transform.up * ((float)(maxHealth / 400) - 0.25f);
                        break;
                    case "machineGun":
                        newPos = body.transform.position + body.transform.up * ((float)(maxHealth / 350));
                        break;
                    case "sniper":
                        newPos = body.transform.position + body.transform.up * ((float)(maxHealth / 400) - 0.25f);
                        break;

                    default:
                        newPos = body.transform.GetChild(i).position;
                        break;
                }

                body.transform.GetChild(i).position = newPos;
            }
        }
    }

    private IEnumerator changeFaceCoroutine(int newFace)
    {
        yield return new WaitForSeconds(0.1f);

        face.sprite = faces[newFace];
    }

    [PunRPC]
    private void changeFace(int newFace)
    {
        //set face
        Debug.Log("face ID: " + newFace.ToString());

        StartCoroutine(changeFaceCoroutine(newFace));
    }

    [PunRPC]
    private void changeColor(byte insideR, byte insideG, byte insideB,
        byte outlineR, byte outlineG, byte outlineB)
    {
        //set colors
        Color32 inside = new Color32(insideR, insideG, insideB, 255);
        Color32 outline = new Color32(outlineR, outlineG, outlineB, 255);

        body.transform.GetChild(0).GetComponent<SpriteRenderer>().color = outline;
        body.transform.GetChild(0).GetChild(0).GetComponent<SpriteRenderer>().color = inside;

        for (int i = 1; i < body.transform.childCount; i++)
        {
            if (body.transform.GetChild(i).tag.Equals("Gun"))
            {
                body.transform.GetChild(i).GetComponent<SpriteRenderer>().color = outline;
                body.transform.GetChild(i).GetChild(0).GetComponent<SpriteRenderer>().color = inside;
            }
            else
            {
                for (int n = 0; n < body.transform.GetChild(i).childCount; n++)
                {
                    body.transform.GetChild(i).GetChild(n).GetComponent<SpriteRenderer>().color = outline;
                    body.transform.GetChild(i).GetChild(n).GetChild(0).GetComponent<SpriteRenderer>().color = inside;
                }
            }
        }
    }

    private void setMenuText()
    {
        upgradeMenu.transform.GetChild(1).Find("movementSpeed").GetChild(1).GetComponent<Text>().text = "Movement Speed\n" + (velocity * 100).ToString("0.#");
        upgradeMenu.transform.GetChild(1).Find("fireRate").GetChild(1).GetComponent<Text>().text = "Fire Rate\n" + (25 - (fireRate * 10)).ToString("0.#");
        upgradeMenu.transform.GetChild(1).Find("damage").GetChild(1).GetComponent<Text>().text = "Damage\n" + damage.ToString("0.#");
        upgradeMenu.transform.GetChild(1).Find("health").GetChild(1).GetComponent<Text>().text = "Max Health\n" + maxHealth.ToString("0.#");
        upgradeMenu.transform.GetChild(1).Find("bulletSpeed").GetChild(1).GetComponent<Text>().text = "Bullet Speed\n" + bulletSpeed.ToString("0.#");
        upgradeMenu.transform.GetChild(1).Find("ammo").GetChild(1).GetComponent<Text>().text = "Ammo\n" + magazine.ToString("0.#");
        upgradeMenu.transform.GetChild(1).Find("bulletSize").GetChild(1).GetComponent<Text>().text = "Bullet Size\n" + bulletSize.ToString("0.#");
        upgradeMenu.transform.GetChild(1).Find("fov").GetChild(1).GetComponent<Text>().text = "Field Of View\n" + fov.ToString("0.#");
        upgradeMenu.transform.GetChild(1).Find("bulletRange").GetChild(1).GetComponent<Text>().text = "Bullet Range\n" + bulletRange.ToString("0.#");
        upgradeMenu.transform.GetChild(1).Find("pointMagnet").GetChild(1).GetComponent<Text>().text = "Point Magnet\n" + pointMagnet.ToString("0.#");
        upgradeMenu.transform.GetChild(1).Find("reloadSpeed").GetChild(1).GetComponent<Text>().text = "Reload Speed\n" + reloadSpeed.ToString("0.#");
        upgradeMenu.transform.GetChild(1).Find("critChance").GetChild(1).GetComponent<Text>().text = "Crit Chance\n" + critChance.ToString("0.#") + "%";
    }

    private bool free = false;
    public void upgrade(string stat)
    {
        if (points > 0 || free)
        {
            int spend = free? 0: 1;
            switch (stat)
            {
                case "movementSpeed":
                    velocity += 0.001f;
                    break;

                case "fireRate":
                    fireRate -= 0.007f;
                    break;

                case "damage":
                    damage += 0.25f;
                    break;

                case "health":
                    maxHealth += 5;
                    body.transform.GetChild(0).localScale = new Vector3((float)(maxHealth / 100), (float)(maxHealth / 100), 1);
                    bodyShadow.transform.localScale = body.transform.GetChild(0).localScale;
                    hpBarView.RPC("setScale", PhotonTargets.All);

                    //set scale based on max hp
                    photonView.RPC("SetNewScale", PhotonTargets.AllBuffered);
                    break;

                case "bulletSpeed":
                    bulletSpeed += 0.3f;
                    break;

                case "ammo":
                    magazine += 1;
                    break;

                case "bulletSize":
                    bulletSize += 0.05f;
                    photonView.RPC("changeGunSize", PhotonTargets.AllBuffered, "x", bulletSize);
                    break;

                case "fov":
                    fov += 0.05f;
                    mainCamera.orthographicSize += 0.05f;
                    break;

                case "bulletRange":
                    bulletRange += 0.3f;
                    photonView.RPC("changeGunSize", PhotonTargets.AllBuffered, "y", bulletRange / 3f);
                    break;

                case "pointMagnet":
                    pointMagnet += 0.5f;
                    break;

                case "reloadSpeed":
                    reloadSpeed += 0.07f;
                    break;

                case "critChance":
                    if (critChance >= 100)
                        spend = 0;
                    else
                        critChance += 1f;
                    break;

                case "heal":
                    if (health == maxHealth || points < 10)
                    {
                        spend = 0;
                    }
                    else
                    {
                        health = maxHealth;
                        spend = free? 0: 10;
                        hpBarView.RPC("setScale", PhotonTargets.All);
                    }
                    break;

                case "heal1":
                    if (health == maxHealth)
                    {
                        spend = 0;
                    }
                    else if (maxHealth <= (health + 10))
                    {
                        health = maxHealth;
                        hpBarView.RPC("setScale", PhotonTargets.All);
                    }
                    else
                    {
                        health += 10;
                        hpBarView.RPC("setScale", PhotonTargets.All);
                    }
                    break;

                case "doubleShot":
                    if (!gunType.Equals("gun") || points < 30)
                    {
                        spend = 0;
                    }
                    else
                    {
                        gunType = "doubleShot";
                        selectGun();
                        ammoConsumption++;
                        knockbackAmount *= 0.9f;
                        upgradeMenu.transform.Find("guns").Find("doubleShot").GetChild(0).GetChild(0).GetComponent<ParticleSystem>().Play();
                        spend = free? 0: 30;

                        Instantiate(spawnParticles, transform);
                    }
                    break;

                case "shotgun":
                    if (!gunType.Equals("gun") || points < 30)
                    {
                        spend = 0;
                    }
                    else
                    {
                        gunType = "shotgun";
                        selectGun();
                        ammoConsumption += 4;
                        damage /= 2;
                        fireRate *= 2f;
                        bulletSize /= 2f;
                        photonView.RPC("changeGunSize", PhotonTargets.AllBuffered, "x", bulletSize);
                        knockbackAmount *= 0.6f;
                        shootPitch = 0.5f;
                        upgradeMenu.transform.Find("guns").Find("shotgun").GetChild(0).GetChild(0).GetComponent<ParticleSystem>().Play();
                        spend = free? 0: 30;

                        Instantiate(spawnParticles, transform);
                    }
                    break;

                case "rocketLauncher":
                    if (!gunType.Equals("gun") || points < 30)
                    {
                        spend = 0;
                    }
                    else
                    {
                        gunType = "rocketLauncher";
                        selectGun();
                        ammoConsumption += 2;
                        damage *= 2;
                        fireRate *= 2f;
                        knockbackAmount *= 0.6f;
                        shootSound = rocketShootSound;
                        shootPitch = 2.5f;
                        reloadSound = rocketReloadSound;
                        recoilAmount *= 1.5f;
                        upgradeMenu.transform.Find("guns").Find("rocketLauncher").GetChild(0).GetChild(0).GetComponent<ParticleSystem>().Play();
                        spend = free? 0: 30;

                        Instantiate(spawnParticles, transform);
                    }
                    break;

                case "machineGun":
                    if (!gunType.Equals("gun") || points < 30)
                    {
                        spend = 0;
                    }
                    else
                    {
                        gunType = "machineGun";
                        selectGun();
                        damage /= 2;
                        bulletSize /= 2;
                        photonView.RPC("changeGunSize", PhotonTargets.AllBuffered, "x", bulletSize);
                        fireRate /= 5f;
                        knockbackAmount *= 1.5f;
                        magazine += 20;
                        reloadSpeed /= 2.5f;
                        bulletRange /= 1.2f;
                        recoilAmount /= 2f;
                        upgradeMenu.transform.Find("guns").Find("machineGun").GetChild(0).GetChild(0).GetComponent<ParticleSystem>().Play();
                        spend = free? 0: 30;

                        Instantiate(spawnParticles, transform);
                    }
                    break;

                case "sniper":
                    if (!gunType.Equals("gun") || points < 30)
                    {
                        spend = 0;
                    }
                    else
                    {
                        gunType = "sniper";
                        selectGun();
                        damage *= 2.5f;
                        fireRate *= 2f;
                        knockbackAmount *= 0.6f;
                        magazine /= 2;
                        reloadSpeed /= 1.8f;
                        bulletRange += 5f;
                        recoilAmount *= 2f;
                        bulletSpeed += 3f;
                        fov += 0.2f;
                        mainCamera.orthographicSize += 0.2f;
                        bulletSize /= 1.3f;
                        photonView.RPC("changeGunSize", PhotonTargets.AllBuffered, "x", bulletSize);
                        shootPitch = 5f;
                        shootSound = rocketShootSound;
                        reloadSound = rocketReloadSound;
                        upgradeMenu.transform.Find("guns").Find("sniper").GetChild(0).GetChild(0).GetComponent<ParticleSystem>().Play();
                        spend = free? 0: 30;

                        Instantiate(spawnParticles, transform);
                    }
                    break;

                case "teleport":
                    if (teleport || points < 50)
                    {
                        spend = 0;
                    }
                    else
                    {
                        teleport = true;
                        upgradeMenu.transform.Find("abilities").Find("teleport").GetChild(0).GetComponent<Image>().color = new Color32(170, 170, 170, 255);
                        Debug.Log(upgradeMenu.transform.Find("abilities").Find("teleport").GetChild(0).GetChild(0).name);
                        upgradeMenu.transform.Find("abilities").Find("teleport").GetChild(0).GetChild(0).GetComponent<ParticleSystem>().Play();
                        spend = free? 0: 50;

                        if (android)
                            androidTeleportButton.gameObject.SetActive(true);
                    }
                    break;

                case "build":
                    if (build || points < 30)
                    {
                        spend = 0;
                    }
                    else
                    {
                        build = true;
                        upgradeMenu.transform.Find("abilities").Find("build").GetChild(0).GetComponent<Image>().color = new Color32(170, 170, 170, 255);
                        upgradeMenu.transform.Find("abilities").Find("build").GetChild(0).GetChild(0).GetComponent<ParticleSystem>().Play();
                        spend = free? 0: 30;

                        if (android)
                            androidBuildButton.gameObject.SetActive(true);
                    }
                    break;

                case "behindGun":
                    if (behindGun || points < 20)
                    {
                        spend = 0;
                    }
                    else
                    {
                        ammoConsumption++;
                        behindGun = true;
                        upgradeMenu.transform.Find("abilities").Find("behindGun").GetChild(0).GetComponent<Image>().color = new Color32(170, 170, 170, 255);
                        upgradeMenu.transform.Find("abilities").Find("behindGun").GetChild(0).GetChild(0).GetComponent<ParticleSystem>().Play();
                        photonView.RPC("enableBehindGun", PhotonTargets.AllBuffered);
                        spend = free? 0: 20;
                    }
                    break;

                case "invisible":
                    if (invisibleEnabled || points < 50)
                    {
                        spend = 0;
                    }
                    else
                    {
                        invisibleEnabled = true;
                        upgradeMenu.transform.Find("abilities").Find("invisible").GetChild(0).GetComponent<Image>().color = new Color32(170, 170, 170, 255);
                        upgradeMenu.transform.Find("abilities").Find("invisible").GetChild(0).GetChild(0).GetComponent<ParticleSystem>().Play();
                        spend = free? 0: 50;

                        if (android)
                            androidInvisibleButton.gameObject.SetActive(true);
                    }
                    break;
            }
            if (spend != 0)
            {
                audioSource.clip = buySound;
                audioSource.Play();
            }
            points -= spend;
            spentPoints += spend;
            setMenuText();
        }

        //disable free upgrade after use
        if (free)
            free = false;
    }

    [PunRPC]
    private void SetNewScale()
    {
        body.transform.GetChild(0).localScale = new Vector3((float)(maxHealth / 100), (float)(maxHealth / 100), 1);
        hitboxCollider.radius = 0.265f * (float)(maxHealth / 100);
    }

    [PunRPC]
    private void enableBehindGun()
    {
        body.transform.Find("behindGun").gameObject.SetActive(true);
    }

    [PunRPC]
    private void changeGunSize(string vector, float newSize)
    {
        if (vector.Equals("y")) //change gun length
        {
            for (int i = 1; i < body.transform.childCount; i++)
            {
                if (body.transform.GetChild(i).tag.Equals("Gun"))
                {
                    body.transform.GetChild(i).localScale = new Vector3(body.transform.GetChild(i).localScale.x, newSize, 1);
                }
                else if (body.transform.GetChild(i).name.Equals("rocketLauncher"))
                {
                    body.transform.GetChild(i).GetChild(0).localScale = new Vector3(body.transform.GetChild(i).GetChild(0).localScale.x, newSize, 1);
                    body.transform.GetChild(i).GetChild(1).localScale = new Vector3(body.transform.GetChild(i).GetChild(1).localScale.x, newSize * 0.6f, 1);
                }
                else if (body.transform.GetChild(i).name.Equals("shotgun"))
                {
                    body.transform.GetChild(i).localScale = new Vector3(body.transform.GetChild(i).localScale.x, newSize * 0.6f, 1);
                }
                else if (body.transform.GetChild(i).name.Equals("machineGun"))
                {
                    body.transform.GetChild(i).localScale = new Vector3(body.transform.GetChild(i).localScale.x, newSize, 1);
                    body.transform.GetChild(i).GetChild(0).localScale = new Vector3(body.transform.GetChild(i).GetChild(0).localScale.x, newSize * 0.8f, 1);
                }
                else if (body.transform.GetChild(i).name.Equals("sniper"))
                {
                    body.transform.GetChild(i).GetChild(0).localScale = new Vector3(body.transform.GetChild(i).GetChild(0).localScale.x, newSize, 1);
                    body.transform.GetChild(i).GetChild(1).localScale = new Vector3(body.transform.GetChild(i).GetChild(1).localScale.x, newSize * 0.6f, 1);
                }
                else
                {
                    for (int n = 0; n < body.transform.GetChild(i).childCount; n++)
                    {
                        body.transform.GetChild(i).GetChild(n).localScale = new Vector3(body.transform.GetChild(i).GetChild(n).localScale.x, newSize, 1);
                    }
                }
            }
        }
        if (vector.Equals("x")) //change gun width
        {
            for (int i = 1; i < body.transform.childCount; i++)
            {
                if (body.transform.GetChild(i).name.Equals("shotgun"))
                {
                    body.transform.GetChild(i).localScale = new Vector3(newSize * 1.6f + 0.5f, body.transform.GetChild(i).localScale.y, 1);
                }
                else if (body.transform.GetChild(i).name.Equals("machineGun"))
                {
                    body.transform.GetChild(i).localScale = new Vector3(newSize + 0.5f, body.transform.GetChild(i).localScale.y, 1);
                    body.transform.GetChild(i).GetChild(0).localScale = new Vector3(0.8f, body.transform.GetChild(i).GetChild(0).localScale.y, 1);
                }
                else
                {
                    body.transform.GetChild(i).localScale = new Vector3(newSize, body.transform.GetChild(i).localScale.y, 1);
                }
            }
        }

        //change gun shadow size according to gun size
        Transform newGun = body.transform.Find(gunType);
        if (gunType.Equals("gun") || gunType.Equals("shotgun") || gunType.Equals("machineGun"))
        {
            gunShadow.transform.localScale = newGun.localScale;
        }
        else if (gunType.Equals("doubleShot"))
        {
            gunShadow.transform.localScale = new Vector2(newGun.localScale.x, newGun.GetChild(0).localScale.y);
        }
        else if (gunType.Equals("rocketLauncher") || gunType.Equals("sniper"))
        {
            gunShadow.transform.localScale = new Vector2(newGun.GetChild(1).localScale.x * newGun.localScale.x, newGun.GetChild(1).localScale.y);
            gunShadow.transform.GetChild(0).localScale = new Vector2(newGun.localScale.x / (newGun.GetChild(1).localScale.x * newGun.localScale.x), 
                newGun.GetChild(0).localScale.y / newGun.GetChild(1).localScale.y);
        }
    }

    //enable a delay between dying and being sent to the menu to see cause of death
    private IEnumerator initiateDeath()
    {
        //disable all player's active components besides camera
        for (int i = 1; i < transform.childCount; i++)
            transform.GetChild(i).gameObject.SetActive(false);

        velocityFactor = 0;

        GameObject deathParticles = Instantiate(spawnParticles, transform);
        deathParticles.transform.localPosition = body.transform.localPosition;

        yield return new WaitForSeconds(1f);

        //destroy player
        if (photonView.isMine)
            die(spentPoints / 5);
            //photonView.RPC("die", PhotonTargets.All, spentPoints / 5);
    }

    //[PunRPC]
    private void die(int dropAmount)
    {
        mapCam.SetActive(true); //reset camera for next play

        //drop points on death
        try {
            networkScripts.GetComponent<spawnScript>().spawnObj("pointDrop", transform.position, dropAmount);
        }
        catch (System.Exception ex)
        {
            Debug.Log("failed dropping points : " + ex.ToString());
        }

        //add score to leaderboard
        networkScripts.GetComponent<Leaderboard>().UploadEntry(nameTag.transform.Find("nameTag").GetComponent<nameTag>().newName, spentPoints + points);

        //disconnect and destroy player
        if (photonView.isMine)
        {
            if (!exit)
            {
                networkScripts.GetComponent<roomMan>().StartCoroutine(networkScripts.GetComponent<roomMan>().activeMenu(screen));
            }
            PhotonNetwork.Destroy(this.gameObject);
        }
    }

    public void ToggleMap()
    {
        Debug.Log("ToggleMap");

        ToggleMenu(!mapObject.activeSelf);

        mapCam.gameObject.SetActive(!mapObject.activeSelf);
        mapObject.gameObject.SetActive(!mapObject.activeSelf);
    }

    //toggle open menu on or off
    private void ToggleMenu(bool on)
    {
        invisible = on;
        velocityFactor = on ? 0f : 1f;

        moveJoystick.gameObject.SetActive(!on);
        shootJoystick.gameObject.SetActive(!on);
    }

    private IEnumerator SniperBoltActionSound()
    {
        while (audioSource.isPlaying)
            yield return null;

        audioSource.clip = sniperBoltActionSound;
        audioSource.pitch = 1f;
        audioSource.Play();
    }

    private void shoot()
    {
        shootTime = Time.time;
        ammo -= ammoConsumption;
        
        audioSource.clip = shootSound;
        if (fireRate > 0)
            audioSource.pitch = shootPitch - (bulletSize / 10f);
        else
            audioSource.pitch = shootPitch - (bulletSize / 10f) - (fireRate * 5f);
        audioSource.Play();

        if (gunType.Equals("sniper"))
            StartCoroutine(SniperBoltActionSound());

        recoil = true;
        if (recoilTime > 0)
            recoilTime = 0.001f;

        knockback = true;
        knockbackTime = 0;

        cameraShake.shakeDuration = 0.03f;

        photonView.RPC("MuzzleFlash", PhotonTargets.All);

        GameObject bulletCasing = bulletCasingPrefab;

        if (gunType.Equals("gun") || gunType.Equals("machineGun") || gunType.Equals("sniper"))
        {
            createBullet("bullet", body.transform.GetChild(0).position + body.transform.GetChild(0).up / 2f, body.transform.rotation);

            //spawn bullet casing
            bulletCasing = Instantiate(bulletCasingPrefab);
        }
        else if (gunType.Equals("doubleShot"))
        {
            createBullet("bullet", body.transform.GetChild(0).position + body.transform.GetChild(0).up / 1.5f - body.transform.GetChild(0).right / 10f, body.transform.rotation);
            createBullet("bullet", body.transform.GetChild(0).position + body.transform.GetChild(0).up / 1.5f + body.transform.GetChild(0).right / 10f, body.transform.rotation);

            //spawn bullet casing
            bulletCasing = Instantiate(bulletCasingPrefab);
        }
        else if (gunType.Equals("shotgun"))
        {
            Vector3 rot = body.transform.rotation.eulerAngles;
            createBullet("bullet", body.transform.GetChild(0).position + body.transform.GetChild(0).up / 2f - body.transform.GetChild(0).right / 10f, Quaternion.Euler(new Vector3(rot.x, rot.y, rot.z + 30)));
            createBullet("bullet", body.transform.GetChild(0).position + body.transform.GetChild(0).up / 2f - body.transform.GetChild(0).right / 20f, Quaternion.Euler(new Vector3(rot.x, rot.y, rot.z + 15)));
            createBullet("bullet", body.transform.GetChild(0).position + body.transform.GetChild(0).up / 2f, body.transform.rotation);
            createBullet("bullet", body.transform.GetChild(0).position + body.transform.GetChild(0).up / 2f + body.transform.GetChild(0).right / 20f, Quaternion.Euler(new Vector3(rot.x, rot.y, rot.z - 15)));
            createBullet("bullet", body.transform.GetChild(0).position + body.transform.GetChild(0).up / 2f + body.transform.GetChild(0).right / 10f, Quaternion.Euler(new Vector3(rot.x, rot.y, rot.z - 30)));

            //spawn bullet casing
            bulletCasing = Instantiate(shotgunCasingPrefab);
        }
        else if (gunType.Equals("rocketLauncher"))
        {
            createBullet("rocket", body.transform.GetChild(0).position + body.transform.GetChild(0).up / 2f, body.transform.rotation);

            //spawn bullet casing
            bulletCasing = Instantiate(rocketCasingPrefab);
        }

        //set bullet casing rotation and position
        bulletCasing.transform.Rotate(new Vector3(0, 0, Random.Range(0, 360))); 
        bulletCasing.transform.position = body.transform.position;
        //set bullet casing scale
        if (gunType.Equals("sniper"))
            bulletCasing.transform.localScale = new Vector3(bulletCasing.transform.localScale.x, bulletCasing.transform.localScale.y * 1.6f, 1f);

        if (behindGun)
        {
            Vector3 rot = body.transform.rotation.eulerAngles;
            rot = new Vector3(rot.x, rot.y, rot.z + 180);
            createBullet("bullet", body.transform.GetChild(0).position - body.transform.GetChild(0).up / 2f, Quaternion.Euler(rot));
        }
    }

    [PunRPC]
    private void MuzzleFlash()
    {
        GameObject newMuzzleFlash = Instantiate(muzzleFlash, body.transform.GetChild(0).position + body.transform.GetChild(0).up / 3f * (float)(maxHealth / 100),
            Quaternion.Euler(new Vector3(body.transform.rotation.x, body.transform.rotation.y, body.transform.localEulerAngles.z + 90)));
        newMuzzleFlash.transform.parent = body.transform.GetChild(0);
        newMuzzleFlash.transform.localScale = new Vector2(Random.Range(0.3f, 0.5f) / (float)(maxHealth / 100), Random.Range(0.4f, 0.6f) / (float)(maxHealth / 100));
        StartCoroutine(fadeMuzzleFlash(newMuzzleFlash.GetComponent<SpriteRenderer>()));
    }

    IEnumerator fadeMuzzleFlash(SpriteRenderer newMuzzleFlash)
    {
        yield return null;

        newMuzzleFlash.color -= new Color32(0, 0, 0, 5);

        if (newMuzzleFlash.color.a <= 0)
        {
            Destroy(newMuzzleFlash.gameObject);
        }
        else
        {
            StartCoroutine(fadeMuzzleFlash(newMuzzleFlash));
        }
    }

    private void createBullet(string obj, Vector3 pos, Quaternion rot)
    {
        //spawn bullet
        GameObject bullet = PhotonNetwork.Instantiate(obj, pos, rot, 0);
        bulletScript bulletSc = bullet.GetComponent<bulletScript>();
        bulletSc.Owner = this.gameObject;

        //set sniper bullet
        if (gunType.Equals("sniper"))
        {
            bullet.transform.localScale = new Vector3(1f, 2f, 1f);
            bulletSc.Type = "sniper";
        }
        else if (gunType.Equals("rocketLauncher"))
            bulletSc.Type = "rocket";

        //spawn bullet particles
        GameObject bulletParticles = Instantiate(fireParticles);
        bulletParticles.transform.position = bullet.transform.position;

        if (Random.Range(0f, 100f) <= critChance) //crit
            bulletSc.damage = damage + Random.Range(damage / 2f, damage);
        else
            bulletSc.damage = damage + Random.Range(-2, 3);

        bulletSc.speed = bulletSpeed;
        bulletSc.insideColor = insideColor;
        bulletSc.outlineColor = outlineColor;
    }

    private void reload()
    {
        reloading = true;
        shootTime = Time.time;
        reloadTime = (reloadSound.length / reloadSpeed) + (ammo / 50f); //scale reload time with ammo

        //disable gun
        body.transform.Find(gunType).gameObject.SetActive(false);
        gunShadow.SetActive(false);

        audioSource.clip = reloadSound;
        audioSource.pitch = reloadSpeed;
        audioSource.Play();
    }

    private void rotation()
    {
        Vector2 direction;
        if (android)
        {
            mousePosition = new Vector2((shootJoystick.Horizontal * (screenWidth / 2)) + (screenWidth / 2), (shootJoystick.Vertical * (screenHeight / 2)) + (screenHeight / 2));
        }
        else if (coop)
        {
            if (Input.GetKey(aimRight))
            {
                if (screen == 1)
                {
                    mousePosition = new Vector2(screenWidth, 3 * (screenHeight / 4));
                }
                else
                {
                    mousePosition = new Vector2(screenWidth, screenHeight / 4);
                }
            }
            if (Input.GetKey(aimLeft))
            {
                if (screen == 1)
                {
                    mousePosition = new Vector2(0, 3 * (screenHeight / 4));
                }
                else
                {
                    mousePosition = new Vector2(0, screenHeight / 4);
                }
            }
            if (Input.GetKey(aimUp))
            {
                if (screen == 1)
                {
                    if (Input.GetKey(aimRight)) {
                        mousePosition = new Vector2(3 * (screenWidth / 4), screenHeight);
                    }
                    else if (Input.GetKey(aimLeft))
                    {
                        mousePosition = new Vector2(screenWidth / 4, screenHeight);
                    }
                    else
                    {
                        mousePosition = new Vector2(screenWidth / 2, screenHeight);
                    }
                }
                else
                {
                    if (Input.GetKey(aimRight))
                    {
                        mousePosition = new Vector2(3 * (screenWidth / 4), screenHeight / 2);
                    }
                    else if (Input.GetKey(aimLeft))
                    {
                        mousePosition = new Vector2(screenWidth / 4, screenHeight / 2);
                    }
                    else
                    {
                        mousePosition = new Vector2(screenWidth / 2, screenHeight / 2);
                    }
                }
            }
            else if (Input.GetKey(aimDown))
            {
                if (screen == 1)
                {
                    if (Input.GetKey(aimRight))
                    {
                        mousePosition = new Vector2(3 * (screenWidth / 4), screenHeight / 2);
                    }
                    else if (Input.GetKey(aimLeft))
                    {
                        mousePosition = new Vector2(screenWidth / 4, screenHeight / 2);
                    }
                    else
                    {
                        mousePosition = new Vector2(screenWidth / 2, screenHeight / 2);
                    }
                }
                else
                {
                    if (Input.GetKey(aimRight))
                    {
                        mousePosition = new Vector2(3 * (screenWidth / 4), 0);
                    }
                    else if (Input.GetKey(aimLeft))
                    {
                        mousePosition = new Vector2(screenWidth / 4, 0);
                    }
                    else
                    {
                        mousePosition = new Vector2(screenWidth / 2, 0);
                    }
                }
            }
        }
        else
        {
            mousePosition = Input.mousePosition;
        }

        Vector2 newPosition = mainCamera.ScreenToWorldPoint(mousePosition);
        direction = new Vector2(newPosition.x - body.transform.position.x, newPosition.y - body.transform.position.y);
        body.transform.up = Vector2.Lerp(body.transform.up, direction, 0.1f);
    }

    [PunRPC]
    public void takeDamage(string objTag, double damage)
    {
        if (Time.time >= (damageTime + 0.1f)) //prevent taking double damage
        {
            StartCoroutine(BlinkSprite());

            if (photonView.isMine)
            {
                //multiply damage taken based on the amount of points gained
                float damageMultiplier = (Mathf.Pow(points + spentPoints, 1.5f) / 10000) + 1;
                Debug.Log("damage taken: " + (damage * damageFactor * damageMultiplier).ToString() + " by: " + objTag);
                health -= damage * damageFactor * damageMultiplier;

                damageShowTime = 2.2f * (float)(damage / 100);
                if (damageShowTime < 0.1f)
                    damageShowTime = 0.1f;
                damageTime = Time.time;
                cameraShake.shakeDuration = 3.5f * (float)(damage / 100);

                FlashStatColor(Color.red, hpText);

                hpBarView.RPC("setScale", PhotonTargets.All);
            }
            else if (objTag.Equals("Player")) //player was hurt by other player
            {
                //spawn damage popup text
                GameObject popupText = damagePopupText;
                popupText.GetComponent<TextMeshPro>().text = damage.ToString("0");
                popupText.GetComponent<TextMeshPro>().fontSize = (float)(damage / 5f);
                Instantiate(popupText, transform.position, Quaternion.Euler(0, 0, Random.Range(-15, 15)));
            }
        }
    }

    public void FlashStatColor(Color32 newColor, TextMeshProUGUI statText)
    {
        statText.faceColor = newColor;
        StartCoroutine(ResetStatColor(statText));
    }

    //return stats text color back to white
    private IEnumerator ResetStatColor(TextMeshProUGUI statText)
    {
        int sumColor = statText.faceColor.r + statText.faceColor.g + statText.faceColor.b;
        if (sumColor < 700) //if each color channel on average is less than 245
        {
            //interpolate to white color
            Color lerpedColor = Color.Lerp(statText.faceColor, Color.white, 0.05f);
            statText.faceColor = lerpedColor;

            yield return new WaitForEndOfFrame();

            StartCoroutine(ResetStatColor(statText));
        }
        else //if color is close enough to white
            statText.faceColor = Color.white;
    }

    private IEnumerator BlinkSprite()
    {
        hitSprite.SetActive(true);

        yield return new WaitForSeconds(0.5f);
        
        hitSprite.SetActive(false);
    }

    public void playSound(AudioClip clip, float pitch)
    {
        audioSource.clip = clip;
        audioSource.pitch = pitch;
        audioSource.Play();
    }

    [PunRPC]
    private void addPoints(int add, string shooter)
    {
        if (nameTag.transform.Find("nameTag").GetComponent<nameTag>().newName.Equals(shooter))
        {
            GameObject.Find(shooter).GetComponent<playerScript>().points += add;
        }
    }

    private void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        if (stream.isWriting)
        {
            stream.SendNext(health);
            stream.SendNext(maxHealth);
            stream.SendNext(invisible);
        }
        else
        {
            health = (double)stream.ReceiveNext();
            maxHealth = (double)stream.ReceiveNext();
            invisible = (bool)stream.ReceiveNext();

            //update HP bar
            hpBarView.RPC("setScale", PhotonTargets.All);
        }
    }

    IEnumerator onGuiData()
    {
        players = GameObject.FindGameObjectsWithTag("Player");

        yield return new WaitForSeconds(1f);
        StartCoroutine(onGuiData());
    }

    private void OnGUI()
    {
        if (photonView.isMine)
        {
            if (!coop)
            {
                //set stats text
                hpText.text = health.ToString("0.#") + "/" + maxHealth;
                ammoText.text = ammo + "/" + magazine;
                pointsText.text = points.ToString();

                //draw minimap coordinates
                GUI.Label(new Rect(screenWidth / 1.136f, screenHeight / 24f, screenWidth / 9.6f, screenHeight / 54f), "(" + transform.position.x.ToString("0.#") + "," + transform.position.y.ToString("0.#") + ")", textStyle2);


                if (showDamage)
                {
                    GUI.DrawTexture(new Rect(0, 0, screenWidth, screenHeight), damageTex);
                }
            }
            else
            {
                if (screen == 1)
                {
                    GUI.Label(new Rect(screenWidth / 192f, screenHeight / 30f, screenWidth / 9.6f, screenHeight / 54f), "HP | " + health.ToString("0.##") + "/" + maxHealth, textStyle);
                    GUI.Label(new Rect(screenWidth / 7.3f, screenHeight / 30f, screenWidth / 9.6f, screenHeight / 54f), "AMMO | " + ammo + "/" + magazine, textStyle);
                    GUI.Label(new Rect(screenWidth / 3.75f, screenHeight / 30f, screenWidth / 9.6f, screenHeight / 54f), "POINTS | " + points, textStyle);

                    GUI.Label(new Rect(screenWidth / 1.136f, screenHeight / 24f, screenWidth / 9.6f, screenHeight / 54f), "(" + transform.position.x.ToString("0.#") + "," + transform.position.y.ToString("0.#") + ")", textStyle2);

                    if (showDamage)
                    {
                        GUI.DrawTexture(new Rect(0, 0, screenWidth, screenHeight / 2), damageTex);
                    }
                }
                else
                {
                    GUI.Label(new Rect(screenWidth / 192f, screenHeight / 2 + screenHeight / 30f, screenWidth / 9.6f, screenHeight / 54f), "HP | " + health.ToString("0.##") + "/" + maxHealth, textStyle);
                    GUI.Label(new Rect(screenWidth / 7.3f, screenHeight / 2 + screenHeight / 30f, screenWidth / 9.6f, screenHeight / 54f), "AMMO | " + ammo + "/" + magazine, textStyle);
                    GUI.Label(new Rect(screenWidth / 3.75f, screenHeight / 2 + screenHeight / 30f, screenWidth / 9.6f, screenHeight / 54f), "POINTS | " + points, textStyle);

                    GUI.Label(new Rect(screenWidth / 1.136f, screenHeight / 2 + screenHeight / 24f, screenWidth / 9.6f, screenHeight / 54f), "(" + transform.position.x.ToString("0.#") + "," + transform.position.y.ToString("0.#") + ")", textStyle2);

                    if (showDamage)
                    {
                        GUI.DrawTexture(new Rect(0, screenHeight / 2, screenWidth, screenHeight / 2), damageTex);
                    }
                }
            }
            //draw players coordinates
            int i = 0;
            foreach (GameObject player in players)
            {
                if (player != null && player != this.gameObject)
                {
                    i++;
                    GUI.Label(new Rect(screenWidth - (screenWidth / 4f), 10 + (35 * i), 200, 20),
                                "(" + player.transform.position.x.ToString("0") + "," + player.transform.position.y.ToString("0") + ") - " + player.transform.Find("gameCanvas").GetChild(0).GetComponent<Text>().text, textStyle3);
                    //GUI.Label(new Rect(screenWidth - 250, screenHeight - 40 - (35 * i), 200, 20),
                    //"(" + player.transform.position.x.ToString("0") + "," + player.transform.position.y.ToString("0") + ") - " + player.transform.GetChild(2).GetChild(0).GetComponent<Text>().text, textStyle3);
                }
            }
        }
    }
}