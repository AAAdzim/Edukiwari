using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

[System.Serializable]

public class DontsClass
{
    public LocalizedString dontsName;
    public int point;
    [HideInInspector] public int indexToCall;
}
