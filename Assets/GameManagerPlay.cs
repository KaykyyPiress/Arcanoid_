using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagerPlay : MonoBehaviour
{
    public void Play()
    {
        SceneManager.LoadScene("FacePrimary");
    }

    public void VoltarMenu()
    {
        SceneManager.LoadScene("Menu");
    }
}