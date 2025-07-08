using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Elements
{
    public class ItemButton: MonoBehaviour
    {
        [SerializeField] private Button containerButton;
        [SerializeField] private RectTransform itemPanel;

        private bool _isItemContainerOpened = false;
        private Sequence _containerSequence;

        public void Start()
        {
            containerButton.onClick.AddListener(OnContainerButtonClick);
        }

        private void OnContainerButtonClick()
        {
            if (_containerSequence != null && _containerSequence.IsActive())
            {
                _containerSequence.Kill(true);
            }
            
            Debug.Log("Click Container");
            
            _containerSequence = DOTween.Sequence();
            
            if (_isItemContainerOpened)
            {
                // Close
                _containerSequence.Append(itemPanel.DOScaleX(0f, 0.3f)).SetEase(Ease.Linear).
                    Join(itemPanel.DOScaleY(0f, 0.5f)).SetEase(Ease.InQuad);
            }
            else
            {
                // Open
                itemPanel.localScale = new Vector3(0, 0, 1);
                
                _containerSequence.Append(itemPanel.DOScaleX(1f, 0.3f)).SetEase(Ease.Linear).
                    Join(itemPanel.DOScaleY(1f, 0.5f)).SetEase(Ease.InQuad);
            }
            
            _isItemContainerOpened = !_isItemContainerOpened;
        }
    }
}