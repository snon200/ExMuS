using System;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.Audio;

public class Menu : MonoBehaviour
{
    public Text loadingText;
    public Text leaderboardText;
    public Button connectButton;
    public Button musicButton;
    public Button sfxButton;
    public Sprite soundOn;
    public Sprite soundOff;
    public Slider musicSlider;
    public Slider sfxSlider;
    public Image[] character;
    public Image face;
    public Sprite[] faces;
    [HideInInspector] public int currFace = 0;
    public Button insideButton;
    public Button outlineButton;

    public Slider hueSlider;
    public Slider saturationSlider;
    public Slider brightnessSlider;
    public Image saturationSliderBackground;
    public Color32 insideColor;
    public Color32 outlineColor;
    public Sprite buttonPressed;
    public Sprite buttonUnpressed;
    public bool loading
    {
        set
        {
            loadingText.gameObject.SetActive(value);
            connectButton.gameObject.SetActive(!value);
        }
        get
        {
            return loadingText.gameObject.activeSelf;
        }
    }

    public GameObject coopObj;
    public Button coopButton;
    public GameObject mainCam;
    public GameObject menuCanvas;
    public GameObject middleLine;
    public GameObject cam1;
    public GameObject cam2;
    public bool coop
    {
        set
        {
            roomMan.coop = value;
            middleLine.SetActive(value);
            coopObj.SetActive(value);
            menuCanvas.SetActive(!value);
            mainCam.SetActive(!value);

            if (value)
            {
                roomMan.updateDeathScreen(1, roomMan.menu1.GetComponent<Menu>().deathScreen);
                roomMan.updateDeathScreen(2, roomMan.menu2.GetComponent<Menu>().deathScreen);
            }
            else
            {
                roomMan.updateDeathScreen(1, roomMan.Menu.GetComponent<Menu>().deathScreen);
            }
        }
        get
        {
            return roomMan.coop;
        }
    }
    private roomMan roomMan;

    public AudioClip staticSound;

    public Image title;
    public Sprite[] titleTextures;
    private int currentTexture = 0;

    public Image background;
    public Sprite[] backgroundTextures;
    private int currentTexture2 = 0;
    
    private bool inside = true;
    private bool ignoreSliderChange = false;
    private RGB saturationBarRGB;

    public GameObject deathScreen;
    public GameObject NETWORK_SCRIPTS;
    public AudioMixer audioMixer;

    void Start()
    {
        if (musicSlider != null)
            musicSlider.GetComponent<Slider>().value = NETWORK_SCRIPTS.GetComponent<AudioSource>().volume;
        if (sfxSlider != null)
            sfxSlider.GetComponent<Slider>().value = NETWORK_SCRIPTS.GetComponent<roomMan>().sfxVolume / 2f;
        if (GetComponent<AudioSource>() != null)
            GetComponent<AudioSource>().clip = staticSound;

        if (saturationSlider != null)
            saturationSliderBackground = saturationSlider.transform.Find("Background").GetComponent<Image>();

        roomMan = NETWORK_SCRIPTS.GetComponent<roomMan>();
        if(gameObject != menuCanvas.gameObject)
            InvokeRepeating("checkCoopStarted", 0, 0.1f);

        setCharacterColor();

        UpdateLeaderboard();
    }

    private void OnEnable()
    {
        StartCoroutine(animateLoading());
        if (title != null)
        {
            StartCoroutine(animateTitle());
            StartCoroutine(rotateTitle());
        }
        StartCoroutine(animateBackground());
    }

    private void UpdateLeaderboard()
    {
        NETWORK_SCRIPTS.GetComponent<Leaderboard>().LoadEntries(leaderboardText);
    }

    private void checkCoopStarted()
    {
        if (coop)
        {
            if (!cam1.activeSelf || !cam2.activeSelf)
            {
                coopButton.enabled = false;
            }
            else
            {
                coopButton.enabled = true;
            }
        }
    }

    public void hueSliderChange()
    {
        try
        {
            saturationBarRGB = HSVtoRGB(new HSV(hueSlider.value * 360, 1, 1));
            saturationSliderBackground.color = new Color32(saturationBarRGB.R, saturationBarRGB.G, saturationBarRGB.B, 255);
        }
        catch (Exception ex)
        {
            Debug.Log(ex.ToString());
        }
    }

