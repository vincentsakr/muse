using UnityEngine;
using UnityEngine.InputSystem;

public class GunSpin : MonoBehaviour
{
    public float spinSpeed = 100f;
    public float interactDistance = 3f;

    private Transform player;

    void Start()
    {
        player = Camera.main.transform;
    }

    void Update()
    {
        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= interactDistance && Keyboard.current.fKey.isPressed)
        {
            transform.RotateAround(
                transform.position,
                Vector3.up,
                spinSpeed * Time.deltaTime
            );
        }
    }
}