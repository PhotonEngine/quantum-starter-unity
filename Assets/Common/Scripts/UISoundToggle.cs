using UnityEngine;
using UnityEngine.UI;

namespace Starter
{
    /// <summary>
    /// Turns all game sounds (music, effects, UI clicks) on and off when the button on the same GameObject is clicked.
    /// Sound is muted globally through AudioListener.volume and the choice is saved in PlayerPrefs.
    /// SoundOnGroup and SoundOffGroup are switched to show the current state.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class UISoundToggle : MonoBehaviour
    {
        public GameObject SoundOnGroup;
        public GameObject SoundOffGroup;

        private const string SoundEnabledKey = "SoundEnabled";

        public void ToggleSound()
        {
            EnableSound(AudioListener.volume == 0f);
        }

        private void Awake()
        {
            GetComponent<Button>().onClick.AddListener(ToggleSound);

            // Apply the saved setting (every scene has a sound button, so it is applied on each scene load)
            EnableSound(PlayerPrefs.GetInt(SoundEnabledKey, 1) > 0);
        }

        private void EnableSound(bool value)
        {
            AudioListener.volume = value ? 1f : 0f;
            SoundOnGroup.SetActive(value);
            SoundOffGroup.SetActive(value == false);

            PlayerPrefs.SetInt(SoundEnabledKey, value ? 1 : 0);
        }
    }
}
