using R2API.Networking;
using R2API.Networking.Interfaces;
using RoR2;
using RoR2.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

namespace EvilDropItem;

public class ItemIconClicked : MonoBehaviour, IPointerDownHandler
{
    private ItemIcon itemIcon;
    private ItemIndex itemIndex;
    
    public void OnPointerDown(PointerEventData eventData)
    {
        itemIcon = GetComponent<ItemIcon>();
        if(itemIcon)
            itemIndex = itemIcon.itemIndex;
        if (itemIndex == ItemIndex.None) return;

        Log.Debug($"cliked on {ItemCatalog.GetItemDef(itemIndex).nameToken} ");
        
        CharacterBody holderBody = transform.GetParent()?.gameObject.GetComponent<RoR2.UI.ItemInventoryDisplay>()?._characterBody;
        if (!holderBody) return;

        if (holderBody.inventory.GetItemCountPermanent(itemIndex) <= 0) return;
        
        //Log.Debug($"holder body {holderBody.baseNameToken}");
        var localBody = LocalUserManager.GetFirstLocalUser()?.cachedBody;
        if (!localBody) return;
        
        //send a server request here with the item index as an int and the body netid

        if (localBody == holderBody)
        {
            new RequestChefMessage(holderBody.networkIdentity, (int)itemIndex).Send(NetworkDestination.Server);
            //NetworkThings.instance.TakeItem(holderBody.gameObject, (int)itemIndex);
        }
    }
}

public class RequestChefMessage : INetMessage
{
    NetworkIdentity playerNetID;
    int itemIndex;
    
    public RequestChefMessage()
    {
    }
    
    public RequestChefMessage(NetworkIdentity netID, int itemIndex)
    {
        playerNetID = netID;
        this.itemIndex = itemIndex;
    }

    public void Deserialize(NetworkReader reader)
    {
        playerNetID = reader.ReadNetworkIdentity();
        itemIndex = reader.ReadInt32();
    }

    public void OnReceived()
    {
        CharacterBody characterBody = playerNetID.GetComponent<CharacterBody>();
        ItemIndex itemIndex = (ItemIndex)this.itemIndex;
        
        ItemDef itemDef = ItemCatalog.GetItemDef(itemIndex);
        if (Configs.blacklistTiers.Contains(itemDef.tier))
        {
            Chat.SendBroadcastChat(new Chat.SimpleChatMessage()
            {
                baseToken = "<style=cWorldEvent>you cant <style=cIsHealth>throw that one</style>,,.,.. <style=cIsUtility>idot</style> ,..,</style>"
            });

            return;
        }
        
        ItemThrowStorageNetworked throwStorageNetworked = characterBody.master.gameObject.GetComponent<ItemThrowStorageNetworked>();
        throwStorageNetworked.itemIndexes.Add((int)itemIndex);

        //Log.Debug(playerNetID);
        //new SpawnChefTableMessage(playerNetID).Send(NetworkDestination.Clients); 
        characterBody.inventory.RemoveItemPermanent(itemIndex);
    }

    public void Serialize(NetworkWriter writer)
    {
        writer.Write(playerNetID);
        writer.Write(itemIndex);
    }
}

public class SpawnChefTableMessage : INetMessage
{
    NetworkIdentity playerNetID;

    public SpawnChefTableMessage()
    {
    }

    public SpawnChefTableMessage(NetworkIdentity playerNetID)
    {
        this.playerNetID = playerNetID;
    }

    public void Deserialize(NetworkReader reader)
    {
        playerNetID = reader.ReadNetworkIdentity();
    }

    public void OnReceived()
    {
        Log.Debug("SpawnChefTableMessage Called...");
        
        var characterBody = playerNetID.GetComponent<CharacterBody>();
        var throwStorage = characterBody.master.gameObject.GetComponent<ItemThrowStorageNetworked>();
        
        if(characterBody.skillLocator.primary.skillDef != EvilDropItem.primaryThrowItemDefOverride)
            characterBody.skillLocator.primary.SetSkillOverride(null, EvilDropItem.primaryThrowItemDefOverride, GenericSkill.SkillOverridePriority.Contextual);
        
        characterBody.skillLocator.primary.maxStock = throwStorage.itemIndexes.Count;
        characterBody.skillLocator.primary.baseStock = throwStorage.itemIndexes.Count;
        characterBody.skillLocator.primary.stock = throwStorage.itemIndexes.Count;
        characterBody.skillLocator.primary.skillDef.baseMaxStock = throwStorage.itemIndexes.Count;
    }

    public void Serialize(NetworkWriter writer)
    {
        writer.Write(playerNetID);
    }
}