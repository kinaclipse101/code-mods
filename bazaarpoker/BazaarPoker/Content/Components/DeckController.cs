using System;
using System.Collections.Generic;
using RoR2;
using RoR2.UI;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace BazaarPoker.Components;

public class DeckController : MonoBehaviour
{
    public DeckController instance;
    public DealerUI dealerUI;
    public List<Card> deck = [];
    public List<GameObject> initialCardsAnim = [];
    public Dictionary<CharacterMaster, List<Card>> playerHands = []; // only should be on host
    public CharacterMaster localPlayer;
    public GameObject cardPrefab;
    private float cardOffset = 120;
    
    //poker variables (maybe put game logic in dealer entitystates ?.,,
    public bool hasSwapped;
    
    public void OnEnable()
    {
        instance = this;
        
        cardOffset = 120;
        cardPrefab = new GameObject("defaultCard");  //Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPaths.Version_1_35_0.RoR2_Base_UI.GenericMenuButton_prefab).WaitForCompletion();
        Image cardImage = cardPrefab.AddComponent<Image>();
        cardImage.sprite = Addressables.LoadAssetAsync<Sprite>(RoR2BepInExPack.GameAssetPaths.Version_1_35_0.RoR2_Base_Common.texTier1BGIcon_png).WaitForCompletion();
        cardPrefab.transform.localScale = new Vector3(1, 1.5f, 1);
        
        GameObject cardText = new GameObject("cardText");
        cardText.transform.SetParent(cardPrefab.transform);
        cardText.transform.localPosition = Vector3.zero;
        HGTextMeshProUGUI text = cardText.AddComponent<HGTextMeshProUGUI>();
        text.gameObject.GetComponent<RectTransform>().anchorMin = new Vector2(1, 0.5f);

        cardPrefab.AddComponent<CardUI>();
    }
    
    public void AddCardToPlayer(CharacterMaster player, Card card)
    {
        if (!playerHands.ContainsKey(player))
        {
            playerHands.Add(player, []);
        }

        List<Card> hand = playerHands[player];
        hand.Add(card);
        
        GameObject newCard = Instantiate(cardPrefab, dealerUI.handLayer.transform);
        newCard.transform.localPosition = new Vector3(0, 0, 0);
        
        HGTextMeshProUGUI text = newCard.transform.Find("cardText").GetComponent<HGTextMeshProUGUI>();
        text.text = card.ToString();

        CardUI cardUI = newCard.GetComponent<CardUI>();
        cardUI.card = card;
        
        card.gameObject = newCard;
        card.text = text;
        card.cardUI = cardUI;

        ReorganizeCards();
        
        //send from server to client master and card if the master is the same as localmaster add it to hand ,.
    }
    
    public void ReorganizeCards()
    {
        for (int i = 0; i < hand.Count; i++)
        {
            if (!hand[i].gameObject) continue;

            hand[i].cardUI.desiredPosition = new Vector3(-750f + i * cardOffset, -500, 0);
        }
    }
    
    public void PopulateDeck()
    {
        for (int i = 1; i < 5; i++)
        {
            for (int j = 1; j < 14; j++)
            {
                deck.Add(new Card(j, i));
            }
        }
    }

    public Card DrawCard()
    {
        if (deck.Count == 0)
        {
            PopulateDeck();
        }
        
        return deck[Random.Range(0, deck.Count)];
    }
}

public class CardUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public Card card;
    public bool focused;
    public bool selected;
    public bool descarded;
    public Vector3 desiredPosition;
    public float desiredSpeed = 5;
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        focused = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        focused = false;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        selected = !selected;
    }

    public void Update()
    {
        if (descarded)
        {
            gameObject.transform.localPosition = Vector3.Lerp(gameObject.transform.localPosition, Vector3.zero, Time.deltaTime * desiredSpeed);

            if (Vector3.Distance(gameObject.transform.localPosition, Vector3.zero) < 2f)
            {
                Destroy(gameObject);
            }
            return;
        }
        
        if (desiredPosition == Vector3.zero)
            return;
        
        if (!selected && !focused)
        {
            gameObject.transform.localPosition = Vector3.Lerp(gameObject.transform.localPosition, desiredPosition, Time.deltaTime * desiredSpeed);
        }
        
        if (selected)
        {
            gameObject.transform.localPosition = Vector3.Lerp(gameObject.transform.localPosition, new Vector3(desiredPosition.x, desiredPosition.y + 50, desiredPosition.z), Time.deltaTime * 5);
            return;
        }
        
        if (focused)
        {
            gameObject.transform.localPosition = Vector3.Lerp(gameObject.transform.localPosition, new Vector3(desiredPosition.x, desiredPosition.y + 10, desiredPosition.z), Time.deltaTime * 5);
        }
    }
}

public class Card()
{
    public Card(int num, int suite) : this()
    {
        cardNum = num;
        suit = suite;
    }
    
    public int cardNum;
    public int suit;
    public GameObject gameObject;
    public HGTextMeshProUGUI text;
    public CardUI cardUI;

    public override string ToString()
    {
        string suitName = suit switch
        {
            1 => "Clubs",
            2 => "Diamonds",
            3 => "Hearts",
            4 => "Spades",
            _ => "None"
        };

        string cardName = cardNum switch
        {
            1 => "Ace",
            11 => "Jack",
            12 => "Queen",
            13 => "King",
            _ => cardNum.ToString()
        };

        return $"{cardName} of {suitName}";
    }

    public int GetCardIndex()
    {
        return suit * cardNum;
    }
}