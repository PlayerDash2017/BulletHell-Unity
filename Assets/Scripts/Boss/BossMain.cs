using UnityEngine;

public class BossMain : MonoBehaviour
{
    // --- Configuración Pública (Configurar en el Inspector) ---
    [Header("Componentes")]
    public GameObject bulletPrefab; // Prefab 2D de la bala
    public GameObject deathEffectPrefab; // Asignar en el Inspector
    public Transform firePoint;     // Punto de salida de la bala (Empty GameObject hijo del enemigo)

    [Header("Parámetros de Disparo")]
    public float fireRate = 1.0f;   // Disparos por segundo
    public float bulletSpeed = 8f; // Velocidad de la bala
    public float spacing = 25f;

    [Header("Salud del Enemigo")]
    public int maxHealth = 30; // Vida máxima (configurada en el Inspector)
    private int currentHealth; // Vida actual

    // --- Variables Privadas ---
    private Transform playerTransform; // Almacenará la Transform del jugador
    private float nextFireTime;        // Controla el tiempo del próximo disparo

    // ------------------------------------------------------------------

    void Start()
    {
        // 1. Obtener la referencia al jugador usando el Tag "Player"
        GameObject player = GameObject.FindWithTag("Player");

        if (player != null)
        {
            playerTransform = player.transform;
        }
        else
        {
            // Muestra una advertencia si no encuentra al jugador.
            Debug.LogError("¡Jugador 'Square' no encontrado! Asegúrate de que tenga el Tag 'Player'.");
        }
        
        // Inicializa el tiempo para que pueda disparar inmediatamente
        nextFireTime = Time.time; 
        currentHealth = maxHealth;
    }

    // Método llamado cuando el Collider2D de la bala toca otro Collider2D (como Trigger)
    private void OnTriggerEnter2D(Collider2D other)
    {
        // 2. Comprobar si lo que toca es el jugador
        if (other.CompareTag("Bullet"))
        {
            TakeDamage();
        }
    }

    public void TakeDamage()
    {
        // Reducir la vida
        currentHealth -= 1;
        
        // Opcional: Mostrar en consola (útil para debug)
        Debug.Log("Enemigo dañado. Vida restante: " + currentHealth);

        // Comprobar si la vida llegó a cero o menos
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    // Función para destruir al enemigo
    void Die()
    {
        Debug.Log("¡Enemigo destruido!");
        
        // Destruir este GameObject (el enemigo)
        Destroy(gameObject);
        
        // Opcional: Aquí podrías añadir efectos de explosión, puntuación, etc.
        Instantiate(deathEffectPrefab, transform.position, Quaternion.identity);
    }

    void Update()
    {
        // 2. Comprobar si puede disparar (si el jugador existe y el tiempo lo permite)
        if (playerTransform != null && Time.time >= nextFireTime)
        {
            ShootPlayer();
            // 3. Establecer el tiempo para el próximo disparo
            nextFireTime = Time.time + 1f / fireRate;
        }
    }

    void ShootPlayer()
    {
        if (currentHealth > 20){//30 - 20 (Ataque circular)
            GameMakerCode.instance_create(400f,304f,bulletPrefab,5f,270f);
            /*int bulletsInCircle = 15;
            
            Vector2 directionToPlayer = playerTransform.position - firePoint.position;

            float angleBase = Mathf.Atan2(directionToPlayer.y, directionToPlayer.x) * Mathf.Rad2Deg;

            // 2. Calcular el incremento de ángulo
            float angleStep = 360f / bulletsInCircle;

            // 3. Crear el patrón circular
            for (int i = 0; i < bulletsInCircle; i++)
            {
                float randomSpeed = Random.Range(4f, 8f);

                // Calcular el ángulo actual: Ángulo Base + un desplazamiento para cada bala
                float currentAngle = angleBase + (i * angleStep);

                // 4. Convertir el ángulo a un Vector de Dirección (seno y coseno)
                // Se usa el desfase de Mathf.Deg2Rad para que trabaje correctamente en Unity
                float dirX = Mathf.Cos(currentAngle * Mathf.Deg2Rad);
                float dirY = Mathf.Sin(currentAngle * Mathf.Deg2Rad);

                Vector2 shootDirection = new Vector2(dirX, dirY).normalized;

                // 5. Instanciar y Disparar
                GameObject bulletGO = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
                Rigidbody2D rb = bulletGO.GetComponent<Rigidbody2D>();

                if (rb != null)
                {
                    // Usa la velocidad y dirección específica para el ataque especial
                    //rb.linearVelocity = shootDirection * randomSpeed;
                    rb.linearVelocity = shootDirection * bulletSpeed;
                }
            }*/
        } else if (currentHealth > 10){//20 - 10 (Lluvia de balas del cielo)
            // Obtener los límites de la cámara
            Camera cam = Camera.main;
            float screenLeft = cam.ViewportToWorldPoint(new Vector3(0, 0, 0)).x;
            float screenRight = cam.ViewportToWorldPoint(new Vector3(1, 0, 0)).x;
            float screenTop = cam.ViewportToWorldPoint(new Vector3(0, 1, 0)).y;

            // Desfase aleatorio inicial
            float offset = Random.Range(0f, spacing);

            // Crear balas distribuidas horizontalmente
            for (float x = screenLeft + offset; x < screenRight; x += spacing)
            {
                Vector2 spawnPosition = new Vector2(x, screenTop);
                GameObject bullet = Instantiate(bulletPrefab, spawnPosition, Quaternion.identity);

                Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    rb.linearVelocity = Vector2.down * bulletSpeed;
                }
            }
        } else {//10 - Dead
            fireRate = 25f;

            GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);

            float randomSpeed = Random.Range(3f, 10f);
            float randomAngle = Random.Range(0f, 360f);

            // Convertir el ángulo a dirección
            float dirX = Mathf.Cos(randomAngle * Mathf.Deg2Rad);
            float dirY = Mathf.Sin(randomAngle * Mathf.Deg2Rad);
            Vector2 direction = new Vector2(dirX, dirY).normalized;

            Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = direction * randomSpeed;
            }
        }
    }
}