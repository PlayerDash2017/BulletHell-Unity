using UnityEngine;

public class PlayerBullet : MonoBehaviour
{
    public int damage = 1; // Cuánto daño hace esta bala

    // Velocidad de la bala
    public float speed = 10f;

    // Dirección en la que se moverá (se establece al ser disparada)
    public Vector3 direction = Vector3.right;

    // Tiempo de vida
    public float lifetime = 3f; 

    private void Start()
    {
        // Destruye la bala después de 'lifetime' segundos
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        // Mueve la bala continuamente
        transform.Translate(direction * speed * Time.deltaTime, Space.World);
    }

    /*private void OnTriggerEnter2D(Collider2D other)
    {
        // Intentamos obtener el script EnemyMain del objeto que tocamos
        BossMain enemy = other.GetComponent<BossMain>();

        if (enemy != null)
        {
            // 1. El objeto tocado tiene el script EnemyMain (es un enemigo)
            enemy.TakeDamage(damage);
            Debug.Log("Quitando vida al enemigo");

            // 2. Destruir la bala del jugador inmediatamente después de golpear
            Destroy(gameObject);
        }
    }*/
}