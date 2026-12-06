using UnityEngine;

public class LanguageSwitcher : MonoBehaviour
{
    public void SetEnglish()
    {
        LocalizationManager.SetLanguage(Language.EN);
    }

    public void SetRussian()
    {
        LocalizationManager.SetLanguage(Language.RU);
    }

    public void SetKazakh()
    {
        LocalizationManager.SetLanguage(Language.KZ);
    }
}