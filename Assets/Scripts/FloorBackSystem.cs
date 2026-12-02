using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class FloorBackSystem : MonoBehaviour
{
    public bool isFloor;
    [SerializeField] private InteractionLayerMask[] targetLayers;
    [SerializeField] private Transform[] spawnPoints;

    void OnCollisionEnter(Collision collision)
    {
        var interactable = collision.gameObject.GetComponent<XRBaseInteractable>();

        if (interactable == null)
            return;

        for (int i = 0; i < targetLayers.Length; i++)
        {
            if ((interactable.interactionLayers & targetLayers[i]) != 0)
            {
                if (i < spawnPoints.Length)
                {
                    BackToSpawn(collision.gameObject.transform, spawnPoints[i]);
                    Debug.LogWarning($"Kembali ke spawn index {i}");
                }
                break;
            }
        }

        if (isFloor)
            ScoreManager.Instance.TriggerDont(5);
    }

    public void BackToSpawn(Transform obj, Transform spawn)
    {
        obj.position = spawn.position;
        obj.rotation = spawn.rotation;

        Rigidbody rb = obj.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }
}
