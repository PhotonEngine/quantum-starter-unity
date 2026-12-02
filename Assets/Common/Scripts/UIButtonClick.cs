using UnityEngine;
using UnityEngine.UI;

namespace Starter
{
    /// <summary>
    /// Plays a click sound when the button on the same GameObject is clicked.
    /// The default sound is assigned in the script import settings, so it is filled in automatically when the component is added in the Editor.
    /// All buttons share one AudioSource that survives scene loads, so the sound is not cut off
    /// when the click loads another scene or hides the button.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class UIButtonClick : MonoBehaviour
    {
        public AudioClip ClickSound;
        [Range(0f, 1f)]
        public float Volume = 1f;

        private static AudioSource _audioSource;

        private void Awake()
        {
            GetComponent<Button>().onClick.AddListener(PlayClickSound);
        }

        private void PlayClickSound()
        {
            if (ClickSound == null)
                return;

            if (_audioSource == null)
            {
                var audioObject = new GameObject(nameof(UIButtonClick));
                DontDestroyOnLoad(audioObject);

                _audioSource = audioObject.AddComponent<AudioSource>();
                _audioSource.playOnAwake = false;
            }

            _audioSource.PlayOneShot(ClickSound, Volume);
        }
    }
}
