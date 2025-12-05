using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class FadeController : MonoBehaviour
{
    public static FadeController Instance;

    public Image fadeImage;
    public float fadeSpeed = 1f;
    public string nextScene;

    private bool fading = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        fadeImage.color = new Color(0, 0, 0, 0);
    }

    public void StartFade()
    {
        fading = true;
    }

    void Update()
    {
        if (fading)
        {
            Color c = fadeImage.color;
            c.a = Mathf.MoveTowards(c.a, 1f, fadeSpeed * Time.deltaTime);
            fadeImage.color = c;

            if (c.a >= 1f)
            {
                SceneManager.LoadScene(nextScene);
            }
        }
    }
}
