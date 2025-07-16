using UnityEngine;

namespace Utils
{
    public class SoundEventInvoker : MonoBehaviour
    {
        public void PlaySfx(Constants.SoundName soundName)
        {
            SoundManager.Instance.PlaySfx(soundName);
        }
    }
}