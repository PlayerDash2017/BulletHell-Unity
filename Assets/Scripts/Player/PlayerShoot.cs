using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    // 1. **Referencia al Prefab de la bala:** Asigna el Prefab de la PlayerBullet aquí
    public GameObject bulletPrefab;

    // 2. **Punto de Spawn:** Objeto vacío que indica dónde aparece la bala (el "cañón")
    public Transform firePoint;

    // 3. **Configuración del disparo**
    public float fireRate = 0.5f; // Cadencia: tiempo (en segundos) entre disparos

    private float nextFireTime = 0f; // Controla cuándo se puede volver a disparar

    void Update()
    {
        // Dispara si se presiona la tecla Z Y ha pasado el tiempo de fireRate
        if (Input.GetKey(KeyCode.Z) && Time.time >= nextFireTime)
        {
            //Shoot();
        }
    }

    void Shoot()
    {
        // 1. Establece el tiempo del próximo disparo
        nextFireTime = Time.time + fireRate;

        // 2. Crea la bala en la posición y rotación del 'firePoint'
        GameObject bulletInstance = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        // 3. Obtiene el script de la bala para configurarla
        PlayerBullet bulletScript = bulletInstance.GetComponent<PlayerBullet>();

        // 4. Configura la dirección de la bala
        if (bulletScript != null)
        {
            // La bala se disparará hacia la derecha (local) del FirePoint
            bulletScript.direction = firePoint.up; 
        }
    }
}