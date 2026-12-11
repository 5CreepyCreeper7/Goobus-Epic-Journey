using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "Fish Library", menuName = "Fishing/Fish Library")]
public class FishLibrary : ScriptableObject
{
    public List<FishData> fishDataList = new List<FishData>();

    public FishData GetFishDataByID(int id)
    {
        return fishDataList.Find(fish => fish != null && fish.fishID == id);
    }

    public FishData GetRandomFish()
    {
        if(fishDataList.Count == 0) { return null; }

        return fishDataList[Random.Range(0, fishDataList.Count)];
    }
}

