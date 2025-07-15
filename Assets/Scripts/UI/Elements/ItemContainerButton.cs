using DG.Tweening;
using Managers;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace UI.Elements
{
    public class ItemContainerButton: MonoBehaviour
    {
        [SerializeField] private Button containerButton;
        [SerializeField] private RectTransform itemPanel;

        private bool _isItemContainerOpened = false;
        private Sequence _containerSequence;

        public void Start()
        {
            containerButton.onClick.AddListener(OnContainerButtonClick);
            EventManager.Instance.AddListener(GameEvents.ItemUsed,_ =>
            {
                CloseContainer();
                SetEnableContainerButton(false);
            });
            EventManager.Instance.AddListener(GameEvents.DropBtnClicked,() =>
            {
                CloseContainer();
                SetEnableContainerButton(false);
            });
            EventManager.Instance.AddListener(GameEvents.NewBlockSpawned,()=>
                SetEnableContainerButton(true));
        }

        private void OnContainerButtonClick()
        {
            if (_containerSequence != null && _containerSequence.IsActive())
            {
                _containerSequence.Kill(true);
            }
            
            _containerSequence = DOTween.Sequence();
            
            if (_isItemContainerOpened)
            {
                // Close
                _containerSequence.Append(itemPanel.DOScaleX(0f, 0.3f)).SetEase(Ease.Linear).
                    Join(itemPanel.DOScaleY(0f, 0.5f)).SetEase(Ease.InQuad);
                
                SoundManager.Instance.PlaySfx(Constants.SoundName.ItemContainerClose);
            }
            else
            {
                // Open
                itemPanel.localScale = new Vector3(0, 0, 1);
                
                _containerSequence.Append(itemPanel.DOScaleX(1f, 0.3f)).SetEase(Ease.Linear).
                    Join(itemPanel.DOScaleY(1f, 0.5f)).SetEase(Ease.InQuad);
                
                SoundManager.Instance.PlaySfx(Constants.SoundName.ItemContainerOpen);
            }
            
            _isItemContainerOpened = !_isItemContainerOpened;
        }

        private void CloseContainer()
        {
            if (_containerSequence != null && _containerSequence.IsActive())
            {
                _containerSequence.Kill(true);
            }
            _containerSequence = DOTween.Sequence();
            
            _containerSequence.Append(itemPanel.DOScaleX(0f, 0.3f)).SetEase(Ease.Linear).
                Join(itemPanel.DOScaleY(0f, 0.5f)).SetEase(Ease.InQuad);
            _isItemContainerOpened = false;
        }

        private void SetEnableContainerButton(bool enable)
        {
            containerButton.interactable = enable;
        }
    }
}