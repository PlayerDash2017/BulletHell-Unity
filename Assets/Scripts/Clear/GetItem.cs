using UnityEngine;
using UnityEngine.SceneManagement;

public class GetItem : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            SceneManager.LoadScene("rClear"); // Reemplaza con el nombre de tu escena principal

            // Destruir el ítem
            Destroy(gameObject);
        }
    }
}