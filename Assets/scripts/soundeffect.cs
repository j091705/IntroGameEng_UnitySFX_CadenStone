using UnityEngine;

public class soundeffect : MonoBehaviour
{
    public AudioSource Sound;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Sound.Play();
        }
    }

}

