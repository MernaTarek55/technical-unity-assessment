using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Manages the layout and focus of the boxes in Phase 1.
/// </summary>
public class BoxManager : MonoBehaviour
{
    [Header("Box References")]
    [SerializeField] private BoxController redBox;    
    [SerializeField] private BoxController greenBox;  
    [SerializeField] private BoxController blueBox;   
    [SerializeField] private BoxController yellowBox; 

    [Header("Layout Settings")]
    [SerializeField] private float smallSize = 100f;
    [SerializeField] private float largeSize = 300f;
    [SerializeField] private float defaultSize = 200f;
    [SerializeField] private Vector2 gridOffset = new Vector2(-200f, 200f);

    private Dictionary<string, string> textData;
    private BoxController currentFocusedBox = null;

    void Start()
    {
        LoadTextData();
        UpdateLayout(null);
    }

    private void LoadTextData()
    {
        textData = CSVReader.ReadTextData("TextData.csv");
        
        if (textData != null)
        {
            BoxController[] boxes = { redBox, greenBox, blueBox, yellowBox };
            foreach (var box in boxes)
            {
                if (box != null)
                {
                    string key = box.GetBoxType().ToString();
                    if (textData.ContainsKey(key))
                    {
                        box.SetText(textData[key]);
                    }
                }
            }
        }
    }

    void Update()
    {
        HandleInput();
    }

    private void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.R)) ToggleFocus(redBox);
        else if (Input.GetKeyDown(KeyCode.G)) ToggleFocus(greenBox);
        else if (Input.GetKeyDown(KeyCode.B)) ToggleFocus(blueBox);
        else if (Input.GetKeyDown(KeyCode.Y)) ToggleFocus(yellowBox);
    }

    private void ToggleFocus(BoxController target)
    {
        currentFocusedBox = (currentFocusedBox == target) ? null : target;
        UpdateLayout(currentFocusedBox);
    }

    private void UpdateLayout(BoxController focused)
    {
        // Calculate the sizes for the two columns (w) and two rows (h)
        float w0 = defaultSize, w1 = defaultSize;
        float h0 = defaultSize, h1 = defaultSize;

        if (focused != null)
        {
            // Grid positions: Red(0,0), Green(1,0), Blue(0,1), Yellow(1,1)
            int focusedX = (focused == greenBox || focused == yellowBox) ? 1 : 0;
            int focusedY = (focused == blueBox || focused == yellowBox) ? 1 : 0;

            w0 = (focusedX == 0) ? largeSize : smallSize;
            w1 = (focusedX == 1) ? largeSize : smallSize;
            
            h0 = (focusedY == 0) ? largeSize : smallSize;
            h1 = (focusedY == 1) ? largeSize : smallSize;
        }

        // Positions are calculated relative to the top-left grid offset
        PositionBox(redBox, w0, h0, 0, 0, w0, h0);
        PositionBox(greenBox, w1, h0, 1, 0, w0, h0);
        PositionBox(blueBox, w0, h1, 0, 1, w0, h0);
        PositionBox(yellowBox, w1, h1, 1, 1, w0, h0);
    }

    private void PositionBox(BoxController box, float width, float height, int gridX, int gridY, float w0, float h0)
    {
        if (box == null) return;

        // X position: Offset + combined width of previous columns + half of current width
        float posX = gridOffset.x + (gridX == 0 ? 0 : w0) + width / 2f;
        
        // Y position: Offset - combined height of previous rows - half of current height
        float posY = gridOffset.y - (gridY == 0 ? 0 : h0) - height / 2f;

        box.SetTarget(new Vector2(width, height), new Vector2(posX, posY));
    }
}
