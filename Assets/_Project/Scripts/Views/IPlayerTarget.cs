using UnityEngine;

public interface IPlayerTarget 
{
    Vector3 Position { get; }
    HitReceiverView HitReceiver { get; }
}