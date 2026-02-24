// Static class for storing game settings like selected game mode
// Number of waves, speed settings, etc. can be added here in the future.
public static class GameSettings
{
    private static GameMode selectedGameMode = GameMode.Exact;
    
    public static GameMode SelectedGameMode
    {
        get => selectedGameMode;
        set => selectedGameMode = value;
    }
}
