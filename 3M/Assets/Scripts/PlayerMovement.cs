using Unity.InferenceEngine;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    private InputSystem_Actions inputActions;
    private InputAction move;
    private Rigidbody rb;
    Vector2 direction  = Vector2.zero;

    void Awake()
    {
        inputActions = new InputSystem_Actions();
        rb = GetComponent<Rigidbody>();
    }

    void OnEnable()
    {
        move = inputActions.Player.Move;
        move.Enable();
    }
    void OnDisable()
    {
        move.Disable();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        direction = move.ReadValue<Vector2>();
    }

      void FixedUpdate()
    {
        rb.linearVelocity = new Vector3(direction.x * speed, 0 , direction.y * speed);
    }
}
