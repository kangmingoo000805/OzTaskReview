using UnityEngine;
using UnityEngine.AI;

namespace OzReview.GM024
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class WaveEnemy : MonoBehaviour
    {
        WaveRoom room;
        WavePlayer player;
        NavMeshAgent agent;
        int health;
        int attack;
        float nextPath;
        float nextAttack;

        public bool IsAlive { get { return health > 0; } }

        public bool Setup(RoomData data, WaveRoom owner, WavePlayer target)
        {
            room = owner;
            player = target;
            health = data.health;
            attack = data.attack;

            transform.localScale = Vector3.one * data.size;
            agent = GetComponent<NavMeshAgent>();
            agent.speed = data.speed;
            agent.radius = data.agentRadius;
            agent.height = data.agentHeight;
            agent.stoppingDistance = 1.1f;
            agent.enabled = true;
            return agent.isOnNavMesh;
        }

        void Update()
        {
            if (agent == null || !agent.isOnNavMesh || !IsAlive) return;

            if (!player.CanPlay)
            {
                agent.isStopped = true;
                return;
            }

            Vector3 toPlayer = player.transform.position - transform.position;
            toPlayer.y = 0f;

            if (toPlayer.sqrMagnitude <= 1.6f * 1.6f && CanReachPlayer())
            {
                agent.isStopped = true;

                if (Time.time >= nextAttack)
                {
                    nextAttack = Time.time + 1f;
                    player.TakeDamage(attack);
                }
                return;
            }

            agent.isStopped = false;

            if (Time.time >= nextPath)
            {
                nextPath = Time.time + 0.2f;

                NavMeshHit hit;
                if (NavMesh.SamplePosition(player.transform.position, out hit, 1.5f, agent.areaMask))
                {
                    agent.SetDestination(hit.position);
                }
                else
                {
                    agent.ResetPath();
                }
            }
        }

        bool CanReachPlayer()
        {
            RaycastHit hit;
            Vector3 offset = Vector3.up;

            if (!Physics.Linecast(transform.position + offset, player.transform.position + offset,
                    out hit, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                return true;
            }

            return hit.collider.GetComponentInParent<WavePlayer>() == player;
        }

        public void TakeDamage(int damage)
        {
            if (!IsAlive) return;

            health -= damage;

            if (health <= 0)
            {
                room.EnemyDefeated(this);
                Destroy(gameObject);
            }
        }
    }
}
