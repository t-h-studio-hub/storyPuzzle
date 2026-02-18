using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Linq;

public class StoryPuzzleManager : MonoBehaviour
{
    [Header("UI References")]
    public WordLengthVisualizer _WordLengthVisualizer;
    public TMP_Text inputText;  // The text UI where letters appear
    [SerializeField] string currentInput = "";
    private GameObject newButton;
    public GameObject buttonPrefab; // Button prefab
    public Transform buttonParent; // Parent object for buttons
    public int lvl,chapter;
    //-------------------------------------------------------------------
    [SerializeField]string order;
    private Dictionary<string, int> wordCounts = new Dictionary<string, int>();  // Word count dictionary
    private Dictionary<char, int> letterCounts = new Dictionary<char, int>(); // Letter count dictionary
    [SerializeField] private List<KeyValuePair<char, int>> orderedLetterCounts = new List<KeyValuePair<char, int>>(); // Ordered letter counts
    private string fullStory;
    [SerializeField] private List<int> curentLtrCount = new List<int>();
    //------------------------------------------------------------------------

    [Header("Letter Data")]
    public string[][] keys = new string[][]
    {
        new string[] { "S", "T", "O", "R", "Y", "P", "A", "L", "N", "D", "G", "M", "I", "E", "H" },
        new string[] { "d", "e", "h", "i", "l", "n", "o", "r", "s", "t", "w", "y", "a", "f", "g", "p", "k", "m", "c", "u", "b" }
        // Add more letter sets as needed
    };


    public void Start()
    {
        lvl = _WordLengthVisualizer.lvl;
        chapter = _WordLengthVisualizer.chapter;
        fullStory = Lang.Fields["story"+lvl+chapter]; // Load hidden story

        for (int i = 0; i < keys[lvl].Length; i++)
        {
            order += keys[lvl][i].ToLower();
        }
        CountWords(fullStory);
        CountLetters(fullStory);
        updateBtnTxt();
        //---------------------------------------------------------------
        GenerateButtons();
    }

    void GenerateButtons()
    {
        int i = 0;
        for (i = 0; i < keys[lvl].Length; i++)
        {
            string letter = keys[lvl][i];
            if(buttonParent.childCount == i)
            {
                 newButton = Instantiate(buttonPrefab, buttonParent); // Create button
            }
            newButton.name = letter.ToLower();

            // Get both TMP_Text elements from the button
            TMP_Text[] texts = newButton.GetComponentsInChildren<TMP_Text>();
            if (texts.Length >= 2)
            {
                texts[0].text = letter; // First text element → Letter
                texts[1].text = curentLtrCount[i].ToString();
            }
            newButton.GetComponent<Button>().onClick.AddListener(() => AddLetter(letter)); // Assign click event
        }
        if(buttonParent.childCount > i)
        {
            for (int a = i+1; a < buttonParent.childCount; a++)
            {
                Destroy(buttonParent.GetChild(a));
            }
        }

    }
    public void AddLetter(string letter)
    {
        currentInput += letter;
        inputText.text = currentInput;
    }
    public void RemoveLetter()
    {
        if (currentInput.Length > 0)
        {
            currentInput = currentInput.Remove(currentInput.Length - 1);
            inputText.text = currentInput;
        }
    }
    public void ClearInput()
    {
        currentInput = "";
        inputText.text = "";
    }
    //-----------------------------------------------------------------------------------------
    void CountWords(string text)
    {
        wordCounts.Clear();
        foreach (Match match in Regex.Matches(text.ToLower(), @"\b\w+\b")) // Extract words
        {
            string word = match.Value;
            if (wordCounts.ContainsKey(word))
                wordCounts[word]++;
            else
                wordCounts[word] = 1;
        }
    }
    void CountLetters(string text)
    {
        orderedLetterCounts.Clear();
        letterCounts.Clear();
        Dictionary<char, int> tempCounts = new Dictionary<char, int>();
        foreach (char letter in text.ToLower()) // Convert to lowercase
        {
            if (char.IsLetter(letter)) // Ignore spaces and symbols
            {
                if (tempCounts.ContainsKey(letter))
                    tempCounts[letter]++;
                else
                    tempCounts[letter] = 1;
            }
        }
        // Store in a list with a custom order
        orderedLetterCounts = tempCounts.OrderBy(kvp => CustomLetterOrder(kvp.Key)).ToList();
        foreach (var item in orderedLetterCounts)
        {
            letterCounts.Add(item.Key, item.Value);
        }
    }
    // Define a custom order function
    int CustomLetterOrder(char letter)
    {
        return order.IndexOf(letter);
    }
    public void RemoveWord()
    {
        string lowerWord = currentInput.ToLower(); // Convert to lowercase
        if (wordCounts.TryGetValue(lowerWord, out int count) && count > 0)
        {
            // Reset word count from wordCounts
            wordCounts[lowerWord] -= count;
            // Decrease letter counts
            foreach (char letter in lowerWord)
            {
                if (letterCounts.ContainsKey(letter))
                {
                    letterCounts[letter] -= count;
                    TMP_Text[] text = buttonParent.Find(letter.ToString()).GetComponentsInChildren<TMP_Text>();
                    text[1].text = letterCounts[letter].ToString();
                }
            }
        }
        else
        {
            Debug.Log($"The word '{currentInput}' was not found or has already been removed.");
        }
    }
    public void updateBtnTxt()
    {
        curentLtrCount.Clear();
        foreach (var letter in letterCounts)
        {
            curentLtrCount.Add(letter.Value);
        }
    }
    //-----------------------------------------------------------------------------------------
    public void reloadScene()
    {
        SceneManager.LoadScene("PlayTxt");
    }
}