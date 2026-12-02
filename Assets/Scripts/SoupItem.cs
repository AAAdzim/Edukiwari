using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoupItem : MonoBehaviour
{
    public SoupHandler soupHandler;

    private void OnTriggerEnter(Collider other)
    {
        if (soupHandler.isHoldingSoup) return;

        if ((other.CompareTag("SoupSpoon") || other.CompareTag("DessertSpoon")) && soupHandler.scoopsLeft > 0)
        {
            soupHandler.startPosition = other.transform.position;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if ((other.CompareTag("SoupSpoon") || other.CompareTag("DessertSpoon")) && !soupHandler.isHoldingSoup)
        {
            Vector3 endPosition = other.transform.position;
            Vector3 movement = (endPosition - soupHandler.startPosition).normalized;

            Vector3 idealDirection = (soupHandler.awayPoint.position - soupHandler.bodyPoint.position).normalized;
            float directionDot = Vector3.Dot(movement, idealDirection);
            float verticalComponent = Mathf.Abs(movement.y);

            if (directionDot > 0.1f && verticalComponent < 1f)
            {
                Debug.Log("Gerakan sendok benar (menjauh dari tubuh)"); 
                ScoreManager.Instance.TriggerDo(5); 
            }
            else
            {
                Debug.Log("Gerakan sendok salah");
                ScoreManager.Instance.TriggerDont(3);
            }

            int soupIndex = soupHandler.maxScoops - soupHandler.scoopsLeft;
            soupHandler.OneScoop(soupIndex);

            soupHandler.scoopsLeft--;
            soupHandler.isHoldingSoup = true;

            Transform soupOnSpoon = other.transform.Find("SoupOnSpoon");

            if (soupOnSpoon != null)
                soupOnSpoon.gameObject.SetActive(true);

            if (other.CompareTag("DessertSpoon"))
            {
                ScoreManager.Instance.TriggerDont(8);
            }
        }else
        {
            soupHandler.startPosition = Vector3.zero;
        }
    }

}
