
using UnityEngine;
using UnityEngine.Video;

public class CutsceneController : MonoBehaviour
{
    public VideoPlayer videoPlayer;

    void Start()
    {
        videoPlayer.loopPointReached += EndCutscene;
    }

    void EndCutscene(VideoPlayer vp)
    {
        gameObject.SetActive(false);
    }
}