    public void setCharacterColor()
    {
        if (!ignoreSliderChange)
        {
            RGB newRGB = HSVtoRGB(new HSV(hueSlider.value * 360, saturationSlider.value, brightnessSlider.value));
            int i;
            if (inside)
                i = 2;
            else
                i = 0;

            for (int n = i; n <= (i + 1); n++)
            {
                character[n].GetComponent<Image>().color = new Color32(newRGB.R, newRGB.G, newRGB.B, 255);
            }

            insideColor = new Color32((byte)(character[2].GetComponent<Image>().color.r * 255), (byte)(character[2].GetComponent<Image>().color.g * 255), (byte)(character[2].GetComponent<Image>().color.b * 255), 255);
            outlineColor = new Color32((byte)(character[0].GetComponent<Image>().color.r * 255), (byte)(character[0].GetComponent<Image>().color.g * 255), (byte)(character[0].GetComponent<Image>().color.b * 255), 255);
        }
    }

    public void ChangeCharacterFace(bool right)
    {
        if (right) {
            if ((currFace + 1) < faces.Length)
                currFace++;
            else
                currFace = 0;
        }
        else {
            if ((currFace - 1) >= 0)
                currFace--;
            else
                currFace = faces.Length - 1;
        }

        face.sprite = faces[currFace];
    }

    IEnumerator animateLoading()
    {
        if (loading)
        {
            if (!loadingText.text.Substring(loadingText.text.Length - 3, 3).Equals("..."))
            {
                loadingText.text += ".";
            }
            else
            {
                loadingText.text = "Loading";
            }

            yield return new WaitForSeconds(0.2f);
            StartCoroutine(animateLoading());
        }
        else
        {
            yield return null;
            StartCoroutine(animateLoading());
        }
    }

    IEnumerator animateBackground()
    {
        currentTexture2++;
        if (currentTexture2 == backgroundTextures.Length)
            currentTexture2 = 0;
        background.GetComponent<Image>().sprite = backgroundTextures[currentTexture2];

        yield return new WaitForSeconds(UnityEngine.Random.Range(0.26f, 0.33f));
        StartCoroutine(animateBackground());
    }

    private Vector3 targetRotation = new Vector3(0, 0, 0);
    private IEnumerator rotateTitle()
    {
        Vector3 currRotation = title.transform.localRotation.eulerAngles;

        if (Vector3.Distance(currRotation, targetRotation) < 1f) //rotation is close enough to target rotation
        {
            //choose new rotation
            targetRotation = new Vector3(UnityEngine.Random.Range(-25, 25), UnityEngine.Random.Range(-25, 25), UnityEngine.Random.Range(-10, 10));
            Debug.Log($"new target rotation: {targetRotation.x}, {targetRotation.y}, {targetRotation.z}");
        }

        //handle going over 360 degrees when rotating
        if (targetRotation.x < 300 && currRotation.x > 300)
            targetRotation.x = 360 + targetRotation.x;
        if (targetRotation.y < 300 && currRotation.y > 300)
            targetRotation.y = 360 + targetRotation.y;
        if (targetRotation.z < 300 && currRotation.z > 300)
            targetRotation.z = 360 + targetRotation.z;

        if (targetRotation.x > 300 && currRotation.x < 300)
            targetRotation.x = targetRotation.x - 360;
        if (targetRotation.y > 300 && currRotation.y < 300)
            targetRotation.y = targetRotation.y - 360;
        if (targetRotation.z > 300 && currRotation.z < 300)
            targetRotation.z = targetRotation.z - 360;

        //rotate to target
        title.transform.localRotation = Quaternion.Euler(Vector3.Lerp(currRotation, targetRotation, 0.3f * Time.deltaTime));
                
        yield return new WaitForEndOfFrame();
        StartCoroutine(rotateTitle());
    }

