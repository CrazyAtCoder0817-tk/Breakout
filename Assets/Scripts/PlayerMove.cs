using UnityEngine;
using UnityEngine.InputSystem;

public class HorizontalMover : MonoBehaviour
{
    [Header("移動スピード（1秒あたりの移動距離）")]
    [SerializeField] private float moveSpeed = 15.0f;

    void Update()
    {
        if (Keyboard.current == null) return;

        float direction = 0f;
        if (Keyboard.current.rightArrowKey.isPressed)
        {
            direction -= 1f;
        }
        if (Keyboard.current.leftArrowKey.isPressed)
        {
            direction += 1f;
        }
        Vector3 movement = new Vector3(0f,0f,direction*moveSpeed*Time.deltaTime);
        transform.Translate(movement);
    }
}
