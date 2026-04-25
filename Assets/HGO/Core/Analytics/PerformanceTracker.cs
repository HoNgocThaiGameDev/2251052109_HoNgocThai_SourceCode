using UnityEngine;
using HGO;

namespace HGO.Core.Analytics
{
    /// <summary>
    /// Tracks FPS and System Memory usage during gameplay.
    /// Logs data to Firebase when the object is destroyed (Level End).
    /// </summary>
    public class PerformanceTracker : MonoBehaviour
    {
        private float _accumulatedFps = 0f;
        private int _framesCount = 0;
        private float _minFps = 999f;
        private float _timeSinceLastSample = 0f;
        private const float SampleRate = 0.5f; // Sample every 0.5s to save performance

        private void Update()
        {
            _timeSinceLastSample += Time.deltaTime;
            _framesCount++;

            // Calculate instantaneous FPS
            float currentFps = 1.0f / Time.unscaledDeltaTime;

            // Track Min FPS (ignore initial lag spikes by waiting 2 seconds)
            if (Time.timeSinceLevelLoad > 2.0f) 
            {
                if (currentFps < _minFps) _minFps = currentFps;
            }

            if (_timeSinceLastSample >= SampleRate)
            {
                 // We don't average every frame to avoid overflow, just accumulate periodically if needed
                 // But for simplicity, let's keep a running average of "samples"
            }
            
            _accumulatedFps += currentFps;
        }

        private bool _reported = false;

        public void ReportAndDestroy()
        {
            if (_reported) return;
            _reported = true;

            if (_framesCount == 0) 
            {
               Destroy(this);
               return;
            }

            float avgFps = _accumulatedFps / _framesCount;
            int systemRam = SystemInfo.systemMemorySize;
            string deviceModel = SystemInfo.deviceModel;

            // Ensure valid data
            if (_minFps > 999f) _minFps = avgFps;

#if FIREBASE
            FirebaseAnalyticsHandler.LogPerformance(avgFps, _minFps, systemRam, deviceModel);
#endif
            // Only destroy if this method was called manually (not via OnDestroy)
            if (this != null && gameObject != null)
                Destroy(this);
        }

        private void OnDestroy()
        {
            if (!_reported)
            {
                _reported = true;
                if (_framesCount > 0)
                {
                    float avgFps = _accumulatedFps / _framesCount;
                    int systemRam = SystemInfo.systemMemorySize;
                    string deviceModel = SystemInfo.deviceModel;
                    if (_minFps > 999f) _minFps = avgFps;

#if FIREBASE
                    FirebaseAnalyticsHandler.LogPerformance(avgFps, _minFps, systemRam, deviceModel);
#endif
                }
            }
        }
    }
}
