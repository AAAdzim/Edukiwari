using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
[System.Serializable]

public class ChatClass
{
    public enum ChatType{Good, Bad}
    public LocalizedString chatString;
    public ChatType chatType;
    
}
