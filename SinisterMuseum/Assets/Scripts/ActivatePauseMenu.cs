using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
public class ActivatePauseMenu : MonoBehaviour
{
    private PlayerInput playerInput;

    private InputAction PressInput;

    public GameObject PauseMenu;
    public bool isPaused = false;

    void Start()
    {
        if (PauseMenu == null)
        {
            Debug.LogError("PauseMenu has not been assigned in the Inspector.");
            return;
        }

        PauseMenu.SetActive(false);

        playerInput = GetComponent<PlayerInput>();

        if (playerInput == null)
        {
            Debug.LogError("A PlayerInput component must be attached to this GameObject.");
            return;
        }

        if (playerInput.actions == null)
        {
            Debug.LogError("Assign an Input Actions asset to the PlayerInput component.");
            return;
        }

        PressInput = playerInput.actions["Pause"];

        if (PressInput == null)
        {
            Debug.LogError("The Input Actions asset does not contain an action named 'Pause'.");
        }
    }   
    
    void Update()
    {
        if (PressInput == null || !PressInput.WasPressedThisFrame())
        {
           return;
        }
            if (!isPaused)
            {
                PauseMenu.SetActive(true);
                Time.timeScale = 0;
                isPaused = true;
                DoSelectedGameObject();
            }
            else  
            {
                PauseMenu.SetActive(false);
                Time.timeScale = 1;
                isPaused = false;
            }
    }

    private void DoSelectedGameObject()
    {
       EventSystem.current.SetSelectedGameObject(null);
    }

}