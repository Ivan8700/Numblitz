using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

public enum GameMode
{
    Exact,      // Projectile must match enemy number exactly
    Efficiency  // Projectile subtracts its value from enemy number
}

public class GameManager : Singleton<GameManager>
{

    [Header("Game Mode")]
    [SerializeField] private GameMode currentGameMode = GameMode.Exact;
    public GameMode CurrentGameMode => currentGameMode;

    [Header("Play Area bounds")]
    [SerializeField] float xBound = 20f;
    [SerializeField] float zBound = 20f;

    [Header("Stack Settings")]
    public int stackSize = 5;
    public int minProjectileNumber = 1;
    public int maxProjectileNumber = 3;

    private ProjectileGenerator projectileGenerator;

    private ProjectileStack projectileStack;
    [Header("HUD")]
    public StackHudGenerator stackHudGenerator;
    [SerializeField] TMP_Text hpSymbolText;

    [Header("Base HP Settings")]
    [SerializeField] int maxBaseHP = 10;
    private int currentBaseHP;

    [Header("Level Settings")]
    private int currentLevel = 1;
    public int CurrentLevel => currentLevel;
    
    public event Action<GameMode> OnGameModeChanged;

    [Header("Abilities properties")]
    [SerializeField] float freezeTime = 2f;
    public bool duplicated = false;
    [SerializeField] AbilitySlotUIReferences[] abilitiesUIImages;
    private Color defaultAbilityUIColor = new Color(77f / 255f, 104f / 255f, 130f / 255f, 1.0f); //RGB to color
    [SerializeField] Color flashErrorColor = Color.red; //properties when the player selects a unavailable ability.
    [SerializeField] float flashDuration = 5f;
    [SerializeField] int strengthAbilityDamageToBoss = 10;

    public bool instaKill = false;
    private bool bossDefeated = false;
    protected override void Awake()
    {
        base.Awake();
        //currentGameMode = GameSettings.SelectedGameMode;
        
        currentBaseHP = maxBaseHP;
        projectileStack = new ProjectileStack(); //later on change location to level start.
        projectileGenerator = new ProjectileGenerator(minProjectileNumber, maxProjectileNumber);
        InitializeStack();

        //Reset the ability ui hud
        for (int i = 0; i < abilitiesUIImages.Length; i++)
        {
            abilitiesUIImages[i].FrameOutline.color = defaultAbilityUIColor;
        }
    }
    private void Update()
    {       
        if (Input.GetKeyDown(KeyCode.I)) //cheat code.
        {
            instaKill = !instaKill; 
        }
        if (bossDefeated && GameObject.FindGameObjectsWithTag("Enemy").Length == 0)
        {
            Debug.Log("Victory");
            Application.Quit();
        }
    }
    private void InitializeStack() //randomizes numbers and inserts to the stack.
    {
        // Clear stack
        projectileStack.Clear();
        if (stackHudGenerator != null)
        {
            stackHudGenerator.ClearAllNumberBoxes();
        }
        
        // Populate stack with new random projectiles
        for (int i = 0; i < stackSize; i++)
        {
            int num = GenerateNewProjectile();
            stackHudGenerator.AddNumberBox(num, i);

        }
    }

    public int GenerateNewProjectile()
    {
        int num = projectileGenerator.GenerateNext();
        projectileStack.Push(num);
        return num;
    }
    public bool HasProjectiles()
    {
        return !projectileStack.IsEmpty;
    }

    public int PopTopProjectile() // pop top projectile
    {
        if (projectileStack.IsEmpty) return -1;
        int val = projectileStack.Pop();

        return val;
    }

    public int GetTopProjectile() // return top most projectile
    {
        if (projectileStack.IsEmpty) return -1;
        return projectileStack.Top();
    }

    public void PushProjectile(int number) //inserts number to last position
    {
        projectileStack.Push(number);
    }

    public void PushRandomProjectile() //test function
    {
        int num = UnityEngine.Random.Range(minProjectileNumber, maxProjectileNumber + 1); //include max
        projectileStack.Push(num); //add to the end
    }

    public void TakeBaseDamage(int damageAmount)
    {
        currentBaseHP -= damageAmount;
        currentBaseHP = Mathf.Max(0, currentBaseHP);

        UpdateBaseHPUI();

        if (currentBaseHP == 0)
        {
            GameOver();
        }
    }

