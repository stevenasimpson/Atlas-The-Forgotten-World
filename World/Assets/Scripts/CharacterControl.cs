using UnityEngine;

/// <summary>
/// Base class for character movement and animation.
/// Both Player and Dwarf inherit from this class.
/// </summary>
public abstract class CharacterControl : MonoBehaviour
{
    public float speed = 4f; // Movement speed

    protected Animator anim; // Reference to Animator
    protected Vector2 movementDir; // Stores movement direction
    protected bool moving = false; // Movement state

    /// <summary>
    /// Initializes the animator reference.
    /// Called when the character is instantiated.
    /// </summary>
    protected virtual void Start()
    {
        anim = GetComponent<Animator>(); // Assign Animator component
    }

    /// <summary>
    /// Handles movement input and animation updates.
    /// </summary>
    protected virtual void Update()
    {
        Move(); // Calls movement logic
    }

    /// <summary>
    /// Handles character movement and animation transitions.
    /// </summary>
    protected void Move()
    {
        // Get movement input (WASD / Arrow Keys)
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        // Normalize movement direction for smooth diagonal movement
        movementDir = new Vector2(h, v).normalized;

        if (movementDir.magnitude > 0)
        {
            // If movement started, trigger walk animation
            if (!moving)
            {
                
                anim.SetTrigger("Walk");
                moving = true;
            }

            // Flip character sprite based on movement direction
            if (h != 0f)
            {
                Vector3 localScale = transform.localScale;
                localScale.x = Mathf.Abs(localScale.x) * Mathf.Sign(h);
                transform.localScale = localScale;
            }
        }
        else
        {
            // If movement stops, trigger idle animation
            if (moving)
            {
                anim.SetTrigger("Idle");
                moving = false;
            }
        }
    }

    /// <summary>
    /// Applies movement in FixedUpdate for physics stability.
    /// </summary>
    protected virtual void FixedUpdate()
    {
        if (moving)
        {
            // Moves the character smoothly
            Vector3 shift = new Vector3(movementDir.x, movementDir.y, 0f) * speed * Time.deltaTime;
            transform.Translate(shift);
        }
    }
}
