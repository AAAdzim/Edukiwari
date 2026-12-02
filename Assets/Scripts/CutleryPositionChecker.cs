using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class CutleryPositionChecker : MonoBehaviour
{
    public enum PlateType
    {
        BreadPlate,
        AppetizerPlate,
        SoupSaucer,
        MainCoursePlate,
        DessertPlate
    }

    [Header("Plate Setting")]
    public PlateType plateType;
    public float angleTolerance = 20f;
    public PositionChecker positionChecker;

    [Header("Detectable Collision Layer Mask")]
    public InteractionLayerMask[] cutleryCollideLayers;

    [Header("Double Cutlery Checker")]
    public isHoldingHandler holdingHandler;
    public bool appetizerForkTouched = false;
    public bool appetizerKnifeTouched = false;
    public bool dinnerForkTouched = false;
    public bool dinnerKnifeTouched = false;

    private void OnCollisionEnter(Collision collision)
    {
        
        if (!positionChecker.checkingActive && collision.gameObject.CompareTag("Cutleries")) return;
        Debug.Log("CutleryPositionChecker sedang Berjalan");

        var interactable = collision.gameObject.GetComponent<XRGrabInteractable>();
        if (interactable == null)
            return;

        if (!IsCorrectUtensil(interactable.interactionLayers))
            {
                Debug.Log("Utensil salah");
                return;
            }

        Transform utensil = collision.transform;
        Vector3 targetDir = GetTargetDirection();
        holdingHandler = collision.gameObject.GetComponent<isHoldingHandler>();

        if (CheckOrientation(utensil, targetDir))
        {
            UpdateCutleryFlags(interactable.interactionLayers, true);

            if (CanTriggerCorrect())
            {
                Debug.Log("Jalankan TriggeredDo");
                switch (plateType)
                {
                    case PlateType.BreadPlate:
                        ScoreManager.Instance.TriggerDo(6);
                        break;
                    case PlateType.AppetizerPlate:
                        ScoreManager.Instance.TriggerDo(7);
                        break;
                    case PlateType.SoupSaucer:
                        ScoreManager.Instance.TriggerDo(8);
                        break;
                    case PlateType.MainCoursePlate:
                        ScoreManager.Instance.TriggerDo(9);
                        break;
                    case PlateType.DessertPlate:
                        ScoreManager.Instance.TriggerDo(10);
                        break;
                }
                Debug.Log("Disable PositionChecker");
                positionChecker.DisablePositionChecker();
            }
        }else
        {
            Debug.Log("Gagal Orientation");
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        var interactable = collision.gameObject.GetComponent<XRGrabInteractable>();
        if (interactable == null)
            return;

        UpdateCutleryFlags(interactable.interactionLayers, false);
    }

    private bool IsCorrectUtensil(InteractionLayerMask utensilLayer)
    {
        foreach (var layer in cutleryCollideLayers)
        {
            Debug.Log("Masuk Cek Utensil");
            if ((utensilLayer & layer) != 0) return true;
        }
        Debug.Log("Utensil False");
        return false;
    }

    private bool CanTriggerCorrect()
    {
        switch (plateType)
        {
            case PlateType.AppetizerPlate:
                return appetizerForkTouched && appetizerKnifeTouched;

            case PlateType.MainCoursePlate:
                return dinnerForkTouched && dinnerKnifeTouched;

            default:
                return true;
        }
    }

    private Vector3 GetTargetDirection()
    {
        switch (plateType)
        {
            case PlateType.AppetizerPlate:
                return new Vector3(-1f, 0f, 1f).normalized;

            case PlateType.SoupSaucer:
                return Vector3.left;

            case PlateType.BreadPlate:
            case PlateType.MainCoursePlate:
            case PlateType.DessertPlate:
                return Vector3.forward;

            default:
                return Vector3.forward;
        }
    }

    private void UpdateCutleryFlags(InteractionLayerMask utensilLayer, bool state)
    {
        if (holdingHandler == null || holdingHandler.cutleriesName == null) return;

        Debug.Log("Masuk UpdateFlag");
        if (holdingHandler.cutleriesName == "AppetizerFork") 
            appetizerForkTouched = state;
        else if (holdingHandler.cutleriesName == "AppetizerKnife") 
            appetizerKnifeTouched = state;
        else if (holdingHandler.cutleriesName == "DinnerFork") 
            dinnerForkTouched = state;
        else if (holdingHandler.cutleriesName == "DinnerKnife") 
            dinnerKnifeTouched = state;
        
        // if (HasLayer(utensilLayer, "AppetizerFork")) 
        //     appetizerForkTouched = state;
        // else if (HasLayer(utensilLayer, "AppetizerKnife")) 
        //     appetizerKnifeTouched = state;
        // else if (HasLayer(utensilLayer, "DinnerFork")) 
        //     dinnerForkTouched = state;
        // else if (HasLayer(utensilLayer, "DinnerKnife")) 
        //     dinnerKnifeTouched = state;
    }

    // private bool HasLayer(InteractionLayerMask utensilLayer, string layerName)
    // {
    //     Debug.Log("Masuk HasLayer");
    //     int layer = LayerMask.NameToLayer(layerName);
    //     Debug.Log(layer);
    //     if (layer == -1) 
    //     {
    //         Debug.LogWarning($"Layer '{layerName}' tidak ditemukan!");
    //         return false;
    //     }

    //     return utensilLayer.Contains(layer);
    // }

    private bool CheckOrientation(Transform utensil, Vector3 targetDir)
    {
        Vector3 utensilDir = utensil.forward.normalized; 
        targetDir.Normalize();

        float angle = Vector3.Angle(utensilDir, targetDir);
        float dot = Vector3.Dot(utensilDir, targetDir);

        Debug.Log($"UtensilDir: {utensilDir} | TargetDir: {targetDir} | Dot: {dot}");

        return angle <= angleTolerance && dot > 0;
    }
}
