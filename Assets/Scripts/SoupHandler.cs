using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class SoupHandler : MonoBehaviour
{
   [Header("Soup Settings")]
    public GameObject[] soupOnSpoons;
    public GameObject[] soupOnBowls; 
    public GameObject[] toppingObjects;
    public Transform[] spawnPoints;
    public int maxScoops = 3;
    public bool isHoldingSoup = false;
    public int scoopsLeft;

    [Header("Spoon Direction Tracker")]
    [HideInInspector]public Transform bodyPoint;
    [HideInInspector]public Transform awayPoint;
    [HideInInspector]public Vector3 startPosition;

    public void Start()
    {
        if (bodyPoint == null)
        {
            GameObject bodyObj = GameObject.Find("BodyPoint");
            if (bodyObj != null)
                bodyPoint = bodyObj.transform;
            else
                Debug.LogWarning("BodyPoint not found");
        }

        if (awayPoint == null)
        {
            GameObject awayObj = GameObject.Find("AwayPoint");
            if (awayObj != null)
                awayPoint = awayObj.transform;
            else
                Debug.LogWarning("AwayPoint not found");
        }

        scoopsLeft = maxScoops;

        GameObject[] allSoupVisual = GameObject.FindObjectsOfType<GameObject>(true);

        soupOnSpoons = allSoupVisual
            .Where(obj => obj.name == "SoupOnSpoon")
            .ToArray();
        
        if (soupOnSpoons != null)
        {
            foreach (var item in soupOnSpoons)
            {
                var visualSoup = item.GetComponent<SoupOnSpoonVisual>();
                if (visualSoup != null)
                {
                    visualSoup.soupHandler = this;
                }

                item.SetActive(false);
            }
        }
            
    }

    public void OneScoop(int soupIndex)
    {
        int spawnIndex = soupIndex + 1;
        soupOnBowls[soupIndex].SetActive(false);
        toppingObjects[soupIndex].SetActive(false);

        if (spawnIndex < spawnPoints.Length)
        {
            soupOnBowls[spawnIndex].SetActive(true);
            foreach (var item in toppingObjects)
            {
                item.transform.SetParent(spawnPoints[spawnIndex]);
                item.transform.localPosition = Vector3.zero;
            }
        }
    }
}
