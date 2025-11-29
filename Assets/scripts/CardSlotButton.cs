using UnityEngine;
using UnityEngine.UI;

public class CardSlotButton : MonoBehaviour
{
    public int slotIndex;              
    public string ownerPlayer;         

    private EnergyRoll energyRoll;


    void Start()
    {
        energyRoll = Object.FindAnyObjectByType<EnergyRoll>();
        GetComponent<Button>().onClick.AddListener(OnCardClick);
    }

    void OnCardClick()
    {
        energyRoll.PlayCard(slotIndex, ownerPlayer);
    }
}
