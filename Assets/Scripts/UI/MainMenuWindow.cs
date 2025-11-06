using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuWindow : Window
{
    [SerializeField] private Button playButton;
    [SerializeField] private Button settingsButton;
    
    private void Start()
    {
        GameManager.Instance.CurrentGameState = GameState.MainMenu;
        
        SetupButtons();
    }

    private void SetupButtons()
    {
        OverrideCloseButtonAction(() =>
        {
            Debug.Log("Close application");
            
            Application.Quit();
        });

        if (playButton)
        {
            playButton.onClick.AddListener(() =>
            {
                GameManager.Instance.CurrentGameState = GameState.Gameplay;
                
                SceneManager.UnloadSceneAsync(Constants.MAIN_MENU_SCENE_NAME);
                SceneManager.LoadScene(Constants.GAME_SCENE_NAME, LoadSceneMode.Additive);
            });
        }

        if (settingsButton)
        {
            settingsButton.onClick.AddListener(() =>
            {
                CloseWindow();
            
                MainMenuSceneController.Instance.SettingsWindow.OpenWindow();
            });
        }
    }
}
