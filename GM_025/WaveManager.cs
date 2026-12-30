using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace OzReview.GM025
{
    public class WaveManager : MonoBehaviour
    {
        [SerializeField] WavePlayer player;
        [SerializeField] WaveEnemy enemyPrefab;
        [SerializeField] WaveRoom[] rooms = new WaveRoom[3];

        readonly HashSet<WaveEnemy> enemies = new HashSet<WaveEnemy>();
        int nextRoomIndex;
        WaveRoom activeRoom;
        bool ready;
        int agentType;

        void Start()
        {
            if (player == null || enemyPrefab == null || rooms == null || rooms.Length != 3)
            {
                Debug.LogError("WaveManager에 Player, Enemy Prefab, Room 1~3을 연결하세요.", this);
                return;
            }

            for (int i = 0; i < rooms.Length; i++)
            {
                if (rooms[i] == null || (i < rooms.Length - 1 && rooms[i].ExitDoor == null))
                {
                    Debug.LogError("룸 " + (i + 1) + "과 해당 출구 문을 확인하세요.", this);
                    return;
                }
            }

            agentType = enemyPrefab.GetComponent<NavMeshAgent>().agentTypeID;
            foreach (WaveRoom room in rooms) room.Bind(this);
            ready = true;

            if (rooms[0].Contains(player.transform.position)) TryEnter(rooms[0], player);
        }

        public void TryEnter(WaveRoom room, WavePlayer enteringPlayer)
        {

            if (!ready || enteringPlayer != player || !player.IsAlive || activeRoom != null || nextRoomIndex >= rooms.Length || rooms[nextRoomIndex] != room) return;

            Transform[] points = room.SpawnPoints;


            if (points == null || points.Length == 0)
            {

                Debug.LogError("룸 " + (nextRoomIndex + 1) + "에 스폰 포인트를 등록.", room);
                return;

            }



            NavMeshQueryFilter filter = new NavMeshQueryFilter();   
            filter.agentTypeID = agentType;
            filter.areaMask = NavMesh.AllAreas;


            Vector3[] positions = new Vector3[points.Length];

            
            for (int i = 0; i < points.Length; i++)
            {

                NavMeshHit hit;
                if (points[i] == null || !room.Contains(points[i].position) || !NavMesh.SamplePosition(points[i].position, out hit, 0.75f, filter) || !room.Contains(hit.position))
                {

                    Debug.LogError("룸 " + (nextRoomIndex + 1) + "의 스폰 포인트 " + (i + 1) + "을 해당 룸 NavMesh 위에 안놨음.", room);


                    return;


                }

                positions[i] = hit.position;



            }


            activeRoom = room;
            for (int i = 0; i < positions.Length; i++)
            {


                WaveEnemy enemy = Instantiate(enemyPrefab, positions[i], points[i].rotation);


                if (!enemy.Initialize(player, room, this, positions[i]))
                {

                    Destroy(enemy.gameObject);
                    foreach (WaveEnemy spawned in enemies) Destroy(spawned.gameObject);
                    enemies.Clear();

                    activeRoom = null;

                    Debug.LogError("몹을 NavMesh에 올릴 수 없습니다. Surface와 Agent Type을 확인.", room);
                    return;


                }

                enemies.Add(enemy);


            }

            Debug.Log("ROOM" + (nextRoomIndex + 1) + " 시작 / 몬스터 " + enemies.Count + "마리");

        }

        public void ReportEnemyDefeated(WaveEnemy enemy)
        {

            if (activeRoom == null || !enemies.Remove(enemy)) return;

            Debug.Log("ROOM" + (nextRoomIndex + 1) + " 남은 몬스터: " + enemies.Count);
            if (enemies.Count > 0) return;




            GameObject door = activeRoom.ExitDoor;

            if (nextRoomIndex < rooms.Length - 1 && door != null) Destroy(door);

            nextRoomIndex++;
            activeRoom = null;



            if (nextRoomIndex == rooms.Length) Debug.Log("ROOM3 클리어! 웨이브 완료.");

            else Debug.Log("문이 열렸습니다. ROOM" + (nextRoomIndex + 1) + "으로 이동.");

        }
    }
}
