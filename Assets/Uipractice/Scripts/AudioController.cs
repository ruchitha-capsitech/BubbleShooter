using UnityEngine;
using UnityEngine.Video;

public class AudioController : MonoBehaviour
{
    public AudioSource audioSource;
    public VideoPlayer videoPlayer;
    public Transform player;

    public float maxDistance = 10f;
    public float minDistance = 0f;

    void Start()
    {
        // IMPORTANT: make sure VideoPlayer sends audio to AudioSource
        videoPlayer.audioOutputMode = VideoAudioOutputMode.AudioSource;
        videoPlayer.SetTargetAudioSource(0, audioSource);
    }

    void Update()
    {
        float dist = Vector3.Distance(player.position, transform.position);

        if (dist <= minDistance)
        {
            audioSource.volume = 1f;
        }
        else if (dist >= maxDistance)
        {
            audioSource.volume = 0f;
        }
        else
        {
            float t = 1 - ((dist - minDistance) / (maxDistance - minDistance));
            audioSource.volume = t;
        }
    }
}
