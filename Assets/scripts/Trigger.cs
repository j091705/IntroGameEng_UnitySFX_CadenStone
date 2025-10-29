using UnityEngine;

public class Trigger : MonoBehaviour
{
    public AudioSource Song;

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            if (Song.isPlaying)
            {
                Song.Pause();
            }
            else
                Song.UnPause();
        }
    }

}
