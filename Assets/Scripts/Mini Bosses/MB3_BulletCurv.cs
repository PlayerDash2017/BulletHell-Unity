using UnityEngine;

public class MB3_BulletCurv : MonoBehaviour
{
    public float curveAmount = 2f;   // cuánto gira por frame (en grados)
    private float speed;
    private float direction;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // Leer velocidad inicial desde el rigidbody (puesta por instance_create)
        Vector2 vel = rb.linearVelocity;

        // Si la bala nace con velocidad cero, no se puede calcular dirección
        if (vel.sqrMagnitude > 0.0001f)
        {
            speed = vel.magnitude;
            direction = Mathf.Atan2(vel.y, vel.x) * Mathf.Rad2Deg;
        }
        else
        {
            // Valor por defecto si no tiene velocidad inicial
            speed = 5f;
            direction = 0f;
        }
    }

    void Update()
    {
        // Igual que en GameMaker: direction += 2
        direction += curveAmount;

        float rad = direction * Mathf.Deg2Rad;
        Vector2 newVel = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * speed;
        rb.linearVelocity = newVel;
    }
}
