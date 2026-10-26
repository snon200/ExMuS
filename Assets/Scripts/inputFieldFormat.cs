using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

public class inputFieldFormat : MonoBehaviour
{
    private InputField inputField;

    private void OnEnable()
    {
        inputField = GetComponent<InputField>();

        //Register InputField Event
        inputField.onValueChanged.AddListener(inputValueChanged);
    }

    private static string CleanInput(string strIn)
    {
        // Replace invalid characters with empty strings.
        return Regex.Replace(strIn,
              @"[^a-zA-Z0-9`!@#$%^&*()_+|\-=\\{}\[\]:"";'<>?,./]", "");
    }

    //Called when Input changes
    public void inputValueChanged(string attemptedVal)
    {
        inputField.text = CleanInput(attemptedVal);
    }

    private void OnDisable()
    {
        //Un-Register InputField Events
        inputField.onValueChanged.RemoveAllListeners();
    }
}
