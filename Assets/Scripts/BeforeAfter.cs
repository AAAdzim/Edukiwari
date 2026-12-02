using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeforeAfter : MonoBehaviour
{
    private Collider myCollider;
    public GameObject beforeItem;
    public GameObject afterItem;

    void Awake() {
        myCollider = GetComponent<Collider>();
    }
    void Start()
    {
        myCollider.enabled = false;


    }
    void Update()
    {
        if ((beforeItem == null || afterItem == null) && !myCollider.enabled)
        {
            myCollider.enabled = true;
        }
    }
}
