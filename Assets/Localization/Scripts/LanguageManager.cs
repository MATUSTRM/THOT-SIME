using UnityEngine;
using System;
using System.Collections.Generic;

public class LanguageManager : MonoBehaviour
{
    public static LanguageManager Instance { get; private set; }

    [Header("Localization")]
    [SerializeField] private TextAsset translationsFile;
    [SerializeField] private string defaultLanguage = "Spanish";

    private Dictionary<string, Dictionary<string, string>> translations =
        new Dictionary<string, Dictionary<string, string>>();

    private List<string> availableLanguages = new List<string>();

    private string currentLanguage;

    public event Action OnLanguageChanged;

    public string CurrentLanguage => currentLanguage;

    public IReadOnlyList<string> AvailableLanguages => availableLanguages;

    private const string LANGUAGE_KEY = "SelectedLanguage";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadTranslations();

        string savedLanguage = PlayerPrefs.GetString(
            LANGUAGE_KEY,
            defaultLanguage
        );

        SetLanguage(savedLanguage);
    }

    private void LoadTranslations()
    {
        if (translationsFile == null)
        {
            Debug.LogError("Translations CSV no está asignado.");
            return;
        }

        List<List<string>> rows = ParseCSV(translationsFile.text);

        if (rows.Count < 2)
        {
            Debug.LogError("El archivo CSV no contiene traducciones.");
            return;
        }

        List<string> headers = rows[0];

        for (int i = 1; i < headers.Count; i++)
        {
            string language = headers[i].Trim();

            if (string.IsNullOrEmpty(language))
                continue;

            availableLanguages.Add(language);
            translations[language] = new Dictionary<string, string>();
        }

        for (int i = 1; i < rows.Count; i++)
        {
            List<string> row = rows[i];

            if (row.Count == 0)
                continue;

            string key = row[0].Trim();

            if (string.IsNullOrEmpty(key))
                continue;

            for (int j = 1; j < headers.Count && j < row.Count; j++)
            {
                string language = headers[j].Trim();

                if (translations.ContainsKey(language))
                {
                    translations[language][key] = row[j];
                }
            }
        }

        Debug.Log("Traducciones cargadas correctamente.");
    }

    public void SetLanguage(string language)
    {
        if (!translations.ContainsKey(language))
        {
            Debug.LogWarning("Idioma no disponible: " + language);
            return;
        }

        if (currentLanguage == language)
            return;

        currentLanguage = language;

        PlayerPrefs.SetString(LANGUAGE_KEY, language);
        PlayerPrefs.Save();

        OnLanguageChanged?.Invoke();
    }

    public string GetText(string key)
    {
        if (translations.TryGetValue(currentLanguage, out var language))
        {
            if (language.TryGetValue(key, out string value))
                return value;
        }

        Debug.LogWarning("Traducción no encontrada: " + key);

        return key;
    }

    private List<List<string>> ParseCSV(string csv)
    {
        List<List<string>> rows = new List<List<string>>();
        List<string> row = new List<string>();
        string field = "";
        bool insideQuotes = false;

        for (int i = 0; i < csv.Length; i++)
        {
            char c = csv[i];

            if (c == '"')
            {
                if (insideQuotes && i + 1 < csv.Length && csv[i + 1] == '"')
                {
                    field += '"';
                    i++;
                }
                else
                {
                    insideQuotes = !insideQuotes;
                }
            }
            else if (c == ',' && !insideQuotes)
            {
                row.Add(field);
                field = "";
            }
            else if ((c == '\n' || c == '\r') && !insideQuotes)
            {
                if (c == '\r' && i + 1 < csv.Length && csv[i + 1] == '\n')
                    i++;

                row.Add(field);
                rows.Add(row);

                row = new List<string>();
                field = "";
            }
            else
            {
                field += c;
            }
        }

        if (field.Length > 0 || row.Count > 0)
        {
            row.Add(field);
            rows.Add(row);
        }

        return rows;
    }
}