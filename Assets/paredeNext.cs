using UnityEngine;
using UnityEngine.SceneManagement;

public class paredeNext : MonoBehaviour
{
    public string  nomeDaCena = "Lose"; 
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