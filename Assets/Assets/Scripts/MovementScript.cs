using UnityEngine;
using UnityEngine.Rendering;

public class MoveShip : MonoBehaviour
{

    public KeyCode left;

    public KeyCode right;

    public KeyCode up;

    public KeyCode down;

    public KeyCode Fire;

    public ProjectileBehaviour ProjectilePrefab;
    public Transform LaunchOffset;

    public float lastFired = 0f;

    public float fireRate = 1f;

    public float moveSpeed = 2.5f;

    public float rotationSpeed = 70f;

    public float reverseSpeed = -0.5f;



    public Rigidbody2D myRigid;

    public ParticleSystem myPart;



    void Start()
    {

        myPart = GameObject.Find("FTLEngine").GetComponent<ParticleSystem>();


        myRigid = this.GetComponent<Rigidbody2D>();

    }





    void Update()
    {

        if (Input.GetKey(left))

        {
            this.transform.Rotate(new Vector3(0f, 0f, 50f) * Time.deltaTime);
        }

        if (Input.GetKey(right))
        {
            this.transform.Rotate(new Vector3(0f, 0f, -50f) * Time.deltaTime);
        }

        if (Input.GetKey(down))
        {
            myRigid.AddForce(this.transform.up * reverseSpeed);
        }

        if (Input.GetKey(Fire))
        {
            if(Time.time >= lastFired + fireRate)
            {
                Instantiate(ProjectilePrefab, LaunchOffset.position, transform.rotation);

                lastFired = Time.time;
            }
        }

        
        
       if (Input.GetKey(up))
       {
        if (!myPart.isPlaying)

        myPart.Play();

        myRigid.AddForce(this.transform.up * moveSpeed);
       }

            else
            {
                if (myPart.isPlaying)
                    myPart.Stop();
            }
        
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Asteroid"))
            Destroy(gameObject);
    }
}
