using System;
using UnityEngine;

namespace OzReview.GM024
{
    [Serializable]
    public class RoomData
    {
        [Min(1)] public int spawnCount = 1;
        [Min(1)] public int health = 30;
        [Min(1)] public int attack = 5;
        [Min(0.1f)] public float speed = 2f;
        [Min(0.1f)] public float size = 1f;
        [Min(0.1f)] public float agentRadius = 0.4f;
        [Min(0.1f)] public float agentHeight = 2f;
    }
}
