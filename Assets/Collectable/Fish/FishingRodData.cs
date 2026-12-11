using UnityEngine;

[CreateAssetMenu(fileName = "NewFishingRod", menuName = "Fishing/Fishing Rod")]
public class FishingRodData : ScriptableObject
{
    [Header("Rod Information")]
    public int rodID;
    public string rodName;
    [TextArea] public string description;
    public Sprite rodSprite;
    public Vector2 rodTipOffset;
    public float rodScale;
    public int purchasePrice;


    [Header("Casting Attributes")]
    public float maxLineLength = 10f;
    public float castSpeed = 10f;
    public float castLift = 2f;
    public float reeSpeed = 5f;

    [Header("Line Attributes")]
    public float lineStrength = 10f;
    public float lineStiffness = 100f;
    public float lineDamping = 10f;
    public Color lineColor = Color.white;

    [Header("Fishing Attributes")]
    public float luckMultiplier = 1f;
    public float biteRateMultiplier = 1f;
    public float shinyMultiplier = 1f;
    public float catchDifficultyMultiplier = 1f;

}
