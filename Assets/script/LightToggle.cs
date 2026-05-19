using UnityEngine;

public class LightChange : MonoBehaviour
{
    public Light redLight;

    private bool isOn = false;

    public void ToggleLight()
    {
        isOn = !isOn;

        redLight.enabled = isOn;
    }
}