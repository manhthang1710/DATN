

using System;
using Malee.List;
using UnityEngine;

namespace POPBlocks.Scripts.Popups
{
    // [CreateAssetMenu(fileName = "ShopSettings", menuName = "MENUNAME", order = 0)]
    public class ShopSettings : ScriptableObject
    {
        // [Header("Enable Unity in-app purchasing")]
        // public bool enable;
        [Reorderable(expandByDefault = true)] public ShopItems shopItems;

        // private void OnValidate()
        // {
        //     #if UNITY_EDITOR
        //     if(enable)
        //         DefineSymbolsUtils.AddSymbol("UNITY_INAPP");
        //     else
        //         DefineSymbolsUtils.DeleteSymbol("UNITY_INAPP");
        //     #endif
        // }
    }

    [Serializable]
    public class ShopItems : ReorderableArray<ShopItemData>
    {
    }

    [Serializable]
    public class ShopItemData
    {
        public string productID;
        public ShopItemType shopItemType;
        public IAPBundle bundle;
    }
    
    [Serializable]
    public enum ShopItemType
    {
        Consumable,
        NonConsumable,
        Subscription
    }

    [Serializable]
    public class IAPBundle
    {
        public string displayName;
        public float price;
        public string offerText;
        
        public BoosterItemBundle coins;
        public BoosterItemBundle rocket;
        public BoosterItemBundle bomb;
        public BoosterItemBundle disco;
        public BoosterItemBundle hammer;
        public BoosterItemBundle boxingGlove;
        public BoosterItemBundle anvil;
        public BoosterItemBundle random;
    }

    [Serializable]
    public class BoosterItemBundle
    {
        public int value;
        public Sprite icon;
    }
}