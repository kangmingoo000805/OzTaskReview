using UnityEngine;
using UnityEngine.AI;

namespace OzReview.GM025
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class WaveEnemy : MonoBehaviour
    {
        [SerializeField] Renderer bodyRenderer;
        [SerializeField, Min(0.1f)] float attackRange = 1.7f;
        [SerializeField, Min(0f)] float pushDistance = 0.9f;
        [SerializeField, Min(0f)] float hopHeight = 0.35f;

        const float HitTime = 0.25f;
        const float AttackWindup = 0.2f;
        const float AttackLength = 0.45f;

        NavMeshAgent agent;
        WavePlayer player;
        WaveRoom room;
        WaveManager manager;

        Material bodyMaterial;
        Color originalColor;
        NavMeshQueryFilter navigation;
        int health;             // 현재 체력
        int damage;             // 공격력
        float attackInterval;   // 공격 간격
        float nextPathTime;     // 다음 경로 갱신 시간
        float nextAttackTime;   // 다음 공격 가능 시간
        bool initialized;       // 초기화 완료 여부
        bool attacking;         // 공격 중 인지?
        bool attackHitTaken;    // 공격 중 공격받았는지
        float attackElapsed;    // 공격 진행 시간
        bool reacting;          // 피격 반응 중 인지?
        float hitElapsed;       // 피격 진행 시간
        Vector3 hitStart;       // 피격 시작 위치
        Vector3 hitEnd;         // 피격 종료 위치

        public bool Initialize(WavePlayer target, WaveRoom owner, WaveManager waveManager, Vector3 spawn)
        {

            agent = GetComponent<NavMeshAgent>();
            player = target;
            room = owner;
            manager = waveManager;


            health = room.EnemyHealth;
            damage = room.AttackDamage;
            attackInterval = 1f / room.AttacksPerSecond;



            float scale = room.SizeFactor;
            transform.localScale *= scale;
            agent.speed = room.MoveSpeed;

            agent.radius *= scale;
            agent.height *= scale;
            agent.stoppingDistance = attackRange * 0.7f;
            agent.enabled = true;


            
            if (!agent.Warp(spawn) || !agent.isOnNavMesh) return false;


            navigation.agentTypeID = agent.agentTypeID;
            navigation.areaMask = agent.areaMask;


            if (bodyRenderer == null) bodyRenderer = GetComponentInChildren<Renderer>();


            if (bodyRenderer != null)
            {
                bodyMaterial = bodyRenderer.material;
                originalColor = bodyMaterial.color;

            }



            initialized = true;
            return true;


        }

        void Update()
        {
            if (!initialized) return;


            if (reacting)
            {
                UpdateHitReaction();
                return;
            }



            if (!agent.isOnNavMesh) return;
            if (!player.IsAlive || !room.Contains(player.transform.position))
            {
                attacking = false;
                agent.isStopped = true;
                return;
            }



            if (attacking)
            {
                UpdateAttack();
                return;
            }


            if (CanHitPlayer())
            {
                agent.isStopped = true;
                if (Time.time >= nextAttackTime) BeginAttack();
                return;
            }



            agent.isStopped = false;
            if (Time.time < nextPathTime) return;


            nextPathTime = Time.time + 0.15f;





            NavMeshHit hit;
            if (NavMesh.SamplePosition(player.transform.position, out hit, 1.5f, navigation)) agent.SetDestination(hit.position);
            else agent.ResetPath();


        }

        bool CanHitPlayer()
        {


            Vector3 difference = player.transform.position - transform.position;
            if (difference.sqrMagnitude > attackRange * attackRange) return false;



            Vector3 from = transform.position + Vector3.up * 0.7f;
            Vector3 to = player.transform.position + Vector3.up * 0.9f;
            RaycastHit hit;
            return !Physics.Linecast(from, to, out hit, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) || hit.collider.GetComponentInParent<WavePlayer>() == player;

        }

        void BeginAttack()
        {

            Vector3 direction = player.transform.position - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.001f) transform.rotation = Quaternion.LookRotation(direction);






            agent.isStopped = true;
            attacking = true;
            attackHitTaken = false;
            attackElapsed = 0f;
            nextAttackTime = Time.time + attackInterval;


        }

        // 공격이 진행되는 동안에는 이동명령 x
        void UpdateAttack()
        {

            attackElapsed += Time.deltaTime;

            if (!attackHitTaken && attackElapsed >= AttackWindup)
            {
                attackHitTaken = true;
                if (CanHitPlayer()) player.TakeDamage(damage);
            }


            if (attackElapsed >= AttackLength) attacking = false;


        }

        public void TakeHit(int damageTaken, Vector3 shotDirection)
        {

            if (!initialized || health <= 0 || reacting) return;

            health -= damageTaken;
            attacking = false;
            reacting = true;
            hitElapsed = 0f;



            if (bodyMaterial != null) bodyMaterial.color = Color.red;



            hitStart = transform.position;
            hitEnd = hitStart;
            shotDirection.y = 0f;


            if (agent.isOnNavMesh)
            {

                agent.isStopped = true;
                agent.ResetPath();

                Vector3 destination = hitStart + shotDirection.normalized * pushDistance;


                NavMeshHit hit;
                if (NavMesh.Raycast(hitStart, destination, out hit, navigation))
                    destination = Vector3.MoveTowards(hit.position, hitStart, 0.08f);


                if (NavMesh.SamplePosition(destination, out hit, 0.2f, navigation) && room.Contains(hit.position)) hitEnd = hit.position;


            }

            agent.updatePosition = false;


        }

        void UpdateHitReaction()
        {



            hitElapsed += Time.deltaTime;
            float t = Mathf.Clamp01(hitElapsed / HitTime);

            
            transform.position = Vector3.Lerp(hitStart, hitEnd, t) + Vector3.up * (4f * t * (1f - t) * hopHeight);

            if (t < 1f) return;
            if (health <= 0)
            {

                manager.ReportEnemyDefeated(this);
                Destroy(gameObject);
                return;


            }



            bool landed = agent.Warp(hitEnd);



            if (!landed) landed = agent.Warp(hitStart);
            agent.updatePosition = true;

            if (!landed) Debug.LogWarning("몬스터가 NavMesh에 다시 올라가지 못했음.", this);


            if (bodyMaterial != null) bodyMaterial.color = originalColor;
            reacting = false;


        }

        void OnDestroy()
        {
            if (bodyMaterial != null) Destroy(bodyMaterial);
        }
    }
}
