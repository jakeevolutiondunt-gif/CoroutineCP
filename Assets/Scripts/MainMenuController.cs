using UnityEngine;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private SceneFader sceneFader;
    [SerializeField] private string gameplaySceneName = "Gameplay";

    public void OnPlayButtonClicked()
    {
        sceneFader.LoadScene(gameplaySceneName);
    }
}