    IEnumerator animateTitle()
    {
        currentTexture++;
        if (currentTexture == titleTextures.Length)
            currentTexture = 0;
        title.GetComponent<Image>().sprite = titleTextures[currentTexture];
        if (currentTexture == titleTextures.Length - 1 && musicButton.GetComponent<Image>().sprite == soundOn)
        {
            GetComponent<AudioSource>().pitch = UnityEngine.Random.Range(0.8f, 1.5f);
            GetComponent<AudioSource>().Play();
        }
        else
        {
            GetComponent<AudioSource>().Stop();
        }

        yield return new WaitForSeconds(UnityEngine.Random.Range(0.4f, 0.6f));
        StartCoroutine(animateTitle());
    }

    public void musicVolume()
    {
        NETWORK_SCRIPTS.GetComponent<AudioSource>().volume = musicSlider.GetComponent<Slider>().value;
        if (GetComponent<AudioSource>() != null)
        {
            if (musicSlider.GetComponent<Slider>().value == 0)
            {
                GetComponent<AudioSource>().volume = 0;
            }
            else
            {
                GetComponent<AudioSource>().volume = 0.03f;
            }
        }
    }

    public void sfxVolume()
    {
        NETWORK_SCRIPTS.GetComponent<roomMan>().sfxVolume = sfxSlider.GetComponent<Slider>().value * 2f;

        //get VolumeMixer volume
        audioMixer.GetFloat("MasterVolume", out float masterValue);

        //if sfx volume greater than 1
        if ((sfxSlider.GetComponent<Slider>().value * 2f) > 1f)
            audioMixer.SetFloat("MasterVolume", (sfxSlider.GetComponent<Slider>().value * 20f) - 10f); //increase VolumeMixer volume
        else if (masterValue > 0f) //if sfx volume smaller than 1
            audioMixer.SetFloat("MasterVolume", 0f); //reset VolumeMixer volume

    }

    public void sfx()
    {
        if (sfxButton.GetComponent<Image>().sprite == soundOn)
        {
            NETWORK_SCRIPTS.GetComponent<roomMan>().sfx = false;
            sfxButton.GetComponent<Image>().sprite = soundOff;
        }
        else
        {
            NETWORK_SCRIPTS.GetComponent<roomMan>().sfx = true;
            sfxButton.GetComponent<Image>().sprite = soundOn;
        }
    }

    public void music()
    {
        if (musicButton.GetComponent<Image>().sprite == soundOn)
        {
            NETWORK_SCRIPTS.GetComponent<AudioSource>().Pause();
            musicButton.GetComponent<Image>().sprite = soundOff;
        }
        else
        {
            NETWORK_SCRIPTS.GetComponent<AudioSource>().Play();
            musicButton.GetComponent<Image>().sprite = soundOn;
        }
    }

    public void characterArea(bool inside)
    {
        ignoreSliderChange = true;
        if (!inside)
        {
            insideButton.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
            insideButton.GetComponent<Image>().sprite = buttonUnpressed;
            outlineButton.GetComponent<Image>().color = new Color32(220, 220, 220, 255);
            outlineButton.GetComponent<Image>().sprite = buttonPressed;
            if (this.inside)
            {
                RGB newRGB = new RGB((byte)(character[0].GetComponent<Image>().color.r * 255), (byte)(character[0].GetComponent<Image>().color.g * 255), (byte)(character[0].GetComponent<Image>().color.b * 255));
                HSV newHSV = RGBToHSV(newRGB);
                hueSlider.GetComponent<Slider>().value = (float)newHSV.H / 360;
                saturationSlider.GetComponent<Slider>().value = (float)newHSV.S;
                brightnessSlider.GetComponent<Slider>().value = (float)newHSV.V;
                this.inside = false;
            }
        }
        else
        {
            insideButton.GetComponent<Image>().color = new Color32(220, 220, 220, 255);
            insideButton.GetComponent<Image>().sprite = buttonPressed;
            outlineButton.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
            outlineButton.GetComponent<Image>().sprite = buttonUnpressed;
            if (!this.inside)
            {
                RGB newRGB = new RGB((byte)(character[2].GetComponent<Image>().color.r * 255), (byte)(character[2].GetComponent<Image>().color.g * 255), (byte)(character[2].GetComponent<Image>().color.b * 255));
                HSV newHSV = RGBToHSV(newRGB);
                hueSlider.GetComponent<Slider>().value = (float)newHSV.H / 360;
                saturationSlider.GetComponent<Slider>().value = (float)newHSV.S;
                brightnessSlider.GetComponent<Slider>().value = (float)newHSV.V;
                this.inside = true;
            }
        }
        ignoreSliderChange = false;
    }

