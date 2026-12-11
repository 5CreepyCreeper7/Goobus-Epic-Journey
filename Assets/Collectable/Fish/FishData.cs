using UnityEngine;

public enum FishRarity
{
    Common,
    Uncommon,
    Rare,
    Epic,
    Legendary,
    Mythical
}

[CreateAssetMenu(fileName = "New Fish", menuName = "Fishing/FishData")]
public class FishData : ScriptableObject
{
    [Header("Fish Info")]
    public int fishID;
    public string fishName;
    [TextArea] public string fishDescription;
    public Sprite fishSprite;
    public Sprite shinyFishSprite;
    public FishRarity fishRarity;

    [Header("Fish Attributes")]
    public float fishMaxWeight;
    public float fishMinWeight;
    public float fishMaxLength;
    public float fishMinLength;
    public int baseValue;

    [Header("Fish Behavior")]
    public float catchDifficulty;
    public float swimmingSpeed;
    public float stamina;
    public float spawnRate;
}
