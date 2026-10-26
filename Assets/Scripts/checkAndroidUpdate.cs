using System.Collections;
using UnityEngine;
using Google.Play.AppUpdate;
using Google.Play.Common;
using UnityEngine.UI;

public class checkAndroidUpdate : MonoBehaviour
{
    [SerializeField] private Text inAppStatus;
    private AppUpdateManager appUpdateManager;
    
    void Start()
    {
        inAppStatus.text = "Start";
        try
        {
            appUpdateManager = new AppUpdateManager();
            StartCoroutine(CheckForUpdate());
        }
        catch (System.Exception ex)
        {
            inAppStatus.text = ex.ToString();
        }
    }

    private IEnumerator CheckForUpdate()
    {
        inAppStatus.text = "CheckForUpdate";

        PlayAsyncOperation<AppUpdateInfo, AppUpdateErrorCode> appUpdateInfoOperation;
        try
        {
            appUpdateInfoOperation = appUpdateManager.GetAppUpdateInfo();
        }
        catch (System.Exception ex)
        {
            inAppStatus.text = "CheckForUpdate\n" + ex.ToString();
        }

        appUpdateInfoOperation = appUpdateManager.GetAppUpdateInfo();

        // wait until the asynchronous operation completes.
        yield return appUpdateInfoOperation;

        inAppStatus.text = "before try";

        try
        {
            inAppStatus.text = "try";

            //if (appUpdateInfoOperation.IsSuccessful)
            //{
            var appUpdateInforResult = appUpdateInfoOperation.GetResult();
            // Check AppUpdateInfo's UpdateAvailability, UpdatePriority,
            // IsUpdateTypeAllowed(), etc. and decide whether to ask the user
            // to start an in-app update.

            //display if there is an update or not
            if (appUpdateInforResult.UpdateAvailability == UpdateAvailability.UpdateAvailable)
            {
                inAppStatus.text = UpdateAvailability.UpdateAvailable.ToString();
            }
            else
            {
                inAppStatus.text = "No Update Available";
            }

            // Creates an AppUpdateOptions defining an immediate in-app
            // update flow and its parameters.
            var appUpdateOptions = AppUpdateOptions.ImmediateAppUpdateOptions();
            StartCoroutine(StartImmediateUpdate(appUpdateInforResult, appUpdateOptions));
            //}
        } catch (System.Exception ex)
        {
            inAppStatus.text = "try\n" + ex.ToString();
        }
    }

    IEnumerator StartImmediateUpdate(AppUpdateInfo appUpdateInfoOp_i, AppUpdateOptions appUpdateOptions_i)
    {
        inAppStatus.text = "StartImmediateUpdate";
        // Creates an AppUpdateRequest that can be used to monitor the
        // requested in-app update flow.
        var startUpdateRequest = appUpdateManager.StartUpdate(
            // The result returned by PlayAsyncOperation.GetResult().
            appUpdateInfoOp_i,
                      // The AppUpdateOptions created defining the requested in-app update
                      // and its parameters.
                      appUpdateOptions_i
            );
        yield return startUpdateRequest;

        // If the update completes successfully, then the app restarts and this line
        // is never reached. If this line is reached, then handle the failure (for
        // example, by logging result.Error or by displaying a message to the user).
    }
}