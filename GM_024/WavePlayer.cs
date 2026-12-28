using System.Collections.Generic;
using UnityEngine;

namespace OzReview.GM024
{
    [RequireComponent(typeof(CharacterController))]
    public class WavePlayer : MonoBehaviour
    {
        [SerializeField] Camera followCamera;
        [SerializeField] float moveSpeed = 5f;
        [SerializeField] int maxHp = 150;
        [SerializeField] int attackDamage = 25;
        [SerializeField] float attackDistance = 2.5f;

        CharacterController controller;
        WaveRoom currentRoom;
        int hp;
        bool cleared;
        float nextAttack;

        public bool CanPlay { get { return hp > 0 && !cleared; } }

        public void Configure(Camera camera)
        {
            followCamera = camera;
        }

        void Awake()
        {
            controller = GetComponent<CharacterController>();
            hp = maxHp;
        }

        void Update()
        {
            if (!CanPlay) return;

            float x = 0f;
            float z = 0f;
            if (Input.GetKey(KeyCode.A)) x -= 1f;
            if (Input.GetKey(KeyCode.D)) x += 1f;
            if (Input.GetKey(KeyCode.W)) z += 1f;
            if (Input.GetKey(KeyCode.S)) z -= 1f;

            Vector3 movement = Vector3.ClampMagnitude(new Vector3(x, 0f, z), 1f);
            controller.SimpleMove(movement * moveSpeed);

            if (Input.GetKeyDown(KeyCode.Space) && Time.time >= nextAttack)
            {
                nextAttack = Time.time + 0.35f;
                Attack();
            }
        }

        void LateUpdate()
        {
            if (followCamera != null)
            {
                followCamera.transform.position = transform.position + new Vector3(0f, 17f, -10f);
            }
        }

        void Attack()
        {
            if (currentRoom == null) return;

            IReadOnlyList<WaveEnemy> enemies = currentRoom.Enemies;
            WaveEnemy closest = null;
            float closestDistance = attackDistance * attackDistance;

            for (int i = 0; i < enemies.Count; i++)
            {
                WaveEnemy enemy = enemies[i];
                if (enemy == null || !enemy.IsAlive) continue;

                float distance = (enemy.transform.position - transform.position).sqrMagnitude;
                if (distance > closestDistance) continue;

                RaycastHit hit;
                Vector3 offset = Vector3.up;

                if (Physics.Linecast(transform.position + offset, enemy.transform.position + offset,
                        out hit, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
                    && hit.collider.GetComponentInParent<WaveEnemy>() != enemy)
                {
                    continue;
                }

                closest = enemy;
                closestDistance = distance;
            }

            if (closest != null) closest.TakeDamage(attackDamage);
        }

        public void EnterRoom(WaveRoom room)
        {
            currentRoom = room;
        }

        public void TakeDamage(int damage)
        {
            if (!CanPlay) return;

            hp = Mathf.Max(0, hp - damage);
            if (hp == 0) Debug.Log("게임 오버. Play 모드를 다시 시작하세요.");
        }

        public void ClearStage()
        {
            cleared = true;
            Debug.Log("3번 룸 클리어! 모든 웨이브 완료.");
        }

        void OnGUI()
        {
            GUILayout.BeginArea(new Rect(16, 16, 330, 122), GUI.skin.box);
            GUILayout.Label("WASD 이동 / Space 공격");
            GUILayout.Label("플레이어 HP: " + hp + " / " + maxHp);

            if (cleared) GUILayout.Label("모든 웨이브 완료!");
            else if (hp == 0) GUILayout.Label("게임 오버");
            else if (currentRoom != null)
                GUILayout.Label("룸 " + currentRoom.Number + " / 남은 적 " + currentRoom.Enemies.Count);
            else GUILayout.Label("1번 룸으로 이동하세요.");

            GUILayout.EndArea();
        }
    }
}
