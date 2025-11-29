using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class EnergyRoll : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI energyText2;
    [SerializeField] private TextMeshProUGUI energyText1;
    [SerializeField] private Button rollButton;
    [SerializeField] private TextMeshProUGUI rollResultText;

    [SerializeField] public int DiceRoll;
    public bool Pairaity; // TRUE = EVEN, FALSE = ODD
    [SerializeField] public TextMeshProUGUI turnText;
    [SerializeField] public TextMeshProUGUI Displayp1charge;
    [SerializeField] public TextMeshProUGUI Displayp2charge;

    [SerializeField] public Button ParityEven;
    [SerializeField] public Button ParityOdd;



    [SerializeField] public Button Use1Charge;
    [SerializeField] public Button Use2Charge;
    [SerializeField] public Button Use3Charge;

    [Header("Card Textures")]

    [SerializeField] public Texture2D[] CardTextureP1;
    [SerializeField] public Texture2D[] CardTextureP2;
    [SerializeField] public Texture2D BackCardTexture;
    
    
    [Header("Card UI")]
    [SerializeField] private CardData[] MasterCardDeck;  // All cards for all players
    [SerializeField] public RawImage[] CardHolder1;
    [SerializeField] public RawImage[] CardHolder1p2;


  


    [Header("Card Prefabs (for dictionary mapping)")]
    [SerializeField] private GameObject[] CardPrefabs; 

    private Dictionary<Texture2D, GameObject> MasterCardDict = new Dictionary<Texture2D, GameObject>();

        
        
      // Card back

    /// <summary>
    /// Class representing a card's properties.
    /// </summary>
    /// 
    [System.Serializable]
public class CardData
{
    public Texture2D CardTexture;   // Card image
    public GameObject CardPrefab;   // Object to spawn when played
    public int EnergyCost;          // Energy needed to play
}
public void PlayCard(int slotIndex, string currentPlayer)
{
    RawImage[] holders = currentPlayer == "Player1" ? CardHolder1 : CardHolder1p2;
    int playerEnergy = currentPlayer == "Player1" ? Player1Energy : Player2Energy;
    
    Texture2D selectedTexture = holders[slotIndex].texture as Texture2D;
    if (selectedTexture == null || selectedTexture == BackCardTexture) return;

    if (MasterCardDict.TryGetValue(selectedTexture, out GameObject prefab))
    {
        CardData card = System.Array.Find(MasterCardDeck, c => c.CardTexture == selectedTexture);
        if (card != null && playerEnergy >= card.EnergyCost)
        {
            if (currentPlayer == "Player1") Player1Energy -= card.EnergyCost;
            else Player2Energy -= card.EnergyCost;

            UpdateEnergyUI();
            if (prefab != null) Instantiate(prefab, Vector3.zero, Quaternion.identity);
            holders[slotIndex].texture = BackCardTexture;
            Debug.Log($"{currentPlayer} played card: {selectedTexture.name}");
        }
        else
        {
            Debug.Log($"{currentPlayer} does not have enough energy to play this card.");
        }
    }
}


void UpdateEnergyUI()
{
    energyText1.text = Player1Energy.ToString();
    energyText2.text = Player2Energy.ToString();
}
void InitializeCards()
{
   
    MasterCardDict.Clear();
    foreach (var card in MasterCardDeck)
    {
        if (card != null && card.CardTexture != null)
            MasterCardDict[card.CardTexture] = card.CardPrefab;
    }

    for (int i = 0; i < CardHolder1.Length; i++)
    {
        if (i < MasterCardDeck.Length)
            CardHolder1[i].texture = MasterCardDeck[i].CardTexture;
        else
            CardHolder1[i].texture = BackCardTexture; 
    }

    
    for (int i = 0; i < CardHolder1p2.Length; i++)
    {
        int deckIndex = i + CardHolder1.Length;

        if (deckIndex < MasterCardDeck.Length)
            CardHolder1p2[i].texture = MasterCardDeck[deckIndex].CardTexture;
        else
            CardHolder1p2[i].texture = BackCardTexture;
    }
}





/// <summary>
/// Class representing a player's deck.
/// </summary>

    private bool isParitySelected = false;

    private Queue<string> turnQueue = new Queue<string>(new[] { "Player1", "Player2" });
    private string currentPlayer;

    private int Player2Energy = 0;
    private int Player1Energy = 0;
    private int Player1Charge = 0;
    private int Player2Charge = 0;


   public void SelectEven()
{
    Pairaity = true;   // TRUE = EVEN
    isParitySelected = true;
    Debug.Log("Selected Parity: EVEN");
}

public void SelectOdd()
{
    Pairaity = false;  // FALSE = ODD
    isParitySelected = true;
    Debug.Log("Selected Parity: ODD");
}

void CheckParityAfterRoll()
{
    bool isEven = (DiceRoll % 2 == 0);  
    bool isMatch = (Pairaity == isEven);

    if (isMatch)
    {
        Debug.Log("Parity matched! Charge +1");

        if (currentPlayer == "Player1")
        {
            int charge = Player1Charge;

            if (charge < 3)
            {
                charge++;
                Player1Charge = charge;
                Displayp1charge.text = charge.ToString();
            }
        }
        else if (currentPlayer == "Player2")
        {
            int charge = Player2Charge;

            if (charge < 3)
            {
                charge++;
                Player2Charge = charge;
                Displayp2charge.text = charge.ToString();
            }
            
        }
    }
    else
    {
        Debug.Log("Parity NOT matched.");
    }
}

