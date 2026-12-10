using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class DogScript : MonoBehaviour
{
    public Transform target;
    public float withinRange;
    public float speed;
    bool attackMode = false;

    public Animator anim;

    private float delay;

    bool dogAsleep;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        delay = 1f;
        dogAsleep = true;
        attackMode = false;
        anim.SetBool("isStandUp", false);
        anim.SetBool("isRun", false);

    }

    void Update()
    {

        //print( transform.position.y - target.transform.position.y );

        float pos =  transform.position.y - target.transform.position.y;

        if(pos < 3 && attackMode == false )
        {
            attackMode = true;
            dogAsleep = true;
            delay = 1f;
            anim.SetBool("isStandUp", true);
        }

        if (attackMode == true && dogAsleep == false )
        {
            print("Dog asleep no longer");
           // anim.SetBool("isStandUp", false);

            anim.SetBool("isRun", true);

            //get the distance between the player and enemy (this object)
            float dist = Vector3.Distance(target.position, transform.position);

            //check if it is within the range you set
            if (dist <= withinRange)
            {
                //move to target(player) 
                float step = speed * Time.deltaTime;
                transform.position = Vector3.MoveTowards(transform.position, target.transform.position, step);
            }
        }

        if (dogAsleep && attackMode==true)
        {
            delay -= Time.deltaTime;
            if (delay < 0)
            {
                dogAsleep = false;
            }
        }
    }
}
