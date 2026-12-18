using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.SceneManagement.SceneManager;

public class PlayerScript : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator anim;
    public GameObject projectilePrefab;
    public Transform road;
    public Transform LaunchOffset;
    private InputAction moveAction;
    private InputAction brakeAction;
    private InputAction attackAction;
    public float angleInDeg;
    public float moveSpeed;
    public float hSpeed = 2;
    private float vel;
    private float delay;
    private float horizontalInput;
    private int bulletCap;
    public int playerPoints;
    private bool speedUp;
    private bool slowDown;
    bool playerCrashed;
    private Vector2 moveValue;

    private void Awake()
    {
        //Get all components from the game
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Input.gyro.enabled = true;
        //set the actions, move, break and speed up
        moveAction = InputSystem.actions.FindAction("Move");
        brakeAction = InputSystem.actions.FindAction("Brake");
        attackAction = InputSystem.actions.FindAction("Attack");
        //set the velocity
        vel = .5f;
        //set the delay
        delay = 0;
        //set the crashed state to false
        playerCrashed = false;
        bulletCap = 10;
        playerPoints = 0;
    }
    void Update()
    {
        horizontalInput = Input.acceleration.x * hSpeed;
        moveValue = new Vector2(Input.acceleration.x, 0f);
        //Methods called every frame
        CheckForCrash();
        float radians = angleInDeg * Mathf.Deg2Rad;
        Vector2 direction = road.up;
        rb.linearVelocity = direction * moveSpeed;
        if (playerCrashed == false)
        {
            if (moveValue.x < 0)
            {
                //move left
                rb.linearVelocityX = rb.linearVelocityX + (moveValue.x * hSpeed);
                rb.linearVelocityY = rb.linearVelocityY + (-moveValue.x * (hSpeed * 0.7f));
            }
            if (moveValue.x > 0)
            {
                //move right
                rb.linearVelocityX = rb.linearVelocityX + (moveValue.x * hSpeed);
                rb.linearVelocityY = rb.linearVelocityY + (-moveValue.x * (hSpeed * 0.7f));
            }
        }
        else
        {
            //if player has crashed, stop all movement
            rb.linearVelocityX = 0;
            rb.linearVelocityY = 0;
        }
        Animation();
    }

    void CheckForCrash()
    {
        if( delay > 0 )
        {
            delay -= Time.deltaTime;
            //once timer reaches 0, restart the scene
            if( delay < 0 )
            {
                LoadScene(GetActiveScene().buildIndex);
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        //when colliding with a pothole, player crash
        if(collision.gameObject.tag == "pothole" || collision.gameObject.tag == "dog" || collision.gameObject.tag =="car")
        {
            Crash();
            Debug.Log("Player has crashed " + "Restarting the level");
            AudioManager.Instance.Play(AudioManager.SoundType.Crash);
        }
    }

    private void Animation()
    {
        //get velocity
        Vector2 velocity = rb.linearVelocity;
        //convert velocity into an angle
        float angle = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg;
        //prints the angle of velocity
        //print(angle);
        //set all animations to false
        anim.SetBool("isSlowLeft", false);
        anim.SetBool("isFastLeft", false);
        anim.SetBool("isLeft", false);
        anim.SetBool("isFastRight", false);
        anim.SetBool("isSlowRight", false);
        anim.SetBool("isRight", false);
        anim.SetBool("isForward", false);
        anim.SetBool("isThrow", false);
        if (angle < -10)
        {
            //set animation to right
            anim.SetBool("isRight", true);
        }
        else if (angle > 100)
        {
            //set animation to left
            anim.SetBool("isLeft", true);
        }
        else
        {
            //set animation to forward
            anim.SetBool("isForward", true);
        }
        //sets the moveValue variable again as its in a different method
        if (moveValue.y > 0)
        {
            //speeds up the player
            rb.linearVelocity = rb.linearVelocity * 1.75f;
            //sets the players animation to a faster riding animation
            anim.SetBool("isFastForward", true);
        }
        else if (moveValue.y < 0)
        {
            //slows down the player "brake"
            rb.linearVelocity = rb.linearVelocity * 0.5f;
            //Sets the players animation to a breaking animation
            anim.SetBool("isBrake", true);

            AudioManager.Instance.Play(AudioManager.SoundType.Brake);
        }
        else
        {
            //Set back to the default animation
            anim.SetBool("isBrake", false);
            anim.SetBool("isFastForward", false);
        }
        //faster right
        if(moveValue.y >0 && angle < -10)
        {
            anim.SetBool("isFastRight", true);
        }
        //faster left
        if(moveValue.y >0 && angle > 100)
        {
            anim.SetBool("isFastLeft", true);
        }
        //slower right 
        if (moveValue.y <0 && angle < -10)
        {
            anim.SetBool("isSlowRight", true);
        }
        //slower left
        if (moveValue.y <0 && angle > 100)
        {
            anim.SetBool("isSlowLeft", true);
        }
        if(bulletCap > 0)
        {
            if (attackAction.WasPressedThisFrame())
            {
                GameObject clone;
                clone = Instantiate(projectilePrefab, transform.position, transform.rotation);
                Rigidbody2D rb2d = clone.GetComponent<Rigidbody2D>();
                rb2d.linearVelocity = new Vector2(-5, 7.5f);
                rb2d.transform.position = new Vector3(transform.position.x, transform.position.y + 1, transform.position.z);
                anim.SetBool("isThrow", true);
                bulletCap -= 1;
                print(bulletCap);
                AudioManager.Instance.Play(AudioManager.SoundType.Throw);
            }
        }
    }
    private void Crash()
    {
        //set to true which stops movement entirely
        playerCrashed = true;
        //play crash animation
        anim.SetBool("isCrash", true);
        //set timer for scene loading
        delay = 2.5f;
    }
}