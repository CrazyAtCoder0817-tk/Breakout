using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class SpaceStart : MonoBehaviour {
    void Update () {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame) {
            SceneManager.LoadScene("Main");
        }
    }
}
