using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class FishingController : MonoBehaviour
{
    [Header("Fishing References")]
    [SerializeField] private FishingRodData equippedRod;
    [SerializeField] GameObject fishingRod;
    [SerializeField] private SpriteRenderer rodRenderer;
    [SerializeField] private Transform rodTip;

    [Header("Fishing State")]
    public bool rodEquipped = false;
    private PlayerInput playerInput;
    private InputAction equipRodAction;

    private void Awake()
    {
        playerInput = GetComponentInParent<PlayerInput>();
        equipRodAction = playerInput.actions["EquipSlot1"];
    }

    void Start()
    {
        fishingRod.SetActive(false);
    }

    void Update()
    {
        if(equipRodAction.WasPressedThisFrame())
        {
            if(rodEquipped)
            {
                //UnequipRod();
            } else
            {
                //equipRodAction(equippedRod);
            }
        }
    }

    public void EquipRod(FishingRodData newRod)
    {
        if(newRod == null)
        {
            return;
        }

        equippedRod = newRod;
        rodEquipped = true;

        rodRenderer.sprite = equippedRod.rodSprite;
        rodRenderer.transform.localScale = new Vector3(equippedRod.rodScale, equippedRod.rodScale, 1f);

        rodTip.localPosition = equippedRod.rodTipOffset;

        fishingRod.SetActive(true);
    }

    public void UnequipRod()
    {
        rodEquipped = false;
        fishingRod.SetActive(false);
    }
}
