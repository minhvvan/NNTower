using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI.Elements
{
    public class SoundButton : Button, IPointerDownHandler
    {
        [SerializeField] private Constants.SoundName soundName;
        
        private void PlaySound()
        {
            SoundManager.Instance.PlaySfx(soundName);
        }
        
        protected override void OnDestroy()
        {
            onClick.RemoveListener(PlaySound);
            base.OnDestroy();
        }

        public override void OnPointerDown(PointerEventData eventData)
        {
            base.OnPointerDown(eventData);
            PlaySound();
        }
    }
}