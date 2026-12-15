using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ReStartButton : MonoBehaviour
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
        // Check for gamepad button press (A button) using new Input System
        //if (Gamepad.current != null && Gamepad.current.aButton.wasPressedThisFrame)
        //{
        //    OnButtonPressed();
        //}
    }

    public void OnButtonPressed()
    {
            SceneManager.LoadScene(1);
    }
}