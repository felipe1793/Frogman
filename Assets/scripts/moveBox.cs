using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class moveBox : MonoBehaviour
{
    public float speed = 5f;
    private float jumpForce = 8f;

    public int contador = 0;

    public float groundRadius = 0.2f;
    public LayerMask groundLayer;

    public animationPlayer animationPlayer;
    public Animator anim;

    private float moveInput;
    private Rigidbody2D rb;
    private Collider2D col;
    private bool isGrounded;
    private SpriteRenderer sprite;

    public UIDocument feedBack;
    private GroupBox pergunta1;

    private Label lblFim;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        sprite = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();

        lblFim = feedBack.rootVisualElement.Q<Label>("fdFim");
        lblFim.style.display = DisplayStyle.None;
    }

    // Update is called once per frame
    void Update()
    {
    //  CheckGround();
     InputSystem();
     jump();
     
     if(contador == 3) {
            // pausa(true);
            lblFim.style.display = DisplayStyle.Flex;

        }

    }

    void FixedUpdate()
    {
        Move();    
    }

    public void Move()
    {
        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);
    }

    void InputSystem()
    {
        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) {
                moveInput = -1;
                animationPlayer.PlayAnimation("andar");
                sprite.flipX = true;
            }
            else if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed){
                moveInput = 1;
                animationPlayer.PlayAnimation("andar");
                 sprite.flipX = false;
            }
            else {
                moveInput = 0;
                animationPlayer.PlayAnimation("personagemParado");
            }
        }
    }

    void jump () {
        if(Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.wKey.wasPressedThisFrame){
            if(!rb.useAutoMass) {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                anim.SetBool("estaNoAr", true);
                rb.useAutoMass = true;
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision) {
        switch (collision.gameObject.name) {
            
            case "chao":
            case "chao1":
            case "chao2":
            rb.useAutoMass = false;
            break;

            case "caixa":
            case "caixa1":
            case "caixa2":
            Destroy(collision.gameObject);
            contador++;
            break;

            default: 
            break;
        }
    }
}
