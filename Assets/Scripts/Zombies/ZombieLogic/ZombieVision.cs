using System;
using UnityEngine;

public class ZombieVision : MonoBehaviour
{
    private ZombieEvents events;
    private ZombieDetectionRange detection;

    public void Initialize(ZombieEvents zombieEvents, ZombieDetectionRange zombieDetection)
    {
        events = zombieEvents;
        detection = zombieDetection;
        detection.playerDetectionChanged += PlayerDetectionChanged;
    }

    private void PlayerDetectionChanged(Player player) 
        => events.RaiseOnPlayerVisibilityChanged(player);

    private void OnDestroy()
    {
        if (detection != null)
            detection.playerDetectionChanged -= PlayerDetectionChanged;
    }
}
