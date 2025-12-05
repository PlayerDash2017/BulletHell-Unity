using UnityEngine;

public static class GameMakerCode
{
    public static GameObject instance_create(
        float x, float y, GameObject prefab, float speed, float direction,
        float logicWidth = 800f, float logicHeight = 608f)
    {
        // Tamaño real de la cámara
        float camHeight = Camera.main.orthographicSize * 2f;
        float camWidth = camHeight * Camera.main.aspect;

        // Esquina superior izquierda de la cámara
        Vector2 topLeft = new Vector2(
            Camera.main.transform.position.x - camWidth / 2f,
            Camera.main.transform.position.y + camHeight / 2f
        );

        // Escalar coordenadas lógicas a coordenadas reales
        float worldX = topLeft.x + (x / logicWidth) * camWidth;
        float worldY = topLeft.y - (y / logicHeight) * camHeight;

        Vector2 position = new Vector2(worldX, worldY);

        // Instanciar
        GameObject obj = Object.Instantiate(prefab, position, Quaternion.identity);

        // Dirección y velocidad
        float radians = direction * Mathf.Deg2Rad;
        Vector2 velocity = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)) * speed;

        Rigidbody2D rb = obj.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = velocity;
        }

        return obj;
    }

    public static Vector2 world_to_logic(Vector2 worldPos, float logicWidth = 800f, float logicHeight = 608f)
    {
        float camHeight = Camera.main.orthographicSize * 2f;
        float camWidth = camHeight * Camera.main.aspect;

        Vector2 topLeft = new Vector2(
            Camera.main.transform.position.x - camWidth / 2f,
            Camera.main.transform.position.y + camHeight / 2f
        );

        float x = (worldPos.x - topLeft.x) / camWidth * logicWidth;
        float y = (topLeft.y - worldPos.y) / camHeight * logicHeight;

        return new Vector2(x, y);
    }


    // Función que detecta si un objeto existe en la escena
    public static bool instance_exists(string objectName)
    {
        GameObject obj = GameObject.Find(objectName);

        if (obj != null)
        {
            return true; // El objeto existe
        }
        else
        {
            return false; // El objeto NO existe
        }
    }

    // Funcion para destruir los objetos de la escena que tengan un tag
    public static void instance_destroy(string tag)
    {
        GameObject[] objects = GameObject.FindGameObjectsWithTag(tag);

        foreach (GameObject obj in objects)
        {
            Object.Destroy(obj);
        }
    }

    public static void repeat(int times, System.Action action)
    {
        for (int i = 0; i < times; i++)
        {
            action();
        }
    }
}

