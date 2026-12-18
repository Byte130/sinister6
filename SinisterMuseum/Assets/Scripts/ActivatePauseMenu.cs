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
        PauseMenu.SetActive(false);

        playerInput = GetComponent<PlayerInput>();

        PressInput = playerInput.actions["Pause"];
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