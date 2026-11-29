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
    private const string iceTag = "Ice";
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
        ReadModeInput();
    }

    //FixedUpdate donne la vitesse au Rigidbody rb
    private void FixedUpdate()
    {
        ApplyMovement();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        UpdateIceState(collision, true);
    }

    private void UpdateIceState(Collider2D collision, bool entering)
    {
        if (collision.CompareTag(iceTag))
        {
            onIce = entering;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        UpdateIceState(collision, false);
    }

    private void ReadModeInput()
    {
        moveInput = moveAction.ReadValue<Vector2>();
    }

    private void ApplyMovement()
    {
        rb.linearVelocity = ReglementsGlace.NextVelocity(
            rb.linearVelocity, moveInput, moveSpeed, onIce, iceControl, Time.fixedDeltaTime);
    }
}
