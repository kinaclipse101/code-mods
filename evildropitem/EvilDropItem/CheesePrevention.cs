using System.Collections.Generic;
using RoR2;
using PickupPickerController = On.RoR2.PickupPickerController;
using PurchaseInteraction = On.RoR2.PurchaseInteraction;

namespace EvilDropItem;

public static class CheesePrevention
{
    public static List<GenericPickupController> thrownPickups = [];
    
    public static void Hooks()
    {
        On.RoR2.GenericPickupController.CreatePickup += GenericPickupControllerOnCreatePickup;
        On.RoR2.GenericPickupController.OnDisable += GenericPickupControllerOnOnDisable;
        
        On.RoR2.PickupPickerController.OnInteractionBegin += PickupPickerControllerOnOnInteractionBegin;
        On.RoR2.PurchaseInteraction.OnInteractionBegin += PurchaseInteractionOnOnInteractionBegin;
    }

    private static void PurchaseInteractionOnOnInteractionBegin(PurchaseInteraction.orig_OnInteractionBegin orig, RoR2.PurchaseInteraction self, Interactor activator)
    {
        if (self.displayNameToken.StartsWith("DUPLICATOR") && !Configs.cheatPrinters.Value ||
            self.displayNameToken.StartsWith("BAZAAR_CAULDRON") && !Configs.cheatCauldrons.Value)
        {
            if (PickupAlive())
                return;
        }
        
        orig(self, activator);
    }

    private static void PickupPickerControllerOnOnInteractionBegin(PickupPickerController.orig_OnInteractionBegin orig, RoR2.PickupPickerController self, Interactor activator)
    {
        if (!Configs.cheatScrappers.Value && PickupAlive())
            return;
        
        orig(self, activator);
    }

    private static void GenericPickupControllerOnOnDisable(On.RoR2.GenericPickupController.orig_OnDisable orig, GenericPickupController self)
    {
        orig(self);

        thrownPickups.Remove(self);
    }

    private static GenericPickupController GenericPickupControllerOnCreatePickup(On.RoR2.GenericPickupController.orig_CreatePickup orig, ref GenericPickupController.CreatePickupInfo createpickupinfo)
    {
        GenericPickupController pickupController = orig(ref createpickupinfo);
            
        if (createpickupinfo.artifactFlag == (GenericPickupController.PickupArtifactFlag)(-1225))
        {
            thrownPickups.Add(pickupController);
        }

        return pickupController;
    }

    private static void CleanupList()
    {
        List<GenericPickupController> list = [];
        foreach (var pickup in thrownPickups)
        {
            if(pickup)
                list.Add(pickup);
        }
        thrownPickups = list;
    }
    
    private static bool PickupAlive()
    {
        CleanupList();

        if (thrownPickups.Count <= 0) return false;
        
        Chat.SendBroadcastChat(new Chat.SimpleChatMessage()
        {
            baseToken = Configs.FUCKING.Value ? 
                "<style=cWorldEvent>grrr stop trying to <style=cIsHealth>cheat</style> and pick up your <style=cIsUtility>FUCKINGs items</style> ,..,</style>" : 
                "<style=cWorldEvent>grrr stop trying to <style=cIsHealth>cheat</style> and pick up your <style=cIsUtility>freakings items</style> ,..,</style>" 
        });
        
        return true;
    }
}