using UnityEngine;
using UnityEngine.UI;

public class MiniBoss_4 : MonoBehaviour
{
    [Header("Componentes")]
    public GameObject bulletPrefab;
    public Image timerBar; // referencia a la barra en la UI

    private int Timer = 60 * 120;
    private int MaxTimer = 60 * 120;
    private float Ran;
    private int Count;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Ran = Random.Range(0f,360f);
        Count = 1;
    }

    // Update is called once per frame
    void Update()
    {
        if (GameMakerCode.instance_exists("objPlayer"))
            { Timer --; }
        
        if (timerBar != null)
        {
            float fill = Mathf.Clamp01((float)Timer / MaxTimer);
            timerBar.fillAmount = fill;
            timerBar.color = Color.Lerp(Color.red, Color.green, (float)Timer / MaxTimer);
        }

        if (Timer == 60 * 120 - 5){
            for (float i = 0f; i <= 608f; i += 608f/20f){
                GameObject b = GameMakerCode.instance_create(0f,i,bulletPrefab,0.35f,0);
                b.GetComponent<BossBullet>().destroyDuration = 5000f;

                GameObject bb = GameMakerCode.instance_create(800f,i,bulletPrefab,0.35f,180);
                bb.GetComponent<BossBullet>().destroyDuration = 5000f;
            }

            for (float i = 0f; i <= 800f; i += 800f/30f){
                GameObject bbb = GameMakerCode.instance_create(i,0f,bulletPrefab,0.3f,270);
                bbb.GetComponent<BossBullet>().destroyDuration = 5000f;
            }
        }

        if (Timer % 50 == 0){
            Vector2 logicPos = GameMakerCode.world_to_logic(transform.position);

            GameMakerCode.repeat(Count, () =>
            {
                GameObject bbbb = GameMakerCode.instance_create(logicPos.x,logicPos.y,bulletPrefab,Random.Range(1f,3f),Random.Range(180f,360f));
                bbbb.GetComponent<BossBullet>().destroyDuration = 10f;
                bbbb.transform.localScale = new Vector3(0.3f, 0.3f, 1f);
            });
        }

        if (Timer % 2000 == 0){
            Count ++;
        }

        if (Timer <= 0){
            GameMakerCode.instance_destroy("Killer");
            FadeController.Instance.StartFade();
            Destroy(gameObject);
        }
    }
}
