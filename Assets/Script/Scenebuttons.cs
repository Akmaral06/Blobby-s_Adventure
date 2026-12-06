using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneButtons : MonoBehaviour
{
    void Start()
    {
        LocalizationManager.LoadSavedLanguage();

        if (AdManager.Instance != null)
            AdManager.Instance.ShowBanner();
    }

    public void Load(string sceneName)
    {
        if (AdManager.Instance != null)
            AdManager.Instance.HideBanner();

        SceneManager.LoadScene(sceneName);
    }

    public void Quit()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void WatchAdForBonus()
    {
        if (AdManager.Instance == null) return;

        AdManager.Instance.ShowRewarded(() =>
        {
            SaveData data = SaveManager.Load();
            data.extraLifeBonus = true;
            SaveManager.Save(data);
            Debug.Log("[SceneButtons] Bonus granted after rewarded ad.");
        });
    }
}