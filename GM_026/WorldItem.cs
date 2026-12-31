using UnityEngine;

namespace OzReview.GM025Altars
{
    [RequireComponent(typeof(CircleCollider2D))]
    public class WorldItem : MonoBehaviour
    {
        [SerializeField] ItemType itemType;
        [SerializeField] KeyType keyType;
        bool collected;

        void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }



        void OnTriggerEnter2D(Collider2D other)
        {
            if (collected) return;

            PlayerInventory inventory = other.GetComponentInParent<PlayerInventory>();
            if (inventory == null) return;


            if (itemType == ItemType.HealingHerb)
            {
                inventory.AddHerb();
                Debug.Log("회복 허브 획득 / 보유 " + inventory.HerbCount + "개", this);
            }


            else
            {

                if (keyType == KeyType.None)
                {
                    Debug.LogError("정화 결정의 Key Type을 지정하세요.", this);
                    return;
                }


                inventory.AddKey(keyType);
                Debug.Log(keyType + " 정화 결정 획득 / 보유 " + inventory.GetKeyCount(keyType) + "개", this);


            }

            collected = true;
            Destroy(gameObject);


        }


    }




}
