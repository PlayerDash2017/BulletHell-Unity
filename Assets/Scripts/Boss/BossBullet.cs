using UnityEngine;
using UnityEngine.SceneManagement; // 1. Necesario para manejar escenas

public class BossBullet : MonoBehaviour
{
    public float destroyDuration = 5f;

    // Opcional: Si no usaste el script de autodestrucción, puedes añadirlo aquí
    void Start()
    {
        // Destruye la bala después de un tiempo para evitar que se acumulen
        Destroy(gameObject, destroyDuration); 
    }
}