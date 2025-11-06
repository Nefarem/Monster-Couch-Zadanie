using UnityEngine;

public class MainMenuSceneController : Singleton<MainMenuSceneController>
{
    protected override bool CanDestroyOnLoad { get; set; } = true;
    
    [field: SerializeField] public MainMenuWindow MainMenuWindow { get; private set; }
    [field: SerializeField] public SettingsWindow SettingsWindow { get; private set; }
}
