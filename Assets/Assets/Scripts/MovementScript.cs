using UnityEngine;

public class MoveShip : MonoBehaviour
{

    public KeyCode left;

    public KeyCode right;

    public KeyCode up;

    public KeyCode down;

    public KeyCode fire;

    public GameObject Bullet;



    public float moveSpeed = 2.5f;

    public float rotationSpeed = 70f;

    public float reverseSpeed = -1.5f;


    public Rigidbody2D myRigid;

    public ParticleSystem myPart;

    public float lastFired;

    void Start()
    {

        myPart = GameObject.Find("FTLEngine").GetComponent<ParticleSystem>();

        // Get the Rigidbody2D component attached to this GameObject         

        myRigid = this.GetComponent<Rigidbody2D>();

    }



    // Next, we change our Update method so it is no longer performing a translate     

    void Update()
        {
            GameObject tmpBullet;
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
    


            if (Input.GetKey(fire))
        {

           if (Time.time > lastFired + 1)

            {

               Debug.Log("fired");

               tmpBullet = Instantiate(

                   Bullet,

                   this.transform.position + (this.transform.up * 1.5f),

                   this.transform.rotation

               );

                lastFired = Time.time;

            }



        }

    }

    // Finally, we add a FixedUpdate method that applies the force that we want when we press our Up key 

    void FixedUpdate()
{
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
}
