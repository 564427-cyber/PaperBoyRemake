using UnityEngine;

public class Projectile : MonoBehaviour
{
    public Rigidbody2D rb;
    private float delay;
    private PlayerScript ps;
    private GameObject player;
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindWithTag("Player");
        ps = player.GetComponent<PlayerScript>();
        delay = 0;
    }

    private void Update()
    {
        CheckForLifeTime();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "subscriberHouse")
        {
            Destroy(gameObject);
            ps.playerPoints += 1;
            print(ps.playerPoints + " points");
            AudioManager.Instance.Play(AudioManager.SoundType.DoorBell);
        }

        if (collision.gameObject.tag == "nonSubscriberHouse")
        {
            Destroy(gameObject);
            ps.playerPoints -= 1;
            print(ps.playerPoints + " points");
            AudioManager.Instance.Play(AudioManager.SoundType.Glass);
        }
    }

    private void OnEnable()
    {
        delay = 4;
    }

    void CheckForLifeTime()
    {
        if(delay > 0)
        {
            delay -= Time.deltaTime;

            if (delay < 0)
            {
                Destroy(gameObject);
            }
        }
    }
}