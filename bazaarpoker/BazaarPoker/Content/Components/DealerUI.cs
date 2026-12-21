using System;
using System.Linq;
using BazaarPoker.Content.EntityStates;
using RoR2;
using RoR2.UI;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace BazaarPoker.Components;

public class DealerUI : MonoBehaviour
{
    public GameObject cardsUI;
    public GameObject lobbyLayer;
    public GameObject handLayer;
    public GameObject pokerLayer;
    public DealerStorage dealerStorage;

    public void OnEnable()
    {
        cardsUI = new GameObject("CardsUI");
        cardsUI.transform.SetParent(HUD.instancesList[0].mainContainer.transform);
        cardsUI.transform.localPosition = Vector3.zero;
        cardsUI.transform.localScale = Vector3.one;
        lobbyLayer = new GameObject("LobbyLayer");
        lobbyLayer.transform.SetParent(cardsUI.transform);
        lobbyLayer.transform.localPosition = Vector3.zero;
        lobbyLayer.transform.localScale = Vector3.one;
        handLayer = new GameObject("HandLayer");
        handLayer.transform.SetParent(cardsUI.transform);
        handLayer.transform.localPosition = Vector3.zero;
        handLayer.transform.localScale = Vector3.one;
        pokerLayer = new GameObject("PokerLayer");
        pokerLayer.transform.SetParent(cardsUI.transform);
        pokerLayer.transform.localPosition = Vector3.zero;
        pokerLayer.transform.localScale = Vector3.one;

        RectTransform rectTransform = cardsUI.AddComponent<RectTransform>();
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.sizeDelta = Vector2.zero;
        rectTransform.anchoredPosition = Vector2.zero;
        
        //cardsUI.AddComponent<Image>();
        //cardsUI.GetComponent<Image>().sprite = Resources.Load<Sprite>("textures/itemicons/texBearIcon");
        
        //open cursor
        MPEventSystemProvider eventProvider = cardsUI.AddComponent<MPEventSystemProvider>();
        cardsUI.AddComponent<MPEventSystemLocator>().eventSystemProvider = cardsUI.GetComponent<MPEventSystemProvider>();
        eventProvider.eventSystem = MPEventSystemManager.kbmEventSystem;
        cardsUI.AddComponent<CursorOpener>();
        
        //lobby layer
        GameObject buttonPrefab = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPaths.Version_1_35_0.RoR2_Base_UI.GenericMenuButton_prefab).WaitForCompletion();
        
        GameObject startButton = Instantiate(buttonPrefab, lobbyLayer.transform);
        startButton.GetComponent<RectTransform>().localPosition = new Vector3(0, 30, 0);
        HGButton startHGButton = startButton.GetComponent<HGButton>();
        startHGButton.onClick.AddListener(OnStartPressed);
        startHGButton.gameObject.transform.Find("ButtonText").GetComponent<HGTextMeshProUGUI>().text = "start ,.,.";
        
        GameObject exitButton = Instantiate(buttonPrefab, lobbyLayer.transform);
        exitButton.GetComponent<RectTransform>().localPosition = new Vector3(0, -30, 0);
        HGButton exitHGButton = exitButton.GetComponent<HGButton>();
        exitHGButton.onClick.AddListener(OnExitPressed);
        exitHGButton.gameObject.transform.Find("ButtonText").GetComponent<HGTextMeshProUGUI>().text = "exit ,.,.";
        
        //hand layer
        GameObject swapButton = Instantiate(buttonPrefab, pokerLayer.transform);
        swapButton.GetComponent<RectTransform>().localPosition = new Vector3(-200, -100, 0);
        HGButton swapHGButton = swapButton.GetComponent<HGButton>();
        swapHGButton.onClick.AddListener(OnSwapPressed);
        swapHGButton.gameObject.transform.Find("ButtonText").GetComponent<HGTextMeshProUGUI>().text = "swap ,.,.";
        
        GameObject playButton = Instantiate(buttonPrefab, pokerLayer.transform);
        playButton.GetComponent<RectTransform>().localPosition = new Vector3(200, -100, 0);
        HGButton playHGButton = playButton.GetComponent<HGButton>();
        playHGButton.onClick.AddListener(OnPlayPressed);
        playHGButton.gameObject.transform.Find("ButtonText").GetComponent<HGTextMeshProUGUI>().text = "play ,.,.";
    }
    
    public void OnSwapPressed()
    {
        if (!dealerStorage.deckController.hasSwapped)
        {
            dealerStorage.dealerEsm.SetNextState(new DealerPokerSwap());
        }
    }
    
    public void OnPlayPressed()
    {
        dealerStorage.dealerEsm.SetNextState(new DealerPokerPlay());
    }

    //maybe make this rpc w
    public void OnStartPressed()
    {
        dealerStorage.dealerEsm.SetNextState(new DealerPokerStartup());
    }
    
    public void OnExitPressed()
    {
        dealerStorage.RemovePlayer(gameObject.GetComponent<CharacterBody>());
    }

    public void OnDisable()
    {
        Destroy(cardsUI);
    }
}