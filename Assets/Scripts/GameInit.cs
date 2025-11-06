using UnityEngine;
using UnityEngine.SceneManagement;

public class GameInit : MonoBehaviour
{
    private void Awake()
    {
        var gameManager = GameManager.Instance;

        if (!gameManager)
        {
            SceneManager.LoadScene(Constants.PERSISTED_GAME_SCENE_NAME, LoadSceneMode.Additive);
        }
    }
}