    public static RGB HSVtoRGB(HSV hsv)
    {
        double h = hsv.H;
        double S = hsv.S;
        double V = hsv.V;

        double H = h;
        while (H < 0) { H += 360; };
        while (H >= 360) { H -= 360; };
        double R, G, B;
        if (V <= 0)
        { R = G = B = 0; }
        else if (S <= 0)
        {
            R = G = B = V;
        }
        else
        {
            double hf = H / 60.0;
            int i = (int)Math.Floor(hf);
            double f = hf - i;
            double pv = V * (1 - S);
            double qv = V * (1 - S * f);
            double tv = V * (1 - S * (1 - f));
            switch (i)
            {
                // Red is the dominant color

                case 0:
                    R = V;
                    G = tv;
                    B = pv;
                    break;

                // Green is the dominant color

                case 1:
                    R = qv;
                    G = V;
                    B = pv;
                    break;

                case 2:
                    R = pv;
                    G = V;
                    B = tv;
                    break;

                // Blue is the dominant color

                case 3:
                    R = pv;
                    G = qv;
                    B = V;
                    break;

                case 4:
                    R = tv;
                    G = pv;
                    B = V;
                    break;

                // Red is the dominant color

                case 5:
                    R = V;
                    G = pv;
                    B = qv;
                    break;

                // Just in case we overshoot on our math by a little, we put these here. Since its a switch it won't slow us down at all to put these here.

                case 6:
                    R = V;
                    G = tv;
                    B = pv;
                    break;

                case -1:
                    R = V;
                    G = pv;
                    B = qv;
                    break;

                // The color is not defined, we should throw an error.

                default:
                    //LFATAL("i Value error in Pixel conversion, Value is %d", i);
                    R = G = B = V; // Just pretend its black/white
                    break;
            }
        }
        byte r = (byte)(R * 255.0);
        byte g = (byte)(G * 255.0);
        byte b = (byte)(B * 255.0);
        return (new RGB(r, g, b));
    }

    public static HSV RGBToHSV(RGB rgb)
    {
        double delta, min;
        double h = 0, s, v;

        min = Math.Min(Math.Min(rgb.R, rgb.G), rgb.B);
        v = Math.Max(Math.Max(rgb.R, rgb.G), rgb.B);
        delta = v - min;

        if (v == 0.0)
            s = 0;
        else
            s = delta / v;

        if (s == 0)
            h = 0.0;
        else
        {
            if (rgb.R == v)
                h = (rgb.G - rgb.B) / delta;
            else if (rgb.G == v)
                h = 2 + (rgb.B - rgb.R) / delta;
            else if (rgb.B == v)
                h = 4 + (rgb.R - rgb.G) / delta;

            h *= 60;

            if (h < 0.0)
                h = h + 360;
        }

        return new HSV(h, s, (v / 255));
    }

    public struct RGB
    {
        private byte _r;
        private byte _g;
        private byte _b;

        public RGB(byte r, byte g, byte b)
        {
            this._r = r;
            this._g = g;
            this._b = b;
        }

        public byte R
        {
            get { return this._r; }
            set { this._r = value; }
        }

        public byte G
        {
            get { return this._g; }
            set { this._g = value; }
        }

        public byte B
        {
            get { return this._b; }
            set { this._b = value; }
        }

        public bool Equals(RGB rgb)
        {
            return (this.R == rgb.R) && (this.G == rgb.G) && (this.B == rgb.B);
        }
    }

    public struct HSV
    {
        private double _h;
        private double _s;
        private double _v;

        public HSV(double h, double s, double v)
        {
            this._h = h;
            this._s = s;
            this._v = v;
        }

        public double H
        {
            get { return this._h; }
            set { this._h = value; }
        }

        public double S
        {
            get { return this._s; }
            set { this._s = value; }
        }

        public double V
        {
            get { return this._v; }
            set { this._v = value; }
        }

        public bool Equals(HSV hsv)
        {
            return (this.H == hsv.H) && (this.S == hsv.S) && (this.V == hsv.V);
        }
    }

    public void quit()
    {
        Application.Quit();
    }
}