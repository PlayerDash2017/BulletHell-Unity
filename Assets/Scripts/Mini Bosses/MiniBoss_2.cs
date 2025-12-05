using UnityEngine;
using UnityEngine.UI;

public class MiniBoss_2 : MonoBehaviour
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
        Count = 4;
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

        if (Timer % 200 == 0){
            Ran = Random.Range(0f,360f);

            for (float i = 0f; i < 360f; i += 360f/Count){
                GameMakerCode.instance_create(400f,99f,bulletPrefab,6f,i + Ran);
            }
        }

        if (Timer % 1500 == 0){
            Count ++;
        }

        if (Timer <= 0){
            GameMakerCode.instance_destroy("Killer");
            FadeController.Instance.StartFade();
            Destroy(gameObject);
        }
    }
}
