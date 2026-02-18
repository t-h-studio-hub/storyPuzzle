using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class TextDataExtractor : MonoBehaviour
{
    private string filePath;
    private Dictionary<string, List<int>> arrays = new Dictionary<string, List<int>>();

    [SerializeField] private string arrayToShow; // Set this in the Inspector

    public int[] selectedArray; // Make this public to use its values elsewhere

    void Start()
    {
        // Set file path to StreamingAssets folder
        filePath = Path.Combine(Application.streamingAssetsPath, "data.txt");

        // Read and parse text data
        if (File.Exists(filePath))
        {
            string[] lines = File.ReadAllLines(filePath);

            foreach (string line in lines)
            {
                string[] parts = line.Split(':');
                if (parts.Length == 2)
                {
                    string name = parts[0].Trim();
                    List<int> values = new List<int>();

                    string[] valueStrings = parts[1].Split(',');
                    foreach (string valueString in valueStrings)
                    {
                        if (int.TryParse(valueString.Trim(), out int value))
                        {
                            values.Add(value);
                        }
                    }

                    arrays[name] = values;
                }
            }

            // Show only the specified array and assign to selectedArray
            if (arrays.ContainsKey(arrayToShow))
            {
                selectedArray = arrays[arrayToShow].ToArray(); // Convert List<int> to int[]
                Debug.Log($"Array '{arrayToShow}' loaded with {selectedArray.Length} elements.");
            }
            else
            {
                Debug.LogError("Array not found: " + arrayToShow);
            }
        }
        else
        {
            Debug.LogError("Text file not found at path: " + filePath);
        }
    }
}
