using UnityEngine;
using UnityEngine.SceneManagement;

public class NextFase : MonoBehaviour
{
    public static NextFase instance;

    
    public string tagBloco = "Bricks";

    public string cenaVitoria = "FaceSecundary";

    private int blocosRestantes;
    private bool venceu = false;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }

    void Start()
    {
        // Conta automaticamente quantos blocos existem na cena
        GameObject[] blocos = GameObject.FindGameObjectsWithTag(tagBloco);
        blocosRestantes = blocos.Length;

        Debug.Log("Blocos restantes (início): " + blocosRestantes);

        // Se não tiver nenhum bloco, não fica preso
        if (blocosRestantes <= 0)
        {
            Debug.LogWarning("Nenhum bloco com a tag '" + tagBloco + "' foi encontrado.");
        }
    }

    public void BlocoDestruido()
    {
        if (venceu) return;

        blocosRestantes--;
        Debug.Log("Blocos restantes: " + blocosRestantes);

        if (blocosRestantes <= 0)
        {
            venceu = true;
            Debug.Log("VOCÊ VENCEU!");
            SceneManager.LoadScene(cenaVitoria);
        }
    }
}