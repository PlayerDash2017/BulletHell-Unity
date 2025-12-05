using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class DeathSceneController : MonoBehaviour
{
    public Image redScreen;
    public Image blackScreen;
    public float fadeDuration = 1f;
    public float waitTime = 1f;

    public void StartDeathSequence()
    {
        StartCoroutine(DeathSequence());
    }

    private IEnumerator DeathSequence()
    {
        // 1. Fade OUT rojo (alpha 1 → 0)
        yield return StartCoroutine(Fade(redScreen, 0.5f, 0f));

        // 2. Espera un momento
        yield return new WaitForSeconds(waitTime);

        // 3. Fade IN negro (alpha 0 → 1)
        yield return StartCoroutine(Fade(blackScreen, 0f, 1f));

        // 4. Reiniciar escena
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private IEnumerator Fade(Image img, float startAlpha, float endAlpha)
    {
        float elapsed = 0f;
        Color c = img.color;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / fadeDuration);
            c.a = Mathf.Lerp(startAlpha, endAlpha, t);
            img.color = c;
            yield return null;
        }
    }
}
