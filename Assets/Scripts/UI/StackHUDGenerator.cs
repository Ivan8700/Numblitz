using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StackHudGenerator : MonoBehaviour
{
    [Header("Configuration")]
    public GameObject numberBoxPrefab;
    public Transform containerParent;

    // List to hold the instantiated UI objects
    private List<GameObject> activeHudItems = new List<GameObject>();

    // List to hold references to the TMP_Text components for fast updating
    private List<TMP_Text> activeTexts = new List<TMP_Text>();

    public void AddNumberBox(int number, int pos)
    {
        if (GameManager.Instance == null) return;

        if (numberBoxPrefab == null || containerParent == null)
        {
            Debug.LogError("Number Box Prefab or Container Parent is not assigned in the Inspector.");
            return;
        }
        // Create a numberbox and get its image and text
        GameObject newBoxObject = Instantiate(numberBoxPrefab, containerParent);
        Image boxImage = newBoxObject.GetComponent<Image>();
        TMP_Text boxText = newBoxObject.GetComponentInChildren<TMP_Text>();
        // Track the texts of the active Stack HUD.
        activeHudItems.Insert(pos, newBoxObject);
        activeTexts.Insert(pos, boxText);


        float glow, alpha;
        if (boxText != null)
        {
            if(number !=-1)
                boxText.text = number.ToString();
            else
            {
                boxText.text = "*";
            }

            if (pos == 0) // top most projectile, will glow
            {
                glow = 0.3f;
                alpha = 1.0f;

                //boxText.fontSharedMaterial.SetFloat(ShaderUtilities.ID_GlowOuter, 0.3f);
                //Color chosenColor = boxImage.color; // Get the color from the Inspector/Prefab
                //chosenColor.a = 1.0f;               // Set Alpha to 1.0 (255)
                //boxImage.color = chosenColor;
            }
            else // All other projectiles which are dimmer
            {
                glow = 0.1f;
                alpha = 0.42f;

                //boxText.fontSharedMaterial.SetFloat(ShaderUtilities.ID_GlowOuter, 0.1f);
                //Color dimColor = boxImage.color;
                //dimColor.a = 0.42f;
                //boxImage.color = dimColor;
            }
            ModifyGlowOfNumberBoxAtIndex(pos, alpha, glow);
        }
    }
    public void SetNumberBoxToTop(int index)
    {
        activeHudItems[index].transform.SetAsFirstSibling();
    }

    public void ModifyGlowOfNumberBoxAtIndex(int index, float alpha, float glow)
    {
        if (index < 0 || index >= activeHudItems.Count)
        {
            Debug.LogWarning($"Cannot destroy item: Index {index} is out of bounds (Size: {activeHudItems.Count}).");
            return;
        }
        GameObject targetObject = activeHudItems[index];
        Image targetImage = targetObject.GetComponent<Image>();
        TMP_Text targetText = targetObject.GetComponentInChildren<TMP_Text>();
        targetText.fontSharedMaterial.SetFloat(ShaderUtilities.ID_GlowOuter, glow);
        Color chosenColor = targetImage.color;
        chosenColor.a = alpha;
        targetImage.color = chosenColor;
    }

    public void UpdateHUD(int generated_number)
    {
        int size = activeHudItems.Count;
        if (size == 0) return;

        for (int i = 0; i < size - 1; i++)
        {
            // Update the text of the current item (i) with the text of the item above it (i + 1)
            activeTexts[i].text = activeTexts[i + 1].text;
        }
        activeTexts[size - 1].text = generated_number.ToString();
    }

    public void DestroyNumberBoxAtIndex(int index)
    {
        if (index < 0 || index >= activeHudItems.Count)
        {
            Debug.LogWarning($"Cannot destroy item: Index {index} is out of bounds (Size: {activeHudItems.Count}).");
            return;
        }
        GameObject itemToDestroy = activeHudItems[index];
        activeHudItems.RemoveAt(index);
        activeTexts.RemoveAt(index);
        Destroy(itemToDestroy);
    }

    public void ChangeTextForNumberBox(int index,string s)
    {
        if (index < 0 || index >= activeHudItems.Count)
        {
            Debug.Log("Error, index is out of range");
            return;
        }
        activeTexts[index].text = s;
    }

    public string GetTextAtNumberBoxIndex(int index)
    {
        if (index < 0 || index >= activeHudItems.Count)
        {
            Debug.Log("Error, index is out of range");            
        }
        return activeTexts[index].text;
    }

    // Clearing of active number boxes to avoid stack doubling on level restart
    public void ClearAllNumberBoxes()
    {
        foreach (GameObject item in activeHudItems)
        {
            if (item != null)
            {
                Destroy(item);
            }
        }
        
        activeHudItems.Clear();
        activeTexts.Clear();
    }
}