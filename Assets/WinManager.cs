using UnityEngine;
using UnityEngine.SceneManagement;

public class WinManager : MonoBehaviour
{
    public static WinManager instance;

    public int blocosRestantes;
    public string cenaVitoria = "Win";

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        blocosRestantes = GameObject.FindGameObjectsWithTag("Bricks").Length;
        Debug.Log("Blocos restantes: " + blocosRestantes);
    }

    public void BlocoDestruido()
    {
        blocosRestantes--;

        if (blocosRestantes < 0)
            blocosRestantes = 0;

        Debug.Log("Blocos restantes: " + blocosRestantes);

        if (blocosRestantes <= 0)
        {
            Debug.Log("VOCÊ VENCEU!");
            SceneManager.LoadScene(cenaVitoria);
        }
    }
}