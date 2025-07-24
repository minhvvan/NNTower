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
        
        public void SetButtonActive(bool active)
        {
            if (itemType == ItemType.Remove)
            {
                if (GameManager.Instance.GetBlockController().GetBlockCount() <= 0)
                {
                    itemButton.interactable = false;
                    return;
                }
            }
            
            itemButton.interactable = active;

            // //광고 기능 만들고 아래 기능 지우기
            // if (GameManager.Instance.GetItemController().GetItemNum(itemType) == 0)
            // {
            //     //itemButton.interactable = false;
            // }
        }

        public void SetItemNum(int num)
        {
            //SetButtonActive(num != 0);
            itemNumText.text = num.ToString();
        }
    }
}