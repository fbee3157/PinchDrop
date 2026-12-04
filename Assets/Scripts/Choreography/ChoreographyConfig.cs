using UnityEngine;

namespace PinchDrop.Choreography
{
    /// <summary>Timing and gesture thresholds ported from upstream CFG. Units: meters, seconds.</summary>
    public static class ChoreographyConfig
    {
        public const float ScreenWidthMM = 69f;
        public const float PinchIn = 0.030f;
        public const float PinchOut = 0.050f;
        public const float HandGrace = 0.16f;
        public const float ImageGrace = 0.26f;
        public const int PhotoRows = 96;
        public const float PhotoLock = 0.24f;
        public const float PhotoPeel = 0.57f;
        public const float PhotoTransit = 1.83f;
        public const int MaxParticles = 20000;
        public const float ReceiptPause = 0.14f;
        public const float MinimumHold = 0.24f;
        public const float RevealSeconds = 1.95f;
        public const float FinalDistance = 0.36f;
        public const float FinalScale = 0.86f;
        public const int WorldPointBudget = 650000;
        public const int SeedParticles = 440;
        public const int CollectEvery = 22;
        public const float SeedScatterSeconds = 0.74f;
        public const float SourceLift = 0.0012f;
    }
}
