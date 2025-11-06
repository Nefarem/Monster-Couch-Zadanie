using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Window : MonoBehaviour
{
    [SerializeField] private Button closeButton;

    private void Awake()
    {
        if (!closeButton) return;
        
        closeButton.onClick.AddListener(CloseWindow);
    }

    public void OpenWindow() => gameObject.SetActive(true);
    protected void CloseWindow() => gameObject.SetActive(false);

    protected void OverrideCloseButtonAction(UnityAction action)
    {
        if (!closeButton) return;
        
        closeButton.onClick.RemoveAllListeners();
        closeButton.onClick.AddListener(action);
    }
}
