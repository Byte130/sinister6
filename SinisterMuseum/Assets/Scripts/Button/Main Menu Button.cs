using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class MainMenuButton : MonoBehaviour
{
    private Button btn;

    void Start()
    {
        btn = GetComponent<Button>();
        if (btn != null)
            btn.onClick.AddListener(OnButtonPressed);
    }

    void Update()
    {
        //// Check for gamepad button press (A button) using new Input System
        //if (Gamepad.current != null && Gamepad.current.aButton.wasPressedThisFrame)
        //{
        //    OnButtonPressed();
        //}
    }

    public void OnButtonPressed()
    {
        SceneManager.LoadScene(0);
    }
}