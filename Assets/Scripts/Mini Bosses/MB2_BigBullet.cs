using UnityEngine;

public class MB2_BigBullet : MonoBehaviour
{
    public GameObject miniBulletPrefab;

    private Camera cam;

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        if (IsOutsideCamera())
        {
            GameMakerCode.repeat(3, () =>
            {
                Vector2 logicPos = GameMakerCode.world_to_logic(transform.position);
                GameMakerCode.instance_create(logicPos.x,logicPos.y,miniBulletPrefab,1f,Random.Range(0f,360f));
            });
            Destroy(gameObject);
        }
    }

    bool IsOutsideCamera()
    {
        Vector3 viewPos = cam.WorldToViewportPoint(transform.position);

        return viewPos.x < 0f || viewPos.x > 1f ||
               viewPos.y < 0f || viewPos.y > 1f;
    }
}
