using UnityEngine;
using UnityEngine.UI;

namespace UI.Elements
{
    public class SoundButton : Button
    {
        [SerializeField] private string soundName = "";
        
        protected override void Awake()
        {
            base.Awake();
            onClick.AddListener(PlaySound);
        }
        
        private void PlaySound()
        {
            if (!string.IsNullOrEmpty(soundName))
            {
                SoundManager.Instance.PlaySfx(soundName);
            }
        }
        
        protected override void OnDestroy()
        {
            onClick.RemoveListener(PlaySound);
            base.OnDestroy();
        }
    }
}