    private void UpdateBaseHPUI()
    {
        int percent = Mathf.RoundToInt(((float)currentBaseHP / maxBaseHP * 100f));

        if (hpSymbolText != null)
        {
            hpSymbolText.text = percent.ToString() + "%";
        }
        if (percent < 25 && hpSymbolText != null)
        {
            hpSymbolText.color = Color.red;
        }
    }

    private void GameOver()
    {
        Debug.Log("Game Over! The Base was destroyed.");
    }
    public bool IsOutOfBounds(Vector3 pos) //check for out of bounds.
    {
        return (Mathf.Abs(pos.x) > xBound || Mathf.Abs(pos.z) > zBound);
    }

    public void OnLevelCompleted()
    {
		ShopUI.Instance.OpenShopUI();
    }

    public void StartNextLevel()
    {
        ShopUI.Instance.CloseShopUI();
        currentLevel++;
        
        // Alternate game mode each level
        GameMode newMode = currentGameMode == GameMode.Exact ? GameMode.Efficiency : GameMode.Exact;
        currentGameMode = newMode;
        GameSettings.SelectedGameMode = newMode;
        OnGameModeChanged?.Invoke(newMode);
        
        float speedMultiplier = 1f + (currentLevel - 1) * 0.33f; // +33% speed per level
        int numberRangeIncrease = 2; // +2 to number range each level
        
        // Debug.Log($"Starting Level {currentLevel}");
        // Debug.Log($"Game Mode: {newMode}");
        // Debug.Log($"Speed Multiplier: {speedMultiplier:F2}x");
        // Debug.Log($"Number Range Increase: +{numberRangeIncrease}");

        // Update number ranges and stack        
        maxProjectileNumber += numberRangeIncrease;
        projectileGenerator = new ProjectileGenerator(minProjectileNumber, maxProjectileNumber);        
        InitializeStack();
        
        EnemyFactory enemyFactory = FindFirstObjectByType<EnemyFactory>();
        if (enemyFactory != null)
        {
            enemyFactory.StartNewLevel(currentLevel, speedMultiplier, numberRangeIncrease);
        }
    }


    //---------------------- Abiltiies zone -----------------------------------------------------
    public Vector3 GetRandomPosition()
    {
        float xCoordinate = UnityEngine.Random.Range(-xBound, xBound);
        float zCoordinate = UnityEngine.Random.Range(-zBound, zBound);
        return new Vector3(xCoordinate, 0, zCoordinate);
    }

    public void GrantAbility(AbilityID abilityID)
    {
        switch (abilityID)
        {
            case AbilityID.Freeze: // Freeze Ability
                // Start the coroutine to handle the timed effect
                StartCoroutine(FreezeAllEnemiesCoroutine());
                DeselectAbilityInUI(0);
                ChangeAbilityVisibilityInUI(0, false);
                break;

            case AbilityID.WildOrStrength:
                // if game mode is efficiency mode trigger different function
                Strength_Or_Wild();
                DeselectAbilityInUI(1);
                ChangeAbilityVisibilityInUI(1, false);

                break;
            case AbilityID.Duplicate:
                DuplicateProjectile();
                DeselectAbilityInUI(2);
                ChangeAbilityVisibilityInUI(2, false);
                break;

            default:
                Debug.LogWarning($"Unknown ability ID: {abilityID}");
                break;
        }
    }

    private IEnumerator FreezeAllEnemiesCoroutine()
    {
        // Freeze enemy spawning
        EnemyFactory enemyFactory = FindFirstObjectByType<EnemyFactory>();
        if (enemyFactory != null)
        {
            enemyFactory.FreezeSpawning(freezeTime);
        }
        
        // Freeze existing enemies
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemyObject in enemies)
        {
            EnemyController enemyController = enemyObject.GetComponent<EnemyController>();
            if (enemyController != null)
            {
                // Set the speed multiplier to 0, stopping movement
                enemyController.SetSpeed(0f);

                enemyController.ToggleFreezeVisual(true);
            }
        }
        yield return new WaitForSeconds(freezeTime);

        // Need to find enemies again because some may have been destroyed in the freeze duration.
        enemies = GameObject.FindGameObjectsWithTag("Enemy");

