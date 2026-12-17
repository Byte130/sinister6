using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
public class ActivatePauseMenu : MonoBehaviour
{
    private PlayerInput playerInput;

    private InputAction PressInput;

    public GameObject PauseMenu;
    public bool isPaused = false;

    void Start()
    {
        PauseMenu.SetActive(false);
    }   
    
    void Update()
    {
        PressInput = playerInput.actions["Move"];

        if (isPaused == false)
        {
            PauseMenu.SetActive(true);
            Time.timeScale = 0;
            isPaused = true;
            DoSelectedGameObject();
        }

        if ( isPaused == true)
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