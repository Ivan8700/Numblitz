using UnityEngine;
using System.Collections.Generic;

public class ProjectileGenerator
{    
    /// <summary>
    /// For each number of enemy in a level, it will assign the weight function
    /// W(i) = 1 + (Total numbers generated till now - last time (i) was generated)^2
    /// if the weight is too big it will cap it.
    /// </summary>    

    // The pool of numbers available for projectile generation
    private List<int> availableNumbers = new List<int>();

    // Caps the maximal weights (e.g number was not generated or was generated long ago)
    private const int MAX_WEIGHT_CAP = 50;

    // Key: Projectile Number | Value: Index when the number was last generated.
    private Dictionary<int, int> lastGeneratedIndex = new Dictionary<int, int>();

    // Total count of projectiles generated so far. Used to calculate 'distance'.
    private int totalProjectilesCount = 0;

    // Creates the available numbers that can be generated
    public ProjectileGenerator(int minNum, int maxNum)
    {        
        availableNumbers.Clear();
        for (int i = minNum; i <= maxNum; i++)
        {
            availableNumbers.Add(i); // add all numbers that can ge spawned to list.
        }
        InitializeWeightTracking();
    }

    public void RegisterNumberGenerated(int number)
    {
        totalProjectilesCount++;
        lastGeneratedIndex[number] = totalProjectilesCount;        
    }

    private void InitializeWeightTracking()
    {
        lastGeneratedIndex.Clear();
        totalProjectilesCount = 0;

        // Initialize every number's last index to 0.
        // This gives all numbers starting weight of 1.
        foreach (int num in availableNumbers)
        {
            lastGeneratedIndex.Add(num, 0);
        }
    }

    private int CalculateWeight(int number)
    {
        // Calculate Distance: how many generations ago this number was used.
        lastGeneratedIndex.TryGetValue(number, out int lastIndex);
        int distance = totalProjectilesCount - lastIndex;

        // Quadratic Weighting: 1 + D^2
        int weight = 1 + (distance * distance);

        // Apply Max Cap to prevent one number from dominating the lottery.
        return Mathf.Min(weight, MAX_WEIGHT_CAP);
    }


    public int GenerateNext()
    {
        int n = availableNumbers.Count;

        // ----------- building weights and sums -------------
        List<int> weights = new List<int>(n);
        List<int> cumulative = new List<int>(n);

        int totalWeight = 0;
        for (int i = 0; i < n; i++)
        {
            int num = availableNumbers[i];
            int w = CalculateWeight(num);
            weights.Add(w);

            totalWeight += w;
            cumulative.Add(totalWeight);
        }

        // Pick a random value in [0, totalWeight)
        int pick = Random.Range(0, totalWeight);

        // Binary search: find the smallest index i with cumulative[i] > pick
        int low = 0;
        int high = n - 1;
        while (low < high)
        {
            int mid = low + (high - low) / 2;
            if (pick < cumulative[mid])
            {
                high = mid;
            }
            else
            {
                low = mid + 1;
            }
        }
        int idx = low;

        // Safety check
        if (idx < 0) idx = 0;
        if (idx >= n) idx = n - 1;

        int selectedNumber = availableNumbers[idx];

        // Update generation counters and last index
        RegisterNumberGenerated(selectedNumber);

        return selectedNumber;
    }

}