void UseCharge(int amount)
{
    if (currentPlayer == "Player1")
    {
        if (Player1Charge >= amount)
        {
            Player1Charge -= amount;                           
            Displayp1charge.text = Player1Charge.ToString();   
            Debug.Log("Player1 used " + amount + " charge");
        }
        else
        {
            Debug.Log("Player1 does not have enough charge");
        }
    }
    else 
    {
        if (Player2Charge >= amount)
        {
            Player2Charge -= amount;                           
            Displayp2charge.text = Player2Charge.ToString();   
            Debug.Log("Player2 used " + amount + " charge");
        }
        else
        {
            Debug.Log("Player2 does not have enough charge");
        }
    }
}

 
    public void RollEnergy()
{
    
    if (!isParitySelected)
    {
        Debug.Log("No new parity selected — using last selected value: " + (Pairaity ? "Even" : "Odd"));
    }

    DiceRoll = Random.Range(1, 11);
    rollResultText.text = DiceRoll.ToString();

    if (currentPlayer == "Player1")
        AddEnergy_Player1(DiceRoll);
    else
        AddEnergy_Player2(DiceRoll);

    CheckParityAfterRoll();
}



public void DrawCard()
{
    if (currentPlayer == "Player1")
    {
        DrawCardForPlayer(CardTextureP1, CardHolder1);
    }
    else if (currentPlayer == "Player2")
    {
        DrawCardForPlayer(CardTextureP2, CardHolder1p2);
    }
}



private void DrawCardForPlayer(Texture2D[] deck, RawImage[] holders)
{
    if (deck.Length == 0 || holders.Length == 0) return;

    int cardIndex = Random.Range(0, deck.Length);
    Texture2D selectedCard = deck[cardIndex];
    
    bool cardDrawn = false;
    for (int i = 0; i < holders.Length; i++)
    {
        if (holders[i].texture == BackCardTexture || holders[i].texture == null)
        {
            holders[i].texture = selectedCard;
            Debug.Log(currentPlayer + " drew card: " + selectedCard.name + " into slot " + i);
            cardDrawn = true;
            break;
        }
    }

    if (!cardDrawn)
        Debug.Log($"{currentPlayer}'s hand is full! Cannot draw a card.");
}


void OnButtonClick()
{
    RollEnergy();

    turnQueue.Enqueue(turnQueue.Dequeue());
    currentPlayer = turnQueue.Peek();
    turnText.text = "Turn: " + currentPlayer;
   



}
private GameObject SpawnAtMouse(GameObject prefab)
{
    Camera cam = Camera.main;

    
    Vector2 mousePos = UnityEngine.InputSystem.Mouse.current.position.ReadValue();

    Ray ray = cam.ScreenPointToRay(mousePos);

    if (Physics.Raycast(ray, out RaycastHit hit, 1000f))
    {
        Vector3 spawnPos = hit.point;
        spawnPos.y += 1f; 

        GameObject obj = Instantiate(prefab, spawnPos, Quaternion.identity);

        
        DragDrop drag = obj.GetComponent<DragDrop>();
        if (drag != null)
            drag.BeginDragImmediately();

        return obj;
    }

  
    return Instantiate(prefab);
}
public void OnCardHolderClicked(int index, string player)
{
    RawImage[] holders = player == "Player1" ? CardHolder1 : CardHolder1p2;

    Texture2D tex = holders[index].texture as Texture2D;

    if (tex == null || tex == BackCardTexture)
        return;

    if (MasterCardDict.TryGetValue(tex, out GameObject prefab))
    {
       
        SpawnAtMouse(prefab);

        
        holders[index].texture = BackCardTexture;
    }
    else
    {
        Debug.Log("Prefab not found for card texture: " + tex);
    }
}

 
    void AddEnergy_Player1(int amount)
    {
        Player1Energy += amount;
        energyText1.text = Player1Energy.ToString();
    }

    void AddEnergy_Player2(int amount)
    {
        Player2Energy += amount;
        energyText2.text = Player2Energy.ToString();
    }
public void OnCardButtonClicked_Player1(int slotIndex)
{
    OnCardHolderClicked(slotIndex, "Player1");
}

public void OnCardButtonClicked_Player2(int slotIndex)
{
    OnCardHolderClicked(slotIndex, "Player2");
}

   
    void Start()
    {

        
        InitializeCards();

        
        currentPlayer = turnQueue.Peek();
        turnText.text = "Turn: " + currentPlayer;

        rollButton.onClick.AddListener(OnButtonClick);





      
        ParityEven.onClick.AddListener(SelectEven);
        ParityOdd.onClick.AddListener(SelectOdd);
        Use1Charge.onClick.AddListener(() => UseCharge(1));
        Use2Charge.onClick.AddListener(() => UseCharge(2));
        Use3Charge.onClick.AddListener(() => UseCharge(3));
      
    }
}