        foreach (GameObject enemyObject in enemies)
        {
            EnemyController enemyController = enemyObject.GetComponent<EnemyController>();
            if (enemyController != null)
            {
                enemyController.RestoreSpeed();

                enemyController.ToggleFreezeVisual(false);
            }
        }
    }
    private void DuplicateProjectile()
    {
        int numberOnTop = projectileStack.Top();
        projectileStack.PushToTop(numberOnTop); //push the number at the top of the stakc
        stackHudGenerator.AddNumberBox(numberOnTop, 0); //index doesn't really matter, it's just to remember it's in the 0 index
        
        stackHudGenerator.SetNumberBoxToTop(0); // Put the number on top of the stack VISUALLY (unity annoying UI stuff), also makes it glow
        stackHudGenerator.ModifyGlowOfNumberBoxAtIndex(1, 0.42f, 0.1f); //make the seconday projectile not glowing
        duplicated = true;
    }
    private void Strength_Or_Wild()
    {
        // if game mode is exact 
        //-----------------------
        GameManager.Instance.stackHudGenerator.ChangeTextForNumberBox(0, "*");
        GameManager.Instance.projectileStack.SetTop(-1);


        //-----------------------
        // if game mode is efficient

    }

    public int GetStrengthDamageToBoss()
    {
        return strengthAbilityDamageToBoss;
    }
    public void GetAbilityToHud(AbilityID id)
    {
        switch (id)
        {
            case AbilityID.Freeze:
                if (abilitiesUIImages[0].IconImage.gameObject.activeSelf == false) //if enabled -> already have ability -> skip
                {
                    ChangeAbilityVisibilityInUI(0, true);
                }
                break;
            case AbilityID.WildOrStrength:
                if (abilitiesUIImages[1].IconImage.gameObject.activeSelf == false)
                {
                    ChangeAbilityVisibilityInUI(1, true);
                }
                break;
            case AbilityID.Duplicate:
                if (abilitiesUIImages[2].IconImage.gameObject.activeSelf == false)
                {
                    ChangeAbilityVisibilityInUI(2, true);
                }
                break;
            default:
                Debug.LogWarning($"Unknown ability ID: {id}");
                break;
        }
    }

    /// <summary>
    /// received = true -> show the icon |||| 
    /// received = false -> remove the icon 
    /// </summary>
    private void ChangeAbilityVisibilityInUI(int index, bool received = true)
    {
        if (received)
        {
            abilitiesUIImages[index].IconImage.gameObject.SetActive(true);

        }
        else
        {
            abilitiesUIImages[index].IconImage.gameObject.SetActive(false);
        }
    }
    /// <summary>
    /// if the player has the ability -> light up the frame, or trigger if it is already lit.
    /// if the player hasn't the ability -> flash red
    /// </summary>
    /// <param name="index"></param>
    public void SelectAbilityInUi(int index)
    {
        if (abilitiesUIImages[index].IconImage.gameObject.activeSelf)
        {
            if (abilitiesUIImages[index].FrameOutline.color == Color.white) //trigger ability, was clicked twice.
            {
                switch (index)
                {
                    case 0:
                        GrantAbility(AbilityID.Freeze);
                        break;
                    case 1:
                        GrantAbility(AbilityID.WildOrStrength);
                        break;
                    case 2:
                        GrantAbility(AbilityID.Duplicate);
                        break;
                    default:
                        Debug.Log("Didn't find ability in the HUD");
                        break;
                };
            }
            else
            {
                abilitiesUIImages[index].FrameOutline.color = Color.white;
                for (int i = 0; i < abilitiesUIImages.Length; i++)
                {
                    if (i != index)
                    {
                        abilitiesUIImages[i].FrameOutline.color = defaultAbilityUIColor;
                    }
                }
            }
        }
        else
        {
            StartCoroutine(FlashSlotRed(abilitiesUIImages[index].FrameOutline));
        }
    }
    private IEnumerator FlashSlotRed(Image frameToFlash)
    {
        if (frameToFlash == null) yield break;
        Color originalColor = frameToFlash.color;

        frameToFlash.color = flashErrorColor;
        yield return new WaitForSeconds(flashDuration);
        frameToFlash.color = originalColor;
    }

    private void DeselectAbilityInUI(int index)
    {
        if (index >= 0 && index < abilitiesUIImages.Length)
            abilitiesUIImages[index].FrameOutline.color = defaultAbilityUIColor;
    }

    public void SpawnAdditionalTower()
    {
        Debug.LogWarning("Spawn upgrade activated but not yet implemented!");
        // TODO
    }

    public bool getBossDefeatedStatus()
    {
        return bossDefeated;
    }
    public void setBossDefeatedStatus(bool bdStatus)
    {
        bossDefeated = bdStatus;
    }


}
