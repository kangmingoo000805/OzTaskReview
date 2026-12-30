using UnityEngine;

namespace OzReview.GM025
{
    [RequireComponent(typeof(CharacterController))]
    public class WavePlayer : MonoBehaviour
    {
        [SerializeField] Camera viewCamera;
        [SerializeField, Min(0.1f)] float moveSpeed = 5f;
        [SerializeField, Min(0.01f)] float mouseSensitivity = 2f;
        [SerializeField, Min(1)] int maxHealth = 100;
        [SerializeField, Min(1)] int shotDamage = 30;
        [SerializeField, Min(1f)] float shotRange = 35f;
        [SerializeField] LayerMask hitLayers = Physics.DefaultRaycastLayers;


        const float ShotInterval = 1.5f;    // 발사시간
        CharacterController controller;     // 캐릭터 컨트롤러
        float pitch;                        // 피치 클램프
        float nextShotTime;                 // 발사 남은시간
        int health;                         // 현재 체력




        public bool IsAlive { get { return health > 0; } }
        public int Health { get { return health; } }

        void Awake()
        {

            controller = GetComponent<CharacterController>();
            health = maxHealth;

        }




        void Start()
        {

            if (viewCamera == null)
            {

                Debug.LogError("Player의 View Camera를 연결하세요.", this);
                enabled = false;
                return;


            }


            pitch = Mathf.Clamp(Mathf.DeltaAngle(0f, viewCamera.transform.localEulerAngles.x), -80f, 80f);
            LockCursor(true);


        }




        void Update()
        {
            if (!IsAlive) return;


            if (Input.GetKeyDown(KeyCode.Escape))
            {
                LockCursor(false);
                return;

            }



            if (Cursor.lockState != CursorLockMode.Locked)
            {

                if (Input.GetMouseButtonDown(0)) LockCursor(true);
                return;

            }

            float mouseX = Input.GetAxisRaw("Mouse X") * mouseSensitivity;
            float mouseY = Input.GetAxisRaw("Mouse Y") * mouseSensitivity;




            transform.Rotate(0f, mouseX, 0f);

            pitch = Mathf.Clamp(pitch - mouseY, -80f, 80f);


            viewCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);


            float x = 0f;
            float z = 0f;


            if (Input.GetKey(KeyCode.A)) x -= 1f;
            if (Input.GetKey(KeyCode.D)) x += 1f;
            if (Input.GetKey(KeyCode.W)) z += 1f;
            if (Input.GetKey(KeyCode.S)) z -= 1f;





            Vector3 movement = Vector3.ClampMagnitude(transform.right * x + transform.forward * z, 1f);

            controller.SimpleMove(movement * moveSpeed);


            // 발사
            if (Input.GetMouseButtonDown(0) && Time.time >= nextShotTime)
            {
                nextShotTime = Time.time + ShotInterval;
                Shoot();
            }

        }



        void Shoot()
        {
            Ray ray = viewCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            RaycastHit hit;


            if (Physics.Raycast(ray, out hit, shotRange, hitLayers, QueryTriggerInteraction.Ignore))
            {


                WaveEnemy enemy = hit.collider.GetComponentInParent<WaveEnemy>();

                if (enemy != null) enemy.TakeHit(shotDamage, ray.direction);

            }


        }

        public void TakeDamage(int damage)
        {
            if (!IsAlive) return;

            health = Mathf.Max(0, health - damage);
            Debug.Log("플레이어 HP: " + health + "/" + maxHealth);


            if (!IsAlive)
            {
                LockCursor(false);
                Debug.Log("플레이어가 쓰러짐.");


            }

        }

        void OnDisable()
        {
            LockCursor(false);
        }

        void LockCursor(bool locked)
        {

            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }

        void OnGUI()
        {
            if (!IsAlive || Cursor.lockState != CursorLockMode.Locked) return;


            GUI.Label(new Rect(Screen.width * 0.5f - 4f, Screen.height * 0.5f - 10f, 16f, 20f), "+");
            GUI.Label(new Rect(16f, 16f, 220f, 24f), "HP " + health + "/" + maxHealth);

        }
    }
}
