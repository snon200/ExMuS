using System.IO;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class androidVersionCheck : MonoBehaviour
{
    private FileInfo f;
    private string currentVer;
    private string newVer;
    private bool set = false;
    public bool updating = false;

    AndroidJavaObject currentActivity;
    AndroidJavaClass UnityPlayer;
    AndroidJavaObject context;

    private void Start()
    {
        if(newVer != null || set == true)
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);

        UnityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        currentActivity = UnityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
        context = currentActivity.Call<AndroidJavaObject>("getApplicationContext");

        currentVer = Application.version;
        GameObject.Find("TextDebug").GetComponent<Text>().text = "v" + currentVer;
        /*f = new FileInfo(Application.persistentDataPath + "/" + "Version.txt");
        if (f.Exists)
        {
            this.currentVer = File.ReadAllText(Application.persistentDataPath + "/" + "Version.txt");
        }*/

        /*
         * ============================================================================================================================================
         * this enables updating!!!!
         * ============================================================================================================================================
         */
        //StartCoroutine(DownloadData());
    }

    IEnumerator DownloadData()
    {
        WWW www = new WWW("https://dl.dropbox.com/s/4uco77juyydopd5/Version.txt?dl=1");
        yield return www;
        // Check www is right
        this.newVer = www.text;
        File.WriteAllText(Application.persistentDataPath + "/" + "Version.txt", this.newVer);
    }

    private void Update()
    {
        if (newVer != null && !set)
        {
            if (!currentVer.Equals(newVer))
            {
                updating = true;

                AndroidJavaClass Toast = new AndroidJavaClass("android.widget.Toast");
                AndroidJavaObject javaString = new AndroidJavaObject("java.lang.String", "There is an update, please wait.");
                AndroidJavaObject toast = Toast.CallStatic<AndroidJavaObject>("makeText", context, javaString, Toast.GetStatic<int>("LENGTH_LONG"));
                toast.Call("show");

                StartCoroutine(downLoadFromServer());
            }
            set = true;
        }
    }

    IEnumerator downLoadFromServer()
    {
        string url = "https://dl.dropbox.com/s/o8yifwxg4065v16/exmus.apk?dl=1";


        string savePath = Path.Combine(Application.persistentDataPath, "data");
        savePath = Path.Combine(savePath, "exmus.apk");
        
        WWW www = new WWW(url);
        
        while (!www.isDone)
        {
            //Must yield below/wait for a frame
            GameObject.Find("TextDebug").GetComponent<Text>().text = "Downloading: " + (www.progress * 100f).ToString("0.##") + "%";
            yield return null;
        }

        byte[] yourBytes = www.bytes;

        GameObject.Find("TextDebug").GetComponent<Text>().text = "Done downloading. Size: " + yourBytes.Length;


        //Create Directory if it does not exist
        if (!Directory.Exists(Path.GetDirectoryName(savePath)))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(savePath));
            GameObject.Find("TextDebug").GetComponent<Text>().text = "Created Dir";
        }

        try
        {
            //Now Save it
            System.IO.File.WriteAllBytes(savePath, yourBytes);
            Debug.Log("Saved Data to: " + savePath.Replace("/", "\\"));
            GameObject.Find("TextDebug").GetComponent<Text>().text = "Saved Data";
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("Failed To Save Data to: " + savePath.Replace("/", "\\"));
            Debug.LogWarning("Error: " + e.Message);
            GameObject.Find("TextDebug").GetComponent<Text>().text = "Error Saving Data";
        }

        //Install APK
        installApp(savePath);
    }

    private bool installApp(string apkPath)
    {
        bool success = true;
        GameObject.Find("TextDebug").GetComponent<Text>().text = "Installing App";

        try
        {
            //Get Activity then Context
            AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
            AndroidJavaObject unityContext = currentActivity.Call<AndroidJavaObject>("getApplicationContext");

            //Get the package Name
            string packageName = unityContext.Call<string>("getPackageName");
            string authority = packageName + ".fileprovider";

            AndroidJavaClass intentObj = new AndroidJavaClass("android.content.Intent");
            string ACTION_VIEW = intentObj.GetStatic<string>("ACTION_VIEW");
            AndroidJavaObject intent = new AndroidJavaObject("android.content.Intent", ACTION_VIEW);


            int FLAG_ACTIVITY_NEW_TASK = intentObj.GetStatic<int>("FLAG_ACTIVITY_NEW_TASK");
            int FLAG_GRANT_READ_URI_PERMISSION = intentObj.GetStatic<int>("FLAG_GRANT_READ_URI_PERMISSION");

            //File fileObj = new File(String pathname);
            AndroidJavaObject fileObj = new AndroidJavaObject("java.io.File", apkPath);
            //FileProvider object that will be used to call it static function
            AndroidJavaClass fileProvider = new AndroidJavaClass("android.support.v4.content.FileProvider");
            //getUriForFile(Context context, String authority, File file)
            AndroidJavaObject uri = fileProvider.CallStatic<AndroidJavaObject>("getUriForFile", unityContext, authority, fileObj);

            intent.Call<AndroidJavaObject>("setDataAndType", uri, "application/vnd.android.package-archive");
            intent.Call<AndroidJavaObject>("addFlags", FLAG_ACTIVITY_NEW_TASK);
            intent.Call<AndroidJavaObject>("addFlags", FLAG_GRANT_READ_URI_PERMISSION);
            currentActivity.Call("startActivity", intent);

            GameObject.Find("TextDebug").GetComponent<Text>().text = "Success";
        }
        catch (System.Exception e)
        {
            GameObject.Find("TextDebug").GetComponent<Text>().text = "Error: " + e.Message;
            success = false;
        }

        return success;
    }
}