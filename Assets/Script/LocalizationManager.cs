using System.Collections.Generic;
using UnityEngine;

public enum Language { EN, RU, KZ }

public static class LocalizationManager
{
    public static Language CurrentLanguage = Language.EN;

    private static Dictionary<string, Dictionary<Language, string>> translations = new Dictionary<string, Dictionary<Language, string>>
    {
        { "play_button",      new Dictionary<Language, string> { { Language.EN, "Play" },        { Language.RU, "Играть" },       { Language.KZ, "Ойнау" } } },
        { "quit_button",      new Dictionary<Language, string> { { Language.EN, "Quit" },         { Language.RU, "Выход" },        { Language.KZ, "Шығу" } } },
        { "watch_ad_button",  new Dictionary<Language, string> { { Language.EN, "Watch Ad for Bonus" }, { Language.RU, "Смотреть рекламу за бонус" }, { Language.KZ, "Бонус үшін жарнама көру" } } },
        { "coins_label",      new Dictionary<Language, string> { { Language.EN, "Coins:" },       { Language.RU, "Монеты:" },      { Language.KZ, "Монеталар:" } } },
        { "resume_button",    new Dictionary<Language, string> { { Language.EN, "Resume" },       { Language.RU, "Продолжить" },   { Language.KZ, "Жалғастыру" } } },
        { "restart_button",   new Dictionary<Language, string> { { Language.EN, "Restart" },      { Language.RU, "Заново" },       { Language.KZ, "Қайта бастау" } } },
        { "you_win_label",    new Dictionary<Language, string> { { Language.EN, "You Win!" },     { Language.RU, "Вы выиграли!" }, { Language.KZ, "Сіз жеңдіңіз!" } } },
        { "reset_progress",   new Dictionary<Language, string> { { Language.EN, "Reset progress?" },{ Language.RU, "Сбросить прогресс" },{ Language.KZ, "Прогресті тастау" } } },
        { "confirm_reset_text", new Dictionary<Language, string> { { Language.EN, "Do you really want to reset all progress?" }, { Language.RU, "Вы действительно хотите сбросить весь прогресс?" }, { Language.KZ, "Барлық прогресті шынымен тастағыңыз келе ме?" } } },
        { "yes_button", new Dictionary<Language, string> { { Language.EN, "Yes" }, { Language.RU, "Да" }, { Language.KZ, "Иә" } } },
        { "no_button",  new Dictionary<Language, string> { { Language.EN, "No" },  { Language.RU, "Нет" }, { Language.KZ, "Жоқ" } } },
        { "level_1", new Dictionary<Language, string> { { Language.EN, "Level 1" }, { Language.RU, "Уровень 1" }, { Language.KZ, "1-деңгей" } } },
        { "level_2", new Dictionary<Language, string> { { Language.EN, "Level 2" }, { Language.RU, "Уровень 2" }, { Language.KZ, "2-деңгей" } } },
        { "level_3", new Dictionary<Language, string> { { Language.EN, "Level 3" }, { Language.RU, "Уровень 3" }, { Language.KZ, "3-деңгей" } } },
        { "menu_button", new Dictionary<Language, string> { { Language.EN, "Menu" }, { Language.RU, "Меню" }, { Language.KZ, "Мәзір" } } },
    };

    public static string Get(string key)
    {
        if (translations.TryGetValue(key, out var entry) && entry.TryGetValue(CurrentLanguage, out var text))
            return text;

        return "[" + key + "]"; 
    }

    public static void SetLanguage(Language lang)
    {
        CurrentLanguage = lang;
        SaveData data = SaveManager.Load();
        data.language = (int)lang;
        SaveManager.Save(data);

        LocalizedText.RefreshAll();
    }

    public static void LoadSavedLanguage()
    {
        SaveData data = SaveManager.Load();
        CurrentLanguage = (Language)data.language;
    }
}