using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public AudioClip music;
    [Range(0f, 1f)] public float volume = 0.4f;

    private AudioSource source;

    void Start()
    {
        source = gameObject.AddComponent<AudioSource>();
        source.clip = music;
        source.loop = true;
        source.volume = volume;
        source.Play();
    }

    public void StopMusic()
    {
        if (source != null)
            source.Stop();
    }
}
