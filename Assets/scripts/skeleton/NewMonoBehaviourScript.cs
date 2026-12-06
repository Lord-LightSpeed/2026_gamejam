using UnityEngine;

// Ensure the component is present on the gameobject the script is attached to
// Uncomment this if you want to enforce the object to require the RB2D component to be already attached
// [RequireComponent(typeof(Rigidbody2D))]
public class skeleton : MonoBehaviour
{
    public Animator animator;
    public Vector2 MovementSpeed = new Vector2(100.0f, 100.0f); // 2D Movement speed to have independant axis speed
    public GameObject Player;
    public Rigidbody2D rigidbody2D; // Local rigidbody variable to hold a reference to the attached Rigidbody2D component
    private Vector2 inputVector = new Vector2(0.0f, 0.0f);
    public byte facing = 0;
    private byte oldfacing = 0;
    private float h = 0;
    private float v = 0;
    private byte moving = 0;
    private bool attacking = false;
    private Vector3 directionTowardsTargetunnorm;

    void Awake()
    {
        // Setup Rigidbody for frictionless top down movement and dynamic collision
        // If RequireComponent is used uncomment the GetComponent and comment the AddComponent out
        // rigidbody2D = gameObject.GetComponent<Rigidbody2D>();
        // rigidbody2D = gameObject.AddComponent<Rigidbody2D>();
        
        // rigidbody2D.angularDrag = 0.0f;
        rigidbody2D.gravityScale = 0.0f;
    }

    void Update()
    {
        if (animator.GetBool("attaking"))
        {
            moving = 0;
            return;
        }

        var target = Player.GetComponent(typeof(Transform)).transform;
        directionTowardsTargetunnorm = (target.position - this.transform.position);
        attacking = false;
        if (directionTowardsTargetunnorm.magnitude < 0.5)
        {
            attacking = true;
        }
        var directionTowardsTarget = directionTowardsTargetunnorm.normalized;

        if (directionTowardsTarget.x < -0.1)
        {
            // Debug.Log("Moving left");
            h = -1;
        }
        else if (directionTowardsTarget.x > 0.1)
        {
            h = 1;
        }

        if (directionTowardsTarget.y < -0.1)
        {
            v = -1;
        }
        else if (directionTowardsTarget.y > 0.1)
        {
            v = 1;
        }
        
        facing = 4;
        Debug.Log(oldfacing % 2);
        if (oldfacing % 2 == 0)
        {
            Debug.Log("case 1");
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
                    Debug.Log("Facing 1");
                    break;
                case < 0:
                    facing = 3;
                    Debug.Log("Facing 3");
                    break;
            }
        }
        else
        {
            Debug.Log("case 2");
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
        // animator.SetInteger("moving", moving);
        animator.SetInteger("facing", facing);
        animator.SetBool("attaking", attacking);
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
                //Debug.Log(inputVector);
                break;
            case 2:
                inputVector = moving * new Vector2(0, 1);
                break;
            case 3:
                inputVector = moving * new Vector2(-1, 0);
                //Debug.Log("right");
                break;
        }
        // inputVector = -1 * moving * new Vector2(Mathf.Cos(pihalffacing), Mathf.Sin(pihalffacing));
        var movex = rigidbody2D.position.x + (inputVector * MovementSpeed * Time.fixedDeltaTime).x;
        var movey = rigidbody2D.position.y + (inputVector * MovementSpeed * Time.fixedDeltaTime).y;
        // Debug.Log("y:" + Mathf.Min(movey, directionTowardsTargetunnorm.y) + " x:" +Mathf.Min(movex, directionTowardsTargetunnorm.x));
        rigidbody2D.MovePosition(new Vector2(Mathf.Min(movex, directionTowardsTargetunnorm.x), Mathf.Min(movey, directionTowardsTargetunnorm.y)));
    }
}
