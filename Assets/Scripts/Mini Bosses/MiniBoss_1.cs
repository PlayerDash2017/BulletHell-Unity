using UnityEngine;
using UnityEngine.UI;

public class MiniBoss_1 : MonoBehaviour
{
    [Header("Componentes")]
    public Transform firePoint;
    public GameObject bulletPrefab;
    public Image timerBar; // referencia a la barra en la UI

    private int Timer = 60 * 120;
    private int MaxTimer = 60 * 120;
    private float Ran;
    private float Count; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Ran = Random.Range(0f,360f);
        Count = 4f;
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

        if (Timer % 30 == 0){
            for (float i = 0f; i < 360f; i += 360f/Count){
                GameMakerCode.instance_create(400f,99f,bulletPrefab,6f,i + Ran);
            }
        }

        if (Timer % 200 == 0){
            Ran = Random.Range(0f,360f);
        }

        if (Timer % (200*2) == 0){
            Count += 1f;
        }

        if (Timer <= 0){
            GameMakerCode.instance_destroy("Killer");
            FadeController.Instance.StartFade();
            Destroy(gameObject);
        }
    }
}
