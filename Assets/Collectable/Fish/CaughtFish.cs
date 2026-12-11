using UnityEngine;
using UnityEngine.Rendering;

public class CaughtFish
{
    public int fishID;
    public float weight;
    public float length;
    public bool isShiny;

    public CaughtFish(FishData fish)
    {
        fishID = fish.fishID;

        weight = Random.Range(fish.fishMinWeight, fish.fishMaxWeight);
        length = Random.Range(fish.fishMinLength, fish.fishMaxLength);

        isShiny = Random.Range(0, 4096) == 0;
    }
}
