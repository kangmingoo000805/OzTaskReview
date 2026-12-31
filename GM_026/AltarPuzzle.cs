using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace OzReview.GM025Altars
{
    public class AltarPuzzle : MonoBehaviour
    {
        [SerializeField] AltarInteractable[] altars;
        [SerializeField] KeyType[] correctOrder = { KeyType.Blue, KeyType.Red, KeyType.Green };
        [SerializeField] CentralDevice centralDevice;

        // 실제 정화 순서와 이번 시도에서 소비한 결정을 각각 기록합니다.
        readonly List<KeyType> progress = new List<KeyType>();
        readonly List<SpentKey> spentKeys = new List<SpentKey>();
        bool ready;
        bool completed;

        struct SpentKey
        {
            public PlayerInventory inventory;
            public KeyType key;
        }

        void Start()
        {
            if (altars == null || correctOrder == null || altars.Length != 3 || correctOrder.Length != altars.Length)
            {
                Debug.LogError("제단 3개와 정답 순서를 연결하세요.", this);
                return;
            }

            HashSet<KeyType> altarKeys = new HashSet<KeyType>();
            foreach (AltarInteractable altar in altars)
            {
                if (altar == null || altar.RequiredKey == KeyType.None || !altarKeys.Add(altar.RequiredKey))
                {
                    Debug.LogError("서로 다른 색의 제단 3개를 연결하세요.", this);
                    return;
                }
            }

            HashSet<KeyType> orderKeys = new HashSet<KeyType>(correctOrder);
            if (orderKeys.Count != correctOrder.Length || !altarKeys.SetEquals(orderKeys)
                || System.Array.IndexOf(correctOrder, KeyType.Blue) > System.Array.IndexOf(correctOrder, KeyType.Green))
            {
                Debug.LogError("올바른 제단 색을 한 번씩 사용하고, Blue를 Green보다 먼저 배치하세요.", this);
                return;
            }

            foreach (AltarInteractable altar in altars) altar.Bind(this);
            ready = true;
        }

        void Update()
        {
            if (ready && Keyboard.current != null && Keyboard.current.f1Key.wasPressedThisFrame)
                PrintStates();
        }

        public void TryPurify(AltarInteractable altar, PlayerInventory inventory)
        {
            if (!ready || completed) return;

            KeyType key = altar.RequiredKey;

            if (key != correctOrder[progress.Count])
            {


                Debug.Log("정화 실패: 순서가 틀렸습니다. 이번 시도를 초기화합니다.", this);
                ResetAttempt();
                PrintStates();
                return;

            }


            if (!altar.Purify(inventory)) return;


            progress.Add(key);

            if (altar.ConsumesKey) spentKeys.Add(new SpentKey { inventory = inventory, key = key });


            if (key == KeyType.Blue) foreach (AltarInteractable other in altars) if (other.RequiredKey == KeyType.Green) other.Activate();



            if (key == KeyType.Red && centralDevice != null)
                centralDevice.SetAvailable(true);



            PrintStates();


            if (progress.Count == correctOrder.Length)
            {

                completed = true;
                spentKeys.Clear();
                Debug.Log("유적 정화 성공", this);



            }







        }

        void ResetAttempt()
        {

            foreach (SpentKey entry in spentKeys) if (entry.inventory != null) entry.inventory.AddKey(entry.key);

            spentKeys.Clear();
            progress.Clear();



            foreach (AltarInteractable altar in altars) altar.ResetAltar();

            if (centralDevice != null) centralDevice.SetAvailable(false);


        }


        public void PrintStates()
        {

            string message = "진행 " + progress.Count + "/" + correctOrder.Length;

            foreach (AltarInteractable altar in altars) message += " / " + altar.name + ": " + altar.State;


            Debug.Log(message, this);

        }


    }



}
