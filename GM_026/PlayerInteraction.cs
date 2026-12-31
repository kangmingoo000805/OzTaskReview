using UnityEngine;
using UnityEngine.InputSystem;

namespace OzReview.GM025Altars
{
    [RequireComponent(typeof(PlayerInventory))]
    public class PlayerInteraction : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] float interactRadius = 1.25f;
        [SerializeField] InputAction interactAction =
            new InputAction("InteractAction", InputActionType.Button, "<Keyboard>/e");

        PlayerInventory inventory;


        // 인벤토리 생성
        void Awake()
        {
            inventory = GetComponent<PlayerInventory>();
        }


        // 활성화 시 입력 활성화
        void OnEnable()
        {
            interactAction.Enable();
        }


        // 비활성화 시 입력 비활성화
        void OnDisable()
        {
            interactAction.Disable();
        }





        // 객체 파괴 입력 비활성화
        void OnDestroy()
        {
            interactAction.Dispose();
        }

        
        void Update()
        {
            if (interactAction.WasPressedThisFrame()) Interact();
        }



        void Interact()
        {
            Vector2 position = transform.position;
            Collider2D[] nearby = Physics2D.OverlapCircleAll(position, interactRadius);

            IInteractable nearest = null;
            float nearestDistance = interactRadius * interactRadius;



            // 근처 상호작용 가능한 객체 중 가장 가까운 객체 찾기
            foreach (Collider2D candidate in nearby)
            {

                IInteractable target = candidate.GetComponentInParent<IInteractable>();
                if (target == null) continue;


                float distance = (candidate.ClosestPoint(position) - position).sqrMagnitude;
                if (distance >= nearestDistance) continue;

                nearestDistance = distance;
                nearest = target;


            }

            if (nearest != null) nearest.Interact(inventory);
            else Debug.Log("근처에 상호작용할 대상이 없습니다.", this);
        }
    }
}
