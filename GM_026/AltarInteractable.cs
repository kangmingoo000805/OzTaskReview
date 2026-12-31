using System;
using UnityEngine;

namespace OzReview.GM025Altars
{
    [Serializable]
    public struct AltarRequirement
    {
        public KeyType keyType;
        public bool consumeKey;
    }

    [RequireComponent(typeof(CircleCollider2D))]
    public class AltarInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] AltarRequirement requirement;
        [SerializeField] bool initiallyActive = true;
        [SerializeField] SpriteRenderer appearance;

        AltarPuzzle puzzle;
        Color activeColor;

        public KeyType RequiredKey { get { return requirement.keyType; } }
        public bool ConsumesKey { get { return requirement.consumeKey; } }
        public AltarState State { get; private set; }

        void Awake()
        {
            if (appearance == null) appearance = GetComponentInChildren<SpriteRenderer>();
            activeColor = appearance == null ? Color.white : appearance.color;
            ResetAltar();
        }

        public void Bind(AltarPuzzle owner)
        {
            puzzle = owner;
        }

        public void ResetAltar()
        {
            SetState(initiallyActive ? AltarState.Active : AltarState.Inactive);
        }

        public void Activate()
        {
            if (State == AltarState.Inactive) SetState(AltarState.Active);
        }

        public void Interact(PlayerInventory inventory)
        {
            if (State == AltarState.Purified)
            {
                Debug.Log(name + "는 이미 정화되었습니다.", this);
                return;
            }

            if (State == AltarState.Inactive)
            {
                Debug.Log("정화 실패: " + name + "가 비활성 상태입니다.", this);
                return;
            }

            if (!inventory.HasKey(RequiredKey))
            {
                Debug.Log("정화 실패: " + RequiredKey + " 정화 결정이 필요합니다.", this);
                return;
            }

            if (puzzle != null) puzzle.TryPurify(this, inventory);
            else Purify(inventory);
        }

        public bool Purify(PlayerInventory inventory)
        {
            if (State != AltarState.Active || !inventory.HasKey(RequiredKey)) return false;

            if (requirement.consumeKey && !inventory.UseKey(RequiredKey)) return false;

            SetState(AltarState.Purified);
            Debug.Log(name + " 정화 완료. " + (requirement.consumeKey ? "결정 1개 소비" : "결정 보존"), this);
            return true;
        }

        void SetState(AltarState state)
        {
            State = state;
            if (appearance == null) return;

            if (state == AltarState.Inactive) appearance.color = Color.gray;
            else if (state == AltarState.Purified) appearance.color = Color.white;
            else appearance.color = activeColor;
        }
    }
}
