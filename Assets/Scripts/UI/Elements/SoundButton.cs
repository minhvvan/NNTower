using UnityEngine;
using UnityEngine.UI;

namespace UI.Elements
{
    public class SoundButton : Button
    {
        [SerializeField] private Constants.SoundName soundName;
        
        protected override void Awake()
        {
            base.Awake();
            onClick.AddListener(PlaySound);
        }
        
        private void PlaySound()
        {
            SoundManager.Instance.PlaySfx(soundName);
        }
        
        protected override void OnDestroy()
        {
            onClick.RemoveListener(PlaySound);
            base.OnDestroy();
        }
    }
}