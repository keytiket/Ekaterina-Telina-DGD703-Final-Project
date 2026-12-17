using UnityEngine;

// Keeps the music playing across scenes; a second copy (when returning to the menu) removes itself.
public class MusicPlayer : MonoBehaviour
{
    public static AudioSource Source { get; private set; }

    void Awake()
    {
        if (Source) { gameObject.SetActive(false); Destroy(gameObject); return; }
        Source = GetComponent<AudioSource>();
        DontDestroyOnLoad(gameObject);
    }
}
