using BMX.Gameplay.Input;
using BMX.Gameplay.Nitro;
using BMX.Gameplay.Stunts;
using BMX.Gameplay.Track;
using UnityEngine;

namespace BMX.Gameplay.Bikes
{
    public sealed class BikeContext
    {
        public BikeContext(
            TrackPath track, IRiderInput input, BikeMotor motor, BikeSteering steering,
            NitroTank nitro, INitroTrigger nitroTrigger, NitroSettings nitroSettings, StuntController stunts,
            float startDistance)
        {
            Track = track;
            Input = input;
            Motor = motor;
            Steering = steering;
            Nitro = nitro;
            NitroTrigger = nitroTrigger;
            NitroSettings = nitroSettings;
            Stunts = stunts;
            Distance = startDistance;
        }

        public TrackPath Track { get; }
        public IRiderInput Input { get; }
        public BikeMotor Motor { get; }
        public BikeSteering Steering { get; }
        public NitroTank Nitro { get; }
        public INitroTrigger NitroTrigger { get; }
        public NitroSettings NitroSettings { get; }
        public StuntController Stunts { get; }
        public float Distance { get; private set; }
        public float Height { get; private set; }
        public float Pitch { get; private set; }

        public void Advance(float delta) => Distance = Mathf.Min(Distance + delta, Track.Length);

        public void SetAirPose(float height, float pitch)
        {
            Height = height;
            Pitch = pitch;
        }

        public void ResetTo(float distance, float lateral)
        {
            Distance = Mathf.Clamp(distance, 0f, Track.Length);
            SetAirPose(0f, 0f);
            Motor.Reset();
            Steering.Reset(lateral);
            Nitro.Refill();
            Stunts.Reset();
        }
    }
}
