using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>
/// A simple, robust CSV reader that handles quoted strings and standard line endings.
/// </summary>
public static class CSVReader
{
    public static Dictionary<string, string> ReadTextData(string filename)
    {
        Dictionary<string, string> data = new Dictionary<string, string>();
        string path = Path.Combine(Application.streamingAssetsPath, filename);

        if (!File.Exists(path))
        {
            Debug.LogError($"CSV file not found at: {path}");
            return data;
        }

        try
        {
            string rawContent = File.ReadAllText(path);
            List<string> lines = ParseCSVLines(rawContent);

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                List<string> columns = ParseCSVColumns(line);
                if (columns.Count >= 2)
                {
                    string id = columns[0].Trim();
                    string text = columns[1]; // Value is already unquoted by ParseCSVColumns
                    data[id] = text;
                }
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error reading CSV: {e.Message}");
        }

        return data;
    }

    private static List<string> ParseCSVLines(string content)
    {
        List<string> lines = new List<string>();
        bool inQuotes = false;
        int start = 0;

        for (int i = 0; i < content.Length; i++)
        {
            if (content[i] == '\"') inQuotes = !inQuotes;
            else if (!inQuotes && (content[i] == '\n' || content[i] == '\r'))
            {
                if (i > start) lines.Add(content.Substring(start, i - start));
                start = i + 1;
                // Handle CRLF
                if (i + 1 < content.Length && content[i] == '\r' && content[i + 1] == '\n') 
                {
                    i++;
                    start++;
                }
            }
        }

        if (content.Length > start) lines.Add(content.Substring(start));
        return lines;
    }

    private static List<string> ParseCSVColumns(string line)
    {
        List<string> columns = new List<string>();
        bool inQuotes = false;
        string current = "";

        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];
            if (c == '\"')
            {
                if (inQuotes && i + 1 < line.Length && line[i + 1] == '\"')
                {
                    current += '\"'; // Escaped quote
                    i++;
                }
                else
                {
                    inQuotes = !inQuotes;
                }
            }
            else if (c == ',' && !inQuotes)
            {
                columns.Add(current);
                current = "";
            }
            else
            {
                current += c;
            }
        }
        columns.Add(current);
        return columns;
    }
}
