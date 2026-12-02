using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

[System.Serializable]

public class Stages
{
    public string stageName;
    public LocalizedString  questDescription;
    public GameObject stageItem;
    public string mainItemName, leftItemName, rightItemName;
    public int clearanceScore;
}
