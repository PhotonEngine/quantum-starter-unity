using System.Collections;
using UnityEngine;

namespace Starter
{
    /// <summary>
    /// Plays background music that survives scene loads.
    /// Switching songs fades out the current one and then fades in the new one.
    /// The manager object is created on first use and marked with DontDestroyOnLoad.
    /// </summary>
    public class MusicManager : MonoBehaviour
    {
        /// <summary>
        /// Duration in seconds of each fade (out and in).
        /// </summary>
        public static float FadeDuration = 0.7f;

        private const float MaxFadeStepSeconds = 0.05f;

        private static MusicManager _instance;

        private AudioSource _audioSource;
        private AudioClip _targetClip;
        private Coroutine _fadeCoroutine;

        /// <summary>
        /// Fades out the current song and fades in the new one. Does nothing if the song is already playing.
        /// </summary>
        public static void Play(AudioClip clip, float volume = 1f)
        {
            if (clip == null)
            {
                Stop();
                return;
            }

            var instance = GetInstance();
            if (instance._targetClip == clip)
                return;

            instance.FadeTo(clip, volume);
        }

        /// <summary>
        /// Fades out the current song.
        /// </summary>
        public static void Stop()
        {
            if (_instance != null && _instance._targetClip != null)
            {
                _instance.FadeTo(null, 0f);
            }
        }

        private static MusicManager GetInstance()
        {
            if (_instance == null)
            {
                var gameObject = new GameObject(nameof(MusicManager));
                DontDestroyOnLoad(gameObject);

                _instance = gameObject.AddComponent<MusicManager>();
                _instance._audioSource = gameObject.AddComponent<AudioSource>();
                _instance._audioSource.playOnAwake = false;
                _instance._audioSource.loop = true;
                _instance._audioSource.priority = 0;
            }

            return _instance;
        }

        private void FadeTo(AudioClip clip, float volume)
        {
            _targetClip = clip;

            if (_fadeCoroutine != null)
            {
                StopCoroutine(_fadeCoroutine);
            }

            _fadeCoroutine = StartCoroutine(FadeCoroutine(clip, volume));
        }

        // Single coroutine (no nested ones) so StopCoroutine always cancels the whole fade.
        private IEnumerator FadeCoroutine(AudioClip clip, float volume)
        {
            if (_audioSource.isPlaying)
            {
                float startVolume = _audioSource.volume;
                for (float progress = 0f; progress < 1f; progress += GetFadeStep())
                {
                    _audioSource.volume = Mathf.Lerp(startVolume, 0f, progress);
                    yield return null;
                }

                _audioSource.Stop();
            }

            _audioSource.clip = clip;

            // New music always starts silent and fades in, also when nothing was playing before
            if (clip != null)
            {
                _audioSource.volume = 0f;
                _audioSource.Play();

                for (float progress = 0f; progress < 1f; progress += GetFadeStep())
                {
                    _audioSource.volume = Mathf.Lerp(0f, volume, progress);
                    yield return null;
                }

                _audioSource.volume = volume;
            }

            _fadeCoroutine = null;
        }

        private static float GetFadeStep()
        {
            // Unscaled time so fades also work while the game is paused (Time.timeScale = 0).
            // Clamped because the first frames after a scene load include the whole loading time,
            // which would otherwise finish the fade in a single frame.
            float deltaTime = Mathf.Min(Time.unscaledDeltaTime, MaxFadeStepSeconds);
            return FadeDuration > 0f ? deltaTime / FadeDuration : 1f;
        }
    }
}
