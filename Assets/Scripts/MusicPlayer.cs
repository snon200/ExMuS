using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip[] songs;

    private int nextSong = 0;

    // Start is called before the first frame update
    private void Start()
    {
        PlayNextSong();
    }
    
    //play next song in array in order
    private void PlayNextSong()
    {
        Debug.Log($"Playing next song - {nextSong}");

        audioSource.clip = songs[nextSong];
        audioSource.Play();

        StartCoroutine(WaitForSongEnd(songs[nextSong].length));

        nextSong++;
        if (nextSong >= songs.Length) //finished playing every song
            nextSong = 0; //return to first song
    }

    //wait for the duration of the song to pass before playing next song
    private IEnumerator WaitForSongEnd(float duration)
    {
        yield return new WaitForSeconds(duration);

        PlayNextSong();
    }
}
