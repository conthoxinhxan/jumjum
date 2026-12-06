using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-100)]
public class UIManager : MonoBehaviour
{
    public GameObject StartPanel;
    public GameObject GameOverPanel;
    public GameObject GameWinPanel;
    public HealthPanel HealthPanel;
    public UseItemPanel UseItemPanel;
    public InGameMenu InGameMenu;

    private GameManager _gameManager;

    private void Start()
    {
        _gameManager = GameManager.Instance;
        _gameManager.OnGameStart += HandleGameStart;
        _gameManager.OnGameOver += HandleGameOver;
        _gameManager.OnGameRestart += HandleGameRestart;
    }

    public void Initialize()
    {
        _gameManager = GameManager.Instance;
        _gameManager.OnGameStart += HandleGameStart;
        _gameManager.OnGameOver += HandleGameOver;
        _gameManager.OnGameRestart += HandleGameRestart;
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (InGameMenu == null || keyboard == null)
        {
            return;
        }

        if (keyboard.escapeKey.wasPressedThisFrame)
        {
            InGameMenu.ToggleMenu();
        }
        else if (keyboard.iKey.wasPressedThisFrame)
        {
            InGameMenu.ToggleInventory();
        }
    }

    private void OnDisable()
    {
        if (_gameManager == null)
        {
            return;
        }

        _gameManager.OnGameStart -= HandleGameStart;
        _gameManager.OnGameOver -= HandleGameOver;
        _gameManager.OnGameRestart -= HandleGameRestart;
        _gameManager = null;
    }

    private void HandleGameStart()
    {
    }

    private void HandleGameOver()
    {
    }

    private void HandleGameRestart()
    {
    }
}
