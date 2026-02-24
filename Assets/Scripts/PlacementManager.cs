using UnityEngine;
using TMPro;

public class PlacementManager : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField] private GameObject ghostTowerPrefab; // The green/transparent tower model
    [SerializeField] private GameObject realTowerPrefab;    // The actual tower to instantiate
    [SerializeField] private Transform[] placementSpots;    
    [SerializeField] private LayerMask placementLayer;      // Layer for the raycasting intersection    
    

    [Header("State")]
    private GameObject currentGhostInstance; // holds a single ghost instance
    private Transform selectedSpotTransform; // Stores the Transform of the currently selected spot
    private bool isPlacing = true; 

    [Header("UI Feedback (Give reference to some text on HUD)")]
    [SerializeField] private TMP_Text messageText;

    void Start()
    {
        // Pause the game and display message
        Time.timeScale = 0f;
        if (messageText) messageText.text = "SELECT YOUR TOWER LOCATION";       
    }

    void Update()
    {
        if (isPlacing)
        {
            HandlePlacementInput();
        }
    }

    // --- PLACEMENT LOGIC ---

    private void HandlePlacementInput()
    {
        // Raycast from the camera through the mouse position
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 100f, placementLayer)) // if ray hit's our board within 100 units
        {
            // Take hit point and calculate the closest premade spawning point
            Transform closestSpotTransform = FindClosestPlacementSpot(hit.point);

            // Check if we are hovering over a *new* spot
            if (closestSpotTransform != null && closestSpotTransform != selectedSpotTransform)
            {
                // Update the state to the new closest spot
                selectedSpotTransform = closestSpotTransform;

                // Teleport the Ghost Model to the exact center of the closest spot
                Vector3 placePosition = selectedSpotTransform.position;
                ShowGhost(placePosition); // This acts as the highlight
            }
            // on selection -> place tower.
            if (Input.GetMouseButtonDown(0) && selectedSpotTransform != null)
            {
                FinalizePlacement(selectedSpotTransform.position);
            }
        }
        else
        {
            // If the ray hits nothing:
            if (selectedSpotTransform != null)
            {
                // Hide the ghost (removes the highlight)
                HideGhost();
                selectedSpotTransform = null;
            }
        }
    }

    /// <summary>
    /// Casts ray to the board and calculates the shortest distance to the pre-defined starting positions
    /// </summary>
    private Transform FindClosestPlacementSpot(Vector3 hitPoint)
    {
        Transform closest = null;
        float minDistance = float.MaxValue;

        foreach (Transform spot in placementSpots)
        {
            float distance = Vector3.Distance(spot.position, hitPoint);            
            if (distance < minDistance)
            {
                minDistance = distance;
                closest = spot;
            }
        }

        return closest;
    }

    // --- VISUAL FEEDBACK (GHOST MODEL) ---

    private void ShowGhost(Vector3 position)
    {
        if (currentGhostInstance == null)
        {
            // Instantiate the ghost if it doesn't exist            
            currentGhostInstance = Instantiate(ghostTowerPrefab, position, ghostTowerPrefab.transform.rotation);
        }
        else
        {
            // Move the existing ghost instance
            currentGhostInstance.transform.position = position;            
        }
    }

    private void HideGhost()
    {
        if (currentGhostInstance != null)
        {
            Destroy(currentGhostInstance);
            currentGhostInstance = null;
        }
    }

    private void FinalizePlacement(Vector3 finalPosition)
    {
        // Destroy Ghost
        HideGhost();

        // Instantiate real player tower
        Instantiate(realTowerPrefab, finalPosition, realTowerPrefab.transform.rotation);

        // cleanup the scene
        foreach (Transform spot in placementSpots)
        {
            Destroy(spot.gameObject);
        }
        
        isPlacing = false;
        Time.timeScale = 1f; // Unpause 
        if (messageText) messageText.text = "DEFEND YOUR BASE!";
        this.enabled = false; // disable update().
    }
}