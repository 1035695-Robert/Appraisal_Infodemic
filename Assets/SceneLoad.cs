using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoad : MonoBehaviour
{
    public static SceneLoad instance;

    private void Awake()
    {
        if (instance == null)
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }
    public void ButtonSceneLoad(string sceneName)
    {
        StartCoroutine(LoadScene(sceneName));
    }
    public IEnumerator LoadScene(string sceneName)
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
        if (operation == null)
        {
            yield break;
        }
        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / .9f);
            yield return null;
        }
    }
}