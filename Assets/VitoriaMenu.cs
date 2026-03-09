using UnityEngine;
using UnityEngine.SceneManagement;

public class VitoriaMenu : MonoBehaviour
{
    public void JogarNovamente()
    {
        SceneManager.LoadScene("FacePrimary");
    }

    public void VoltarMenu()
    {
        SceneManager.LoadScene("Apresentacao");
    }
}