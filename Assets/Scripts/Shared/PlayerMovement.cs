using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 4f;
    private Rigidbody2D rb;
    [SerializeField] private InputActionReference moveActionRef;
    private InputAction moveAction;
    private Vector2 moveInput;
    [SerializeField] private float iceControl = 6f;
    private bool onIce;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if(moveActionRef == null)
        {
            Debug.LogError($"{name} : le champ Move Action Reference n'est pas assigné dans l'Inspector.", this);
            enabled = false;
            return;
        }
        moveAction = moveActionRef.action;
    }

    //Évite une erreur si moveAction est vide et garantit que l'action est active quand le joueur l'est
    private void OnEnable()
    {
        moveAction?.Enable();
    }

    //Lire la direction de l'appui
    private void Update()
    {
        moveInput = moveAction.ReadValue<Vector2>();
    }

    //FixedUpdate donne la vitesse au Rigidbody rb
    private void FixedUpdate()
    {
        rb.linearVelocity = ReglementsGlace.NextVelocity(
            rb.linearVelocity, moveInput, moveSpeed, onIce, iceControl, Time.fixedDeltaTime);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ice"))
        {
            onIce = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Ice"))
        {
            onIce = false;
        }
    }
}
