using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class InputManager : Singleton<InputManager>, GameInput.GameInput.IUIActions, GameInput.GameInput.IGameplayActions
{
    public InputAction.CallbackContext MoveContext { get; private set; }
    
    private void Start()
    {
        var gameInput = new GameInput.GameInput();
            
        gameInput.UI.SetCallbacks(this);
        gameInput.Gameplay.SetCallbacks(this);
        
        gameInput.UI.Enable();
        gameInput.Gameplay.Enable();
    }

    private void Update()
    {
        UpdateSelectedObject();
    }
    
    public void OnNavigate(InputAction.CallbackContext context)
    {
        
    }

    public void OnLeftClick(InputAction.CallbackContext context)
    {
   
    }

    public void OnPoint(InputAction.CallbackContext context)
    {
    
    }

    public void OnSubmit(InputAction.CallbackContext context)
    {

    }

    public void OnEscape(InputAction.CallbackContext context)
    {
        if (context.phase != InputActionPhase.Performed || GameManager.Instance.CurrentGameState != GameState.Gameplay) return;

        SceneManager.UnloadSceneAsync(Constants.GAME_SCENE_NAME);
        SceneManager.LoadScene(Constants.MAIN_MENU_SCENE_NAME, LoadSceneMode.Additive);
    }
    
    private void UpdateSelectedObject()
    {
        var current = EventSystem.current.currentSelectedGameObject;

        if (!current)
        {
            current = FindFirstObjectByType<Selectable>()?.gameObject;
        }

        if (!current) return;
        
        EventSystem.current.SetSelectedGameObject(current.gameObject);
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        if (context.phase == InputActionPhase.Performed || context.phase == InputActionPhase.Canceled)
        {
            MoveContext = context;
        }
    }
}
