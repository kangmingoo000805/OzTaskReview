using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace OzReview.GM024
{
    public class WaveRoom : MonoBehaviour
    {
        [SerializeField] int number;
        [SerializeField] RoomData data;
        [SerializeField] WavePlayer player;
        [SerializeField] WaveEnemy enemyPrefab;
        [SerializeField] GameObject exitDoor;
        [SerializeField] Transform[] spawnPoints;
        [SerializeField] NavMeshData navigationData;
        [SerializeField] WaveRoom previousRoom;

        readonly List<WaveEnemy> enemies = new List<WaveEnemy>();
        NavMeshDataInstance navigation;
        bool started;

        public int Number { get { return number; } }
        public IReadOnlyList<WaveEnemy> Enemies { get { return enemies; } }
        public bool IsCleared { get; private set; }

        public void Configure(int roomNumber, RoomData settings, WavePlayer target, WaveEnemy prefab,
            GameObject door, Transform[] points, NavMeshData mesh, WaveRoom previous)
        {
            number = roomNumber;
            data = settings;
            player = target;
            enemyPrefab = prefab;
            exitDoor = door;
            spawnPoints = points;
            navigationData = mesh;
            previousRoom = previous;
        }

        void OnEnable()
        {
            if (navigationData != null) navigation = NavMesh.AddNavMeshData(navigationData);
        }

        void OnDisable()
        {
            if (navigation.valid) navigation.Remove();
        }

        void OnTriggerEnter(Collider other)
        {
            if (started || player == null || other.GetComponent<WavePlayer>() != player || !player.CanPlay)
            {
                return;
            }

            if (previousRoom != null && !previousRoom.IsCleared) return;

            if (!navigation.valid || enemyPrefab == null || data == null || spawnPoints == null ||
                data.spawnCount < 1 || data.spawnCount > spawnPoints.Length)
            {
                Debug.LogError("룸 " + number + "의 NavMesh, 프리팹, 스폰 지점을 확인하세요.", this);
                return;
            }

            // 시작하기 전에 모든 스폰 위치가 이동 가능한 영역에 있는지 확인합니다.
            Vector3[] spawnPositions = new Vector3[data.spawnCount];
            for (int i = 0; i < spawnPositions.Length; i++)
            {
                NavMeshHit hit;
                if (spawnPoints[i] == null ||
                    !NavMesh.SamplePosition(spawnPoints[i].position, out hit, 0.8f, NavMesh.AllAreas))
                {
                    Debug.LogError("룸 " + number + "의 스폰 지점 " + (i + 1) + "이 NavMesh 밖입니다.", this);
                    return;
                }

                spawnPositions[i] = hit.position;
            }

            started = true;
            for (int i = 0; i < spawnPositions.Length; i++)
            {
                WaveEnemy enemy = Instantiate(enemyPrefab, spawnPositions[i], Quaternion.identity, transform);

                if (!enemy.Setup(data, this, player))
                {
                    Debug.LogError("룸 " + number + "의 몬스터 Agent를 NavMesh에 연결하지 못했습니다.", this);
                    Destroy(enemy.gameObject);
                    for (int j = 0; j < enemies.Count; j++) Destroy(enemies[j].gameObject);
                    enemies.Clear();
                    started = false;
                    return;
                }

                enemies.Add(enemy);
            }

            player.EnterRoom(this);
            Debug.Log("룸 " + number + " 시작 / 몬스터 " + enemies.Count + "마리");
        }

        public void EnemyDefeated(WaveEnemy enemy)
        {
            if (!enemies.Remove(enemy) || enemies.Count != 0 || IsCleared) return;

            IsCleared = true;

            if (exitDoor != null)
            {
                exitDoor.SetActive(false);
                Debug.Log("룸 " + number + " 클리어. 다음 문이 열렸습니다.");
            }
            else
            {
                player.ClearStage();
            }
        }
    }
}
