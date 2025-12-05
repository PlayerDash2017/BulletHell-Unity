using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private float speed;

    //Limite de la sala
    private Camera cam;
    private Vector3 minBounds;
    private Vector3 maxBounds;

    void Start()
    {
        cam = Camera.main;

        // Calculamos los límites de la cámara en coordenadas de mundo
        minBounds = cam.ViewportToWorldPoint(new Vector3(0, 0, cam.nearClipPlane));
        maxBounds = cam.ViewportToWorldPoint(new Vector3(1, 1, cam.nearClipPlane));
    }

    void Update()
    {
        float moveX = 0f;
        float moveY = 0f;
        speed = 5f;

        // Velocidad baja al presionar Shift
        bool ShiftKey = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
        if (ShiftKey)
        {
            speed = 2f;
        }

        if (Input.GetKey(KeyCode.UpArrow))
        {
            moveY = 1f;
        }
        if (Input.GetKey(KeyCode.DownArrow))
        {
            moveY = -1f;
        }
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            moveX = -1f;
        }
        if (Input.GetKey(KeyCode.RightArrow))
        {
            moveX = 1f;
        }

        // Creamos el vector de movimiento en 2D
        Vector3 movement = new Vector3(moveX, moveY, 0f).normalized;

        // Mover al jugador
        transform.Translate(movement * speed * Time.deltaTime);

        // Clampeamos la posición dentro de los límites de la cámara
        float clampedX = Mathf.Clamp(transform.position.x, minBounds.x, maxBounds.x);
        float clampedY = Mathf.Clamp(transform.position.y, minBounds.y, maxBounds.y);

        transform.position = new Vector3(clampedX, clampedY, transform.position.z);
    }
}
