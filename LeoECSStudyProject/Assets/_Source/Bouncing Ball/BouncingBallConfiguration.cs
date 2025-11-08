using System;
using UnityEngine;

[Serializable]
public class BouncingBallConfiguration
{
    [field: SerializeField] public float ForwardSpeed { get; private set; }
    [field: SerializeField] public float SidewaysSpeed { get; private set; }
    [field: SerializeField] public float Amplitude { get; private set; }
}