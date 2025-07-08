using System;
using AYellowpaper.SerializedCollections;
using Managers;
using UI.Elements;
using UnityEngine;
using Utils;


public enum ItemType
{
    Change, Attach, AddTime, Remove , None
}
public class ItemController : MonoBehaviour
{
    [SerializeField] private SerializedDictionary<ItemType, ItemButton>  ItemButtons = new ();
    [SerializeField] private ItemData itmData;

    private SerializedDictionary<ItemType, int>  _itemDict =  new ();
    
    private void Awake()
    {
        foreach (var pair in ItemButtons)
        {
            pair.Value.OnItemButtonClicked +=  UseItem;
        }
    }

    private void AddItem(ItemType itemType)
    {        
        if (_itemDict.ContainsKey(itemType))
        {
            _itemDict[itemType]++;
            SetItemNum(itemType);
        }
    }

    private void UseItem(ItemType itemType)
    { 
        if (_itemDict.ContainsKey(itemType))
        {
            if (_itemDict[itemType] == 0) return;
            
            _itemDict[itemType]--;
            
            EventManager.Instance.TriggerEvent(GameEvents.ItemUsed, itemType);
            SetItemNum(itemType);
        }
    }

    private void SetItemNum(ItemType itemType)
    {
        if (ItemButtons.TryGetValue(itemType, out var button))
        {
            button.SetItemNum(_itemDict[itemType]);
        }
    }

    public void Initialize()
    {
        foreach (var pair in itmData.itemDict)
        {
            _itemDict[pair.Key] = pair.Value;
            SetItemNum(pair.Key);
        }
    }
}
