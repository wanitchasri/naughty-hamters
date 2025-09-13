using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HighscoreTable : MonoBehaviour
{
    private Transform entryContainer;
    private Transform entryTemplate;
    private List<HighscoreEntry> highscoreEntryList;
    private List<Transform> highscoreEntryTranformList;

    private void Awake()
    {
        entryContainer = transform.Find("highscoreEntryContainer");
        entryTemplate = entryContainer.Find("highscoreEntryTemplate");
        // hide the default template
        entryTemplate.gameObject.SetActive(false);

        highscoreEntryList = new List<HighscoreEntry>()
        {
            new HighscoreEntry{ score = 240840, name = "Boof" },
            new HighscoreEntry{ score = 183811, name = "Baaf" },
            new HighscoreEntry{ score = 94320, name = "Ken" },
            new HighscoreEntry{ score = 234324, name = "Sa" },
            new HighscoreEntry{ score = 324342, name = "Sutisan" },
            new HighscoreEntry{ score = 432459, name = "Wanitcha" },
            new HighscoreEntry{ score = 565473, name = "Yoo" },
            new HighscoreEntry{ score = 123049, name = "Bird" },
        };

        //string jsonString = PlayerPrefs.GetString("highscoreJson");
        //Highscores highscores = JsonUtility.FromJson<Highscores>(jsonString);

        // Sort entry list by Score
        for (int i = 0; i < highscoreEntryList.Count; i++)
        {
            for (int j = i + 1; j < highscoreEntryList.Count; j++)
            {
                if (highscoreEntryList[j].score > highscoreEntryList[i].score)
                {
                    // Swap
                    HighscoreEntry tmp = highscoreEntryList[i];
                    highscoreEntryList[i] = highscoreEntryList[j];
                    highscoreEntryList[j] = tmp;
                }
            }
        } 
        highscoreEntryTranformList = new List<Transform>();
        foreach (HighscoreEntry highscoreEntry in highscoreEntryList)
        {
            CreateHighscoreEntryTransform(highscoreEntry, entryContainer, highscoreEntryTranformList);
        }

        Highscores highscores = new Highscores { highscoreEntryList = highscoreEntryList };
        string json = JsonUtility.ToJson(highscores);
        PlayerPrefs.SetString("highscoreJson", json);
        PlayerPrefs.Save();
        Debug.Log(PlayerPrefs.GetString("highscoreJson"));

        //// the position of the text in the highscore table
        //float templateHeight = 10f;
        //for (int i = 0; i < 10; i++)
        //{
        //    Transform entryTransform = Instantiate(entryTemplate, entryContainer);
        //    RectTransform entryRectTransform = entryTransform.GetComponent<RectTransform>();
        //    entryRectTransform.anchoredPosition = new Vector2(0, -templateHeight * i);
        //    entryTransform.gameObject.SetActive(true);

        //    int rank = i + 1;
        //    string rankString;
        //    switch (rank)
        //    {
        //        default:
        //            rankString = rank + "TH"; break;

        //        case 1: rankString = "1ST"; break;
        //        case 2: rankString = "2ND"; break;
        //        case 3: rankString = "3RD"; break;
        //    }

        //    entryTransform.Find("posText").GetComponent<Text>().text = rankString;

        //    int score = Random.Range(0, 10000);

        //    entryTransform.Find("scoreText").GetComponent<Text>().text = score.ToString();

        //    string name = "AAA";
        //    entryTransform.Find("nameText").GetComponent<Text>().text = name;
        //}
    }

    private void CreateHighscoreEntryTransform(HighscoreEntry highscoreEntry, Transform container, List<Transform> transformList)
    {
        float templateHeight = 10f;
        Transform entryTransform = Instantiate(entryTemplate, container);
        RectTransform entryRectTransform = entryTransform.GetComponent<RectTransform>();
        entryRectTransform.anchoredPosition = new Vector2(0, -templateHeight * transformList.Count);
        entryTransform.gameObject.SetActive(true);

        int rank = transformList.Count + 1;
        string rankString;
        switch (rank)
        {
            default:
                rankString = rank + "TH"; break;

            case 1: rankString = "1ST"; break;
            case 2: rankString = "2ND"; break;
            case 3: rankString = "3RD"; break;
        }

        entryTransform.Find("posText").GetComponent<Text>().text = rankString;

        int score = highscoreEntry.score;

        entryTransform.Find("scoreText").GetComponent<Text>().text = score.ToString();

        string name = highscoreEntry.name;
        entryTransform.Find("nameText").GetComponent<Text>().text = name;

        transformList.Add(entryTransform);
    }

    //private void AddHighscoreEntry(int score, string name) { 
    //}

    private class Highscores
    {
        public List<HighscoreEntry> highscoreEntryList;

    }

    // Represents a single High score entry
    [System.Serializable]
    private class HighscoreEntry
    {
        public int score;
        public string name;
    }
}
