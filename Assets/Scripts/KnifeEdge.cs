using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KnifeEdge : MonoBehaviour
{
    public Transform knifeRoot;
    public GameObject colliderSlice;
    public GameObject butterHinge;

    public float angleThreshold = 40f;

    private Vector3 lastPosition;
    private Vector3 velocity;

    void Start()
    {
        if (knifeRoot == null) knifeRoot = this.transform;
        lastPosition = knifeRoot.position;
    }

    void Update()
    {
        velocity = (knifeRoot.position - lastPosition) / Time.deltaTime;
        lastPosition = knifeRoot.position;

        if (velocity.magnitude < 0.01f)
        {
            colliderSlice.SetActive(false);
            return;
        }

        Vector3 sharpDirection = -knifeRoot.right; // arah mata tajam
        Vector3 moveDirection = velocity.normalized;

        float angle = Vector3.Angle(moveDirection, sharpDirection);

        if (angle <= angleThreshold && !butterHinge.activeSelf)
        {
            colliderSlice.SetActive(true); // Arah slice benar
        }
        else
        {
            colliderSlice.SetActive(false); // Arah slice salah
        }
    }
}
