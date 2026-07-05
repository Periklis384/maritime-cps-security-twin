using System.Collections;
using UnityEngine;

public class SignalTowerController : MonoBehaviour
{
    public Light redLight;
    public Light yellowLight;
    public Light greenLight;

    private Coroutine flashingCoroutine;

    public void SetNormal()
    {
        StopFlashing();
        SetLights(green: true, yellow: false, red: false);
    }

    public void SetPaused()
    {
        StopFlashing();
        SetLights(green: false, yellow: true, red: false);
    }

    public void SetEmergency()
    {
        StopFlashing();
        flashingCoroutine = StartCoroutine(FlashRedLight());
    }

    private void SetLights(bool green, bool yellow, bool red)
    {
        greenLight.enabled = green;
        yellowLight.enabled = yellow;
        redLight.enabled = red;
    }

    private IEnumerator FlashRedLight()
    {
        while (true)
        {
            redLight.enabled = true;
            yield return new WaitForSeconds(0.5f);
            redLight.enabled = false;
            yield return new WaitForSeconds(0.5f);
        }
    }

    private void StopFlashing()
    {
        if (flashingCoroutine != null)
        {
            StopCoroutine(flashingCoroutine);
            flashingCoroutine = null;
        }

        SetLights(green: false, yellow: false, red: false); // fully shut off all lights
    }
}