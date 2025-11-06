public class SettingsWindow : Window
{
    private void Start()
    {
        OverrideCloseButtonAction(() =>
        {
            CloseWindow();
            MainMenuSceneController.Instance.MainMenuWindow.OpenWindow();
        });
    }
}
