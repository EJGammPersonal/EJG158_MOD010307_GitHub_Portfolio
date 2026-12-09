using UnityEngine;
using TMPro;

public class HighscoresScript : MonoBehaviour
{
    public int HighscoreRC;
    public int HighscoreClaw;
    public int HighscoreSlot;
    public int HighscoreRussian;
    public int RussianStreak;
    public int currentRC;
    public int currentClaw;
    public int currentSlot;
    public int currentRussian;
     [SerializeField] TextMeshProUGUI RCHigh;
     [SerializeField] TextMeshProUGUI ClawHigh;
     [SerializeField] TextMeshProUGUI SlotHigh;
     [SerializeField] TextMeshProUGUI RussianHigh;
     
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void UpdateRC()
        {
        HighscoreRC = PlayerPrefs.GetInt("HighscoreRC", HighscoreRC);

        if (currentRC > HighscoreRC)
        {
            HighscoreRC = currentRC;
            PlayerPrefs.SetInt("HighscoreRC", HighscoreRC);
            PlayerPrefs.Save();
        }

        RCHigh.SetText("RC Highscore: {0}", PlayerPrefs.GetInt("HighscoreRC", HighscoreRC));
        }
    

    public void UpdateClaw()
    {
        HighscoreClaw = PlayerPrefs.GetInt("HighscoreClaw", HighscoreClaw);

        if (currentClaw > HighscoreClaw)
        {
            HighscoreClaw = currentClaw;
            PlayerPrefs.SetInt("HighscoreClaw", HighscoreClaw);
            PlayerPrefs.Save();
        }

        ClawHigh.SetText("Claw Highscore: {0}", PlayerPrefs.GetInt("HighscoreClaw", HighscoreClaw));
    }
    

    public void UpdateSlot()
    {   
        HighscoreSlot = PlayerPrefs.GetInt("HighscoreSlot", HighscoreSlot);

        if (currentSlot > HighscoreSlot)
        {
            HighscoreSlot = currentSlot;
            PlayerPrefs.SetInt("HighscoreSlot", HighscoreSlot);
            PlayerPrefs.Save();
        }

        SlotHigh.SetText("Slots Highscore: {0}", PlayerPrefs.GetInt("HighscoreSlot", HighscoreSlot));
    }

    public void UpdateRussian()
    {
        HighscoreRussian = PlayerPrefs.GetInt("HighscoreRussian", HighscoreRussian);

        if (currentClaw > HighscoreRussian)
        {
            HighscoreRussian = currentRussian;
            PlayerPrefs.SetInt("HighscoreRussian", HighscoreRussian);
            PlayerPrefs.Save();
        }

        RussianHigh.SetText("Russian Highscore: {0}", PlayerPrefs.GetInt("HighscoreRussian", HighscoreRussian));
    }
        
    
    // Update is called once per frame

    public void Update()
    {
        RussianHigh.SetText("Russian Highscore: {0}", PlayerPrefs.GetInt("HighscoreRussian", HighscoreRussian));
        SlotHigh.SetText("Slots Highscore: {0}", PlayerPrefs.GetInt("HighscoreSlot", HighscoreSlot));
        ClawHigh.SetText("Claw Highscore: {0}", PlayerPrefs.GetInt("HighscoreClaw", HighscoreClaw));
        RCHigh.SetText("RC Highscore: {0}", PlayerPrefs.GetInt("HighscoreRC", HighscoreRC));
    }
}
