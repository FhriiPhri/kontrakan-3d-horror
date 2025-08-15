using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public class SceneManagement : MonoBehaviour
{
    public string sceneName;
    public PlayableDirector timeline;
    public GameObject goSettings;
    public GameObject goUtamanya;
    public GameObject goJudulnya;
    public void LoadScene()
    {
        SceneManager.LoadScene(sceneName);
    }

    public void Settings()
    {
        goUtamanya.SetActive(false);
        goJudulnya.SetActive(false);
        goSettings.SetActive(true);
    }

    public void BalikKeMenuUtama()
    {
        goUtamanya.SetActive(true);
        goJudulnya.SetActive(true);
        goSettings.SetActive(false);
    }

    public void LogoTengah()
    {
        timeline.Play();
    }

    public void Quit()
    {
        Application.Quit();
    }
}