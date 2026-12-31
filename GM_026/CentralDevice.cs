using UnityEngine;

namespace OzReview.GM025Altars
{
    [RequireComponent(typeof(CircleCollider2D))]
    public class CentralDevice : MonoBehaviour, IInteractable
    {
        [SerializeField] SpriteRenderer appearance;
        bool available;
        bool used;

        void Awake()
        {

            if (appearance == null) appearance = GetComponentInChildren<SpriteRenderer>();
            SetAvailable(false);



        }





        public void SetAvailable(bool value)
        {

            available = value;
            if (!value) used = false;

            if (appearance != null) appearance.color = value ? Color.yellow : Color.gray;

        }

        public void Interact(PlayerInventory inventory)
        {
            if (!available) Debug.Log("중앙 장치가 아직 잠겨 있습니다.", this);
            else if (used) Debug.Log("중앙 장치는 이미 작동 중입니다.", this);
            else
            {
                used = true;
                Debug.Log("중앙 장치 작동!", this);
            }
        }
    }
}
