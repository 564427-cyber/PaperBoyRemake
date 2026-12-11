using UnityEngine;

public class CarScript : MonoBehaviour
{

    public Transform target;
    public Transform driveTarget;
    private float delay;
    public float speed;
    public float withinRange;
    bool driveMode = false;
    bool carInactive;

    AudioSource carEngineSound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        delay = 1f;
    }

    // Update is called once per frame
    void Update()
    {
        float pos =  transform.position.y - target.transform.position.y;
        if (pos < 20 && driveMode == false)
        {
            driveMode = true;
            carInactive = true;
            delay = 1f;
            //play sound effect;
        }
        if(driveMode == true && carInactive == false)
        {
            //play engine sound

            float dist = Vector3.Distance(target.position, transform.position);

            if(dist <= withinRange)
            {

                carEngineSound.Play();
                float step = speed * Time.deltaTime;
                transform.position = Vector3.MoveTowards(transform.position, driveTarget.transform.position, step);
            }
        }
        if(carInactive && driveMode == true)
        {
            delay -= Time.deltaTime;
            if(delay < 0)
            {
                carInactive = false;
            }
        }
    }
}
