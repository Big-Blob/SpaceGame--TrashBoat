using UnityEngine;

public class BulletMovement : MonoBehaviour
     
{
    private Rigidbody2D myRigid;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myRigid = this.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
           myRigid.AddForce(this.transform.up * 5f);
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {

        Debug.Log("Hit " + collision.gameObject.name);

        if (collision.gameObject.tag == "Asteroid")
        {

            Debug.Log("Destroying Asteroid");

            Destroy(collision.gameObject);

        }



        Destroy(this.gameObject);

    }
}
