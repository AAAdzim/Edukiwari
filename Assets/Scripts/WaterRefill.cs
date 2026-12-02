using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;


public class WaterRefill : MonoBehaviour
{
    public WaterDrink waterDrink;
    public GameObject refillUI;
    public GameObject refillButton;
    public GameObject refillCoolDown;
    public Collider checkerCollider;
    public AudioSource waterSound;
    public bool refillReady = false;

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("RefillPlace"))
        {
            refillUI.transform.LookAt(Camera.main.transform);
            refillUI.transform.Rotate(0, 180, 0);

            refillReady = true;
            if (waterDrink.isEmpty == true)
            {
                refillButton.SetActive(true);
            }
            
        }
    }
    public void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("RefillPlace"))
        {
            refillReady = false;
            refillButton.SetActive(false);
        }
    }

    public void Refill()
    {
        if (refillReady == true && waterDrink.isEmpty == true)
        {
            refillButton.SetActive(false);
            StartCoroutine(RefillTime());
        }
        
    }

    private IEnumerator RefillTime()
    {
        checkerCollider.enabled = false;
        refillCoolDown.SetActive(true);
        yield return new WaitForSeconds(30f);
        waterSound.Play();
        waterDrink.water.SetActive(true);
        waterDrink.isEmpty = false;
        refillCoolDown.SetActive(false);
        checkerCollider.enabled = true;
    }
}
