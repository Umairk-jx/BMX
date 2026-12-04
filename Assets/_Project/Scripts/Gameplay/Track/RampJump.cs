using UnityEngine;

namespace BMX.Gameplay.Track
{
    /// <summary>One planned jump: climb the ramp face to the lip, then fly an arc back down to the track.
    /// Distances are measured along the track from the ramp start.</summary>
    public readonly struct RampJump
    {
        private const float SlopeSampleStep = 0.1f;
        private const int ApexSamples = 16;

        private readonly AnimationCurve _arc;

        public readonly float FaceLength;
        public readonly float LipHeight;
        public readonly float FlightDistance;
        public readonly float ArcHeight;
        public readonly float Speed;
        public readonly bool StuntEnabled;

        public RampJump(AnimationCurve arc, float faceLength, float lipHeight, float flightDistance, float arcHeight, float speed, bool stuntEnabled)
        {
            _arc = arc;
            FaceLength = faceLength;
            LipHeight = lipHeight;
            FlightDistance = flightDistance;
            ArcHeight = arcHeight;
            Speed = speed;
            StuntEnabled = stuntEnabled;
        }

        public float TotalLength => FaceLength + FlightDistance;
        public float Airtime => FlightDistance / Speed;

        /// <summary>Highest point of the flight above the track (m), sampled along the arc. No allocation.</summary>
        public float ApexHeight
        {
            get
            {
                float apex = LipHeight;
                for (int i = 0; i < ApexSamples; i++)
                {
                    float height = HeightAt(FaceLength + FlightDistance * i / ApexSamples);
                    if (height > apex) apex = height;
                }

                return apex;
            }
        }

        public bool IsPastLip(float distance) => distance >= FaceLength;

        public float HeightAt(float distance)
        {
            if (distance <= 0f || distance >= TotalLength) return 0f;
            if (distance < FaceLength) return LipHeight * distance / FaceLength;

            float t = (distance - FaceLength) / FlightDistance;
            return Mathf.Lerp(LipHeight, 0f, t) + ArcHeight * _arc.Evaluate(t);
        }

        public float SlopeAt(float distance) =>
            (HeightAt(distance + SlopeSampleStep) - HeightAt(distance)) / SlopeSampleStep;
    }
}
