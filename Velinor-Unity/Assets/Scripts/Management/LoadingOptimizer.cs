using UnityEngine;

namespace Velinor.Management
{
    /// <summary>
    /// Provides methods to temporarily optimize Unity's background loading settings
    /// for faster scene transitions and asset loading.
    /// </summary>
    public static class LoadingOptimizer
    {
        // Standard "restored" values for the project
        private const ThreadPriority NormalPriority = ThreadPriority.BelowNormal;
        private const int NormalTimeSlice = 2;
        private const int NormalBufferSize = 16;

        // Boosted values for active loading
        private const ThreadPriority BoostPriority = ThreadPriority.High;
        private const int BoostTimeSlice = 10;
        private const int BoostBufferSize = 64;

        /// <summary>
        /// Boosts loading performance settings. Call before starting an async load.
        /// </summary>
        public static void Boost()
        {
            Application.backgroundLoadingPriority = BoostPriority;
            QualitySettings.asyncUploadTimeSlice = BoostTimeSlice;
            QualitySettings.asyncUploadBufferSize = BoostBufferSize;
            
            Debug.Log($"[LoadingOptimizer] Boost enabled: Priority={Application.backgroundLoadingPriority}, TimeSlice={QualitySettings.asyncUploadTimeSlice}ms, BufferSize={QualitySettings.asyncUploadBufferSize}MB");
        }

        /// <summary>
        /// Restores loading settings to standard values. Call after scene activation or loading completion.
        /// </summary>
        public static void Restore()
        {
            Application.backgroundLoadingPriority = NormalPriority;
            QualitySettings.asyncUploadTimeSlice = NormalTimeSlice;
            QualitySettings.asyncUploadBufferSize = NormalBufferSize;
            
            Debug.Log($"[LoadingOptimizer] Boost restored to defaults: Priority={Application.backgroundLoadingPriority}, TimeSlice={QualitySettings.asyncUploadTimeSlice}ms, BufferSize={QualitySettings.asyncUploadBufferSize}MB");
        }
    }
}
