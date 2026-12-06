using UnityEngine;

// Ensure the component is present on the gameobject the script is attached to
// Uncomment this if you want to enforce the object to require the RB2D component to be already attached
// [RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    public Animator animator;
    public Vector2 MovementSpeed = new Vector2(100.0f, 100.0f); // 2D Movement speed to have independant axis speed
    private Rigidbody2D rigidbody2D; // Local rigidbody variable to hold a reference to the attached Rigidbody2D component
    private Vector2 inputVector = new Vector2(0.0f, 0.0f);
    public byte facing = 0;
    private byte oldfacing = 0;
    private float h = 0;
    private float v = 0;
    private byte moving = 0;
    private bool attacking = false;
    private bool big_attack = false;

    void Awake()
    {
        // Setup Rigidbody for frictionless top down movement and dynamic collision
        // If RequireComponent is used uncomment the GetComponent and comment the AddComponent out
        rigidbody2D = gameObject.GetComponent<Rigidbody2D>();
        // rigidbody2D = gameObject.AddComponent<Rigidbody2D>();
        
        // rigidbody2D.angularDrag = 0.0f;
        rigidbody2D.gravityScale = 0.0f;
    }

    void Update()
    {
        if (animator.GetBool("attacking"))
        {
            moving = 0;
            return;
        }
        h = Input.GetAxisRaw("Horizontal");
        v = Input.GetAxisRaw("Vertical");
        attacking = Input.GetKeyDown(KeyCode.Q) || Input.GetKeyDown(KeyCode.E);
        big_attack = Input.GetKeyDown(KeyCode.E);
        // attacking = 
        // inputVector = new Vector2(h, v).normalized;
        facing = 4;
        if (oldfacing % 2 == 0)
        {
            switch (h)
            {
                case > 0:
                    facing = 1;
                    break;
                case < 0:
                    facing = 3;
                    break;
            }
            switch (v)
            {
                case < 0:
                    facing = 0;
                    break;
                case > 0:
                    facing = 2;
                    break;
            }
        }
        else
        {
            switch (v)
            {
                case < 0:
                    facing = 0;
                    break;
                case > 0:
                    facing = 2;
                    break;
            }
            switch (h)
            {
                case > 0:
                    facing = 1;
                    break;
                case < 0:
                    facing = 3;
                    break;
            }
        }
        if (facing == 4)
        {
            facing = oldfacing;
            moving = 0;
        }
        else
        {
            moving = 1;
        }
        oldfacing = facing;
        animator.SetInteger("moving", moving);
        animator.SetInteger("facing", facing);
        animator.SetBool("attacking", attacking);
        animator.SetBool("big_attack", big_attack);
    }

    void FixedUpdate()
    {
        // Rigidbody2D affects physics so any ops on it should happen in FixedUpdate
        // See why here: https://learn.unity.com/tutorial/update-and-fixedupdate#
        // pihalffacing = (Mathf.PI / 2) * facing;
        // pihalffacing = 90 * facing;
        // cospihf = Mathf.Cos(pihalffacing);
        // sinpihf = Mathf.Sin(pihalffacing);

        switch (facing)
        {
            case 0:
                inputVector = moving * new Vector2(0, -1);
                break;
            case 1:
                inputVector = moving * new Vector2(1, 0);
                break;
            case 2:
                inputVector = moving * new Vector2(0, 1);
                break;
            case 3:
                inputVector = moving * new Vector2(-1, 0);
                break;
        }
        // inputVector = -1 * moving * new Vector2(Mathf.Cos(pihalffacing), Mathf.Sin(pihalffacing));
        rigidbody2D.MovePosition(rigidbody2D.position + (inputVector * MovementSpeed * Time.fixedDeltaTime));
    }
}
