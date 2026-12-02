using UnityEngine;

namespace Starter
{
    /// <summary>
    /// Simple visual-only component that slowly bobs the cloud up and down to add some liveliness to the scene.
    /// </summary>
    public class Cloud : MonoBehaviour
    {
        public float Amplitude = 0.3f;
        public float Speed = 0.5f;
        [Range(0f, 1f)]
        public float SpeedVariation = 0.3f;

        private Vector3 _startPosition;
        private float _speed;
        private float _phase;

        private void Awake()
        {
            _startPosition = transform.localPosition;

            // Randomize speed and phase so the clouds do not move in sync
            _speed = Speed * Random.Range(1f - SpeedVariation, 1f + SpeedVariation);
            _phase = Random.Range(0f, 2f * Mathf.PI);
        }

        private void Update()
        {
            float offset = Mathf.Sin(Time.time * _speed + _phase) * Amplitude;
            transform.localPosition = _startPosition + new Vector3(0f, offset, 0f);
        }
    }
}
