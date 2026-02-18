using UnityEngine;
using TMPro;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class WordLengthVisualizer : MonoBehaviour
{
    public inputManager _InputManager;
    public GameObject lvlCompletPanel;
    public string inputText;
    public string inputWord = ""; // Stores the current input word
    public TMP_Text textDisplay, chapterTitle, firstStoredWord; // Stores the first word for Hints
    public int allWordsCount, lvl, chapter, totalChapters, X;
    private HashSet<string> revealedWords = new HashSet<string>(); // Stores revealed words
    private List<string> orderedWords = new List<string>(); // Maintains unique words in order for hints
    private List<string> allWords = new List<string>();
    private string lastRevealedWord = ""; // Stores the most recently revealed word

    void Start()
    {
        inputText = Lang.Fields["story" + lvl + chapter]; // Assign text from Lang.Fields
        chapterTitle.text = Lang.Fields["chapter" + lvl + chapter];
        ExtractAllWords(); // Populate allWords and orderedWords
        UpdateText();
    }

    public void CheckWord()
    {
        inputWord = _InputManager.inputText.text; // Get word from input manager
        string lowerInputWord = inputWord.ToLower(); // Convert to lowercase for consistency

        // Check if the word exists in our story and hasn't been revealed yet
        if (!string.IsNullOrWhiteSpace(lowerInputWord) && !revealedWords.Contains(lowerInputWord) && allWords.Contains(lowerInputWord))
        {
            revealedWords.Add(lowerInputWord); // Mark as revealed
            orderedWords.Remove(lowerInputWord); // Remove from ordered list
            lastRevealedWord = lowerInputWord; // Track the last revealed word
            UpdateText(); // Update displayed text
            firstStoredWord.text = "";
            _InputManager.RemoveWord();
        }

        // Check if all words are revealed
        if (IsStoryComplete())
        {
            LevelCompleted();
        }

        _InputManager.ClearInput(); // Clear input field
    }

    public bool IsStoryComplete()
    {
        return revealedWords.Count == allWordsCount;
    }

    void ExtractAllWords()
    {
        orderedWords.Clear(); // Ensure fresh list
        revealedWords.Clear();
        lastRevealedWord = ""; // Reset last revealed word
        foreach (Match match in Regex.Matches(inputText, @"\b\w+\b"))
        {
            string word = match.Value.ToLower();
            if (!orderedWords.Contains(word)) // Only add if it's not already in the list
            {
                orderedWords.Add(word); // Store in List (to maintain order without duplicates)
            }
        }
        allWords = orderedWords;
        allWordsCount = allWords.Count;
    }

    void UpdateText()
    {
        textDisplay.text = Regex.Replace(inputText, @"\b\w+\b", match =>
        {
            string lowerWord = match.Value.ToLower();
            if (revealedWords.Contains(lowerWord))
            {
                if (lowerWord == lastRevealedWord)
                {
                    return $"<color=#FF0000>{match.Value}</color>"; // The newest word is red
                }
                return match.Value; // Other revealed words are black
            }
            return "<color=#FFFFFF><mspace=" + 20 + ">" + new string('\u25A1', match.Length) + "</mspace></color>"; // Hide other words
        });
    }

    public void showHint()
    {
        firstStoredWord.text = GetFirstWord();
    }

    public string GetFirstWord()
    {
        if (orderedWords.Count > 0)
            return orderedWords[0]; // Always returns the first unique word in original order
        return null;
    }

    void LevelCompleted()
    {
        lvlCompletPanel.SetActive(true);
    }

    public void NextChapter()
    {
        chapter++;
        if (chapter > totalChapters)
        {
            lvl++;
            chapter = 0;
        }
        Start();
        _InputManager.Start();
    }

    public void reloadScene()
    {
        SceneManager.LoadScene("PlayTxt");
    }

    public void restetProgress()
    {
        PlayerPrefs.DeleteAll();
    }
}
