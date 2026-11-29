using UnityEngine;
using UnityEngine.UI;

public class InGameMenu : MonoBehaviour
{
    public Button InventoryButton;
    public InventoryPanel InventoryPanel;

    private PlayerItemUse _playerItemUse;
    private PlayerInput _suspendedInput;

    private void Awake()
    {
        if (TryGetComponent(out Image backdrop))
        {
            backdrop.enabled = true;
        }
    }

    private void OnEnable()
    {
        InventoryButton.onClick.AddListener(ToggleInventory);
        if (_playerItemUse != null && _playerItemUse.TryGetComponent(out PlayerInput input) && input.enabled)
        {
            _suspendedInput = input;
            input.enabled = false;
        }
    }

    private void OnDisable()
    {
        InventoryButton.onClick.RemoveListener(ToggleInventory);
        InventoryPanel.gameObject.SetActive(false);

        if (_suspendedInput != null)
        {
            _suspendedInput.enabled = true;
        }

        _suspendedInput = null;
    }

    public void Initialize(PlayerItemUse playerItemUse)
    {
        gameObject.SetActive(false);
        InventoryPanel.gameObject.SetActive(false);
        _playerItemUse = playerItemUse;
        InventoryPanel.Initialize(playerItemUse);
        InventoryButton.interactable = playerItemUse != null;
    }

    internal void ToggleMenu()
    {
        if (_playerItemUse != null)
        {
            gameObject.SetActive(!gameObject.activeSelf);
        }
    }

    internal void ToggleInventory()
    {
        if (_playerItemUse != null)
        {
            gameObject.SetActive(true);
            InventoryPanel.gameObject.SetActive(!InventoryPanel.gameObject.activeSelf);
        }
    }
}
