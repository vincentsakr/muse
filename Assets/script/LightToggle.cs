using UnityEngine;

public class LightChange : MonoBehaviour
{
    public Light redLight;

    private bool isOn = false;

    private void OnTriggerEnter(Collider other)
    {
        isOn = !isOn;

        redLight.enabled = isOn;
    }
}