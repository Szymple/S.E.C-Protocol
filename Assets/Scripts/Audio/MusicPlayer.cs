using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicPlayer : MonoBehaviour
{
    // Música
    [SerializeField] private AudioClip musicClip;

    // Volumen
    [Range(0f, 1f)][SerializeField] private float volume = 0.3f;

    private void Start()
    {
        AudioSource source = GetComponent<AudioSource>();
        source.clip = musicClip;
        source.volume = volume;
        source.loop = true;
        source.playOnAwake = false;
        source.spatialBlend = 0f;

        // Empezar la música
        if (musicClip != null) source.Play();
    }
}