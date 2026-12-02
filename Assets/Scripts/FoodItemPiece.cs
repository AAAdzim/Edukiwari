using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FoodItemPiece : MonoBehaviour
{
    
    public enum FoodType
    {
        Steak,
        Salad,
        Dessert
    }

    [Header("Main Settings")]
    public FoodType foodType;

    [Header("Optional")]
    public GameObject saladVisual;
    public GameObject allMesh;
    [HideInInspector]public bool hasAttached = false;
    public bool isCutReady = false;
    [HideInInspector]public bool lastFoodItem = false;

    private void OnTriggerEnter(Collider other)
    {
        var receiver = other.GetComponent<AttachItem>();
        if (receiver != null && receiver.CanAttach() && !hasAttached && foodType == FoodType.Dessert)
        {
            AttachToReceiver(receiver);
        }
        else if (receiver != null && receiver.itemType != AttachItem.ItemType.Spoon && receiver.CanAttach() && !hasAttached && foodType == FoodType.Salad)
        {
            isCutReady = true;
        }
        else if (receiver != null && receiver.itemType != AttachItem.ItemType.Spoon && receiver.CanAttach() && !hasAttached && foodType == FoodType.Steak && lastFoodItem)
        {
            AttachToReceiver(receiver);
            isCutReady = false;
        }
        else if (receiver != null && receiver.itemType != AttachItem.ItemType.Spoon && receiver.CanAttach() && !hasAttached && foodType == FoodType.Steak && !lastFoodItem)
        {
            isCutReady = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        var receiver = other.GetComponent<AttachItem>();
        if (receiver != null && receiver.itemType != AttachItem.ItemType.Spoon && receiver.CanAttach() && !hasAttached && foodType == FoodType.Steak && !lastFoodItem)
        {
            isCutReady = false;
        }
        else if (receiver != null && receiver.itemType != AttachItem.ItemType.Spoon && receiver.CanAttach() && !hasAttached && foodType == FoodType.Salad)
        {
            isCutReady = false;
        }
    }

    public void AttachToReceiver(AttachItem receiver)
    {
        if (receiver == null) return;
        
        string tagToAssign = GetTagForFoodType();
        if (!string.IsNullOrEmpty(tagToAssign))
        {
            gameObject.tag = tagToAssign;
        }
        receiver.Attach(this.gameObject);

        if (foodType == FoodType.Salad)
        {
            if (saladVisual != null)
            {
                allMesh.SetActive(false);
                saladVisual.SetActive(true);
            }
            BoxCollider col = GetComponent<BoxCollider>();
            col.center = Vector3.zero;
            col.size = Vector3.one;
        }
        hasAttached = true;
    }

    private string GetTagForFoodType()
    {
        switch (foodType)
        {
            case FoodType.Steak: return "Steak";
            case FoodType.Salad: return "Salad";
            case FoodType.Dessert: return "Dessert";
            default: return null;
        }
    }
}
