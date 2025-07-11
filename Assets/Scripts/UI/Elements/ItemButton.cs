using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Elements
{
    public class ItemButton : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] private Button itemButton;
        [SerializeField] private TMP_Text itemNumText;
        
        [Header("Data")]
        [SerializeField] private ItemType itemType;
        
        public Action<ItemType> OnItemButtonClicked;

        private void Start()
        {
            itemButton.onClick.AddListener(OnItemButtonClick);
        }

        private void OnItemButtonClick()
        {
            OnItemButtonClicked?.Invoke(itemType);
        }
        
        private void SetButtonActive(bool active)
        {
            itemButton.interactable = active;
        }

        public void SetItemNum(int num)
        {
            //SetButtonActive(num != 0);
            itemNumText.text = num.ToString();
        }
    }
}