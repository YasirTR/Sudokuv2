using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="save data")]
public class Save : ScriptableObject
{
    public int howmuchX,howmuchY;
    public List<int> objenumber, selectedobje;
}
