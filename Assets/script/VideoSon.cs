using UnityEngine;
using UnityEngine.Video;

public class VideoSon : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public AudioSource audioSource;

    void Start()
    {
        // Lier le VideoPlayer à l’AudioSource
        videoPlayer.audioOutputMode = VideoAudioOutputMode.AudioSource;
        videoPlayer.SetTargetAudioSource(0, audioSource);

        // Activer la piste audio
        videoPlayer.EnableAudioTrack(0, true);

        // Lecture
        videoPlayer.Play();
        audioSource.Play();
    }
}