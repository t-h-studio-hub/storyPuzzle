
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;

public class inputManager : MonoBehaviour
{
    //public static inputManager Instance;

    public WordLengthVisualizer _WordLengthVisualizer;
    public TMP_Text inputText,debugTxt;  // The text UI where letters appear
    [SerializeField] string currentInput = "";
    private GameObject newButton;
    public GameObject buttonPrefab; // Button prefab
    public Transform buttonParent; // Parent object for buttons
    public int lvl,chapter;
    //public List<string> lettersUsed = new List<string>();
    //-------------------------------------------------------------------
    private HashSet<string> outwordsHash = new HashSet<string>();
    public string outerLetters,outLtr,allLetters, outerWords;
    //-------------------------------------------------------------------
    [SerializeField]string order;
    private Dictionary<string, int> wordCounts = new Dictionary<string, int>();  // Word count dictionary
    private Dictionary<char, int> letterCounts = new Dictionary<char, int>(); // Letter count dictionary
    [SerializeField] private List<KeyValuePair<char, int>> orderedLetterCounts = new List<KeyValuePair<char, int>>(); // Ordered letter counts
    [SerializeField] string fullStory;
    //[SerializeField] private List<int> curentLtrCount = new List<int>();
    //------------------------------------------------------------------------

    public string[][] keys = new string[][]
    {
        new string[] { "Q","W","E","R","T","Y","U","I","O","P","A","S","D","F","G","H","J","K","L","Z","X","C","V","B","N","M"},
        new string[] { "S", "T", "O", "R", "Y", "P", "A", "L", "N", "D", "G", "M", "I", "E", "H" },
        new string[] { "B", "R", "I", "D", "G", "E", "L", "A", "K", "T", "N", "O", "S", "M" },
        new string[] { "S", "T", "R", "A", "P", "I", "N", "O", "M" },
        //new string[] { "c", "a", "t", "h", "i", "s", "o", "m", "n","r","d","e"}
        new string[] { "r","e","d","f","o","x","j","u","m","p","s","h","i","l","a","c","t", "n", "g", "k", "w", "y", "b" },
        new string[] { "S", "T", "O", "R", "Y", "P", "A", "L", "N", "D", "G", "M", "I", "E", "H" }
        // Add more letter sets as needed
    };

    
    public void Start()
    {
        order = "";
        lvl = _WordLengthVisualizer.lvl;// PlayerPrefs.GetInt("lvl");
        chapter = _WordLengthVisualizer.chapter;// PlayerPrefs.GetInt("chapter");
        fullStory = Lang.Fields["story"+lvl+chapter]; // Load hidden story

        for (int i = 0; i < keys[lvl].Length; i++)
        {
            order += keys[lvl][i].ToLower();
        }
        CountWords(fullStory);
        CountLetters(fullStory);
        //---------------------------------------------------------------
        GenerateButtons();
        //updateBtnTxt();
    }
    public void GenerateButtons()
    {
        for (int i = 0; i < keys[lvl].Length; i++)
        {
            string letter = keys[lvl][i];
            newButton = buttonParent.GetChild(i).gameObject;
            newButton.name = letter.ToLower();
            // Get both TMP_Text elements from the button
            TMP_Text[] texts = newButton.GetComponentsInChildren<TMP_Text>();
            texts[0].text = letter.ToUpper();
            char ltr = char.ToLower(letter[0]);  // convert the string to a char so i can check for it in the dictionary
            if (letterCounts.ContainsKey(ltr))
            {
                newButton.GetComponent<Button>().interactable = true;
                texts[1].text = letterCounts[ltr].ToString();
            }
            else newButton.GetComponent<Button>().interactable = false;

            //newButton.GetComponent<Button>().onClick.AddListener(() => AddLetter(letter)); // Assign click event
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
                Debug.Log("word have the letter: "+letter);
                if (letterCounts.ContainsKey(letter))
                {
                    letterCounts[letter] -= count;
                    TMP_Text[] text = buttonParent.Find(letter.ToString()).GetComponentsInChildren<TMP_Text>();
                    if(letterCounts[letter] == 0)
                    {
                        text[1].text = "";
                        buttonParent.Find(letter.ToString()).GetComponent<Button>().interactable = false;
                    }
                    else text[1].text = letterCounts[letter].ToString();
                }
            }
        }
        else
        {
            Debug.Log($"The word '{currentInput}' was not found or has already been removed.");
        }
    }
    //-----------------------------------------------------------------------------------------
    public void reloadScene()
    {
        SceneManager.LoadScene("PlayTxt");
    }
    
     public void showDictionaryContent(int id)
     {
         debugTxt.text = "";
         if (id == 0)
         {
             foreach (var letter in letterCounts)
             {
                 allLetters += letter.Key + ",";
                 debugTxt.text += letter.Key + " x " + letter.Value + "\n";
                 if (!order.Contains(letter.Key))
                 {
                     outerLetters += letter.Key + ",";
                     outLtr += letter.Key;
                 }
             }
         }
         else
         {
             outwordsHash.Clear();
             foreach (var word in wordCounts)
             {
                 debugTxt.text += word.Key + " x " + word.Value + "\n";
                 foreach (char letr in word.Key)
                 {
                     if (outLtr.Contains(letr))
                     {
                         outwordsHash.Add(word.Key);
                     }
                 }
             }
             outerWords = string.Join(", ", outwordsHash);
         }
     }
}
