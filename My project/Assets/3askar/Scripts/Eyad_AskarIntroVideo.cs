using UnityEngine;
using UnityEngine.Video;

public class Eyad_AskarIntroVideo : MonoBehaviour
{
    private VideoPlayer vp;

    void Start()
    {
        vp = GetComponent<VideoPlayer>();
        vp.loopPointReached += EndVideo;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
        {
            EndVideo(vp);
        }
    }

    void EndVideo(VideoPlayer source)
    {
        vp.Stop();
        vp.enabled = false;
        enabled = false;
    }
}