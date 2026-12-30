using UnityEngine;

namespace OzReview.GM025
{
    [RequireComponent(typeof(BoxCollider), typeof(Rigidbody))]
    public class WaveRoom : MonoBehaviour
    {
        [Header("룸 구성")]
        [SerializeField] Transform[] spawnPoints = new Transform[0];
        [SerializeField] GameObject exitDoor;

        [Header("몬스터 스탯")]
        [SerializeField, Min(1)] int enemyHealth = 30;
        [SerializeField, Min(1)] int attackDamage = 6;
        [SerializeField, Min(0.01f)] float attacksPerSecond = 1f;
        [SerializeField, Min(0.1f)] float moveSpeed = 2f;
        [SerializeField, Min(1f)] float sizePercent = 100f;


        BoxCollider roomBounds;
        WaveManager manager;

        public Transform[] SpawnPoints { get { return spawnPoints; } }
        public GameObject ExitDoor { get { return exitDoor; } }
        public int EnemyHealth { get { return enemyHealth; } }
        public int AttackDamage { get { return attackDamage; } }
        public float AttacksPerSecond { get { return attacksPerSecond; } }
        public float MoveSpeed { get { return moveSpeed; } }
        public float SizeFactor { get { return sizePercent / 100f; } }

        void Awake()
        {

            roomBounds = GetComponent<BoxCollider>();
            roomBounds.isTrigger = true;
            Rigidbody triggerBody = GetComponent<Rigidbody>();
            triggerBody.isKinematic = true;
            triggerBody.useGravity = false;
        }

        public void Bind(WaveManager owner)
        {
            manager = owner;
        }

        public bool Contains(Vector3 position)
        {

            Vector3 local = transform.InverseTransformPoint(position) - roomBounds.center;
            Vector3 half = roomBounds.size * 0.5f;


            return Mathf.Abs(local.x) <= half.x
                && Mathf.Abs(local.y) <= half.y
                && Mathf.Abs(local.z) <= half.z;


        }

        void OnTriggerEnter(Collider other)
        {

            WavePlayer player = other.GetComponentInParent<WavePlayer>();
            if (player != null && manager != null) manager.TryEnter(this, player);



        }
    }
}
