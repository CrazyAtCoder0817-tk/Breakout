using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class Retry : MonoBehaviour
{
    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene("Main");
        }
    }
}
