using UnityEngine;
using UnityEngine.InputSystem;

namespace OzReview.GM025Altars
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] float moveSpeed = 4f;

        Rigidbody2D body;
        InputAction moveAction;

        void Awake()
        {
            body = GetComponent<Rigidbody2D>();

            moveAction = new InputAction("Move", InputActionType.Value);
            moveAction.AddCompositeBinding("2DVector").With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s").With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");




        }




        void OnEnable()
        {
            moveAction.Enable();
        }



        void OnDisable()
        {
            moveAction.Disable();
            body.linearVelocity = Vector2.zero;
        }



        void OnDestroy()
        {
            moveAction.Dispose();
        }

        void FixedUpdate()
        {
            Vector2 direction = moveAction.ReadValue<Vector2>();
            body.linearVelocity = Vector2.ClampMagnitude(direction, 1f) * moveSpeed;
        }
    }
}
