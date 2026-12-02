using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoupOnSpoonVisual : MonoBehaviour
{
    public SoupHandler soupHandler;

    public void DropSoupFromSpoon()
    {
        soupHandler.isHoldingSoup = false;
        this.gameObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Mouth") && PlayerStatus.Instance.currentPhaseEnum != PlayerStatus.EatingPhase.Choking) 
        {
            DropSoupFromSpoon();
            PlayerStatus.Instance.Chewing();
        }
        
    }
}
