using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewPool", menuName = "Fishing/Pool")]
public class FishingPool : ScriptableObject
{
    public string locationName;
    public List<FishData> availableFish;
}
