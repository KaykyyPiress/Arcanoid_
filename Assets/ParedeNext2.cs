using UnityEngine;
using UnityEngine.SceneManagement;

public class paredeNext2 : MonoBehaviour
{
    [Header("Nome da cena que será carregada")]
    public string  nomeDaCena = "Lose"; // Substitua pelo nome da cena que deseja carregar

    [Header("Tag da bola")]
    public string tagDaBola = "TagBall";

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(tagDaBola))
        {
            CarregarCena();
        }
    }

    void CarregarCena()
    {
        if (nomeDaCena != "")
        {
            SceneManager.LoadScene(nomeDaCena);
        }
        else
        {
            Debug.LogWarning("Nenhum nome de cena foi definido!");
        }
    }
}