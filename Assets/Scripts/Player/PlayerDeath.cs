using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Killer"))
        {
            // Buscar el controlador de la pantalla de muerte
            DeathSceneController controller = FindObjectOfType<DeathSceneController>();
            if (controller != null)
            {
                controller.StartDeathSequence();
            }

            // Destruir al jugador
            //SoundManager.instance.PlaySound(sndPlayerDeath);
            Destroy(gameObject);
        }
    }
}
