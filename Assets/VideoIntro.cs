using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class VideoIntro : MonoBehaviour
{
    public string proximaCena = "FacePrimary";
    private VideoPlayer video;

    void Start()
    {
        video = GetComponent<VideoPlayer>();
        video.loopPointReached += AoTerminar;
    }

    void AoTerminar(VideoPlayer vp)
    {
        SceneManager.LoadScene(proximaCena);
    }

    void Update()
    {
        // opcional: pular a intro apertando espaço
        if (Input.GetKeyDown(KeyCode.Space))
            SceneManager.LoadScene(proximaCena);
    }
}