using System.Collections;
using UnityEngine;

public class GlobalEffects : MonoBehaviour
{
    public static GlobalEffects instance { get; private set; }

    private void Awake()
    {
        if (instance != null && instance != this) //if duplicate instances
            Destroy(this);
        else
            instance = this;
    }

    [SerializeField] private float hitStopDuration; //hit stop duration

    private bool hitStopActive = false; //if hitstop is currently active

    //pause time scale for the hit stop duration
    public void HitStop()
    {
        //don't play hitstop if already playing
        if (hitStopActive)
            return;

        Debug.Log("HitStop");
        Time.timeScale = 0f;
        StartCoroutine(ResetTimeScale(hitStopDuration));
    }

    //return time scale to normal after set duration
    private IEnumerator ResetTimeScale(float duration)
    {
        Debug.Log("ResetTimeScale");
        hitStopActive = true;

        yield return new WaitForSecondsRealtime(duration);
        Time.timeScale = 1f;

        hitStopActive = false;
    }
}
