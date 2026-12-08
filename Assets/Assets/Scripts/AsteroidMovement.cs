using UnityEngine;

using Vector3 = UnityEngine.Vector3;

public class AsteroidMove : MonoBehaviour
{
    public int instanceCount;
    public int rotz;
    public int mx, my;
    public Rigidbody2D myRigid;

    // Use this for initialization 
    void Start()
    {
        myRigid = this.GetComponent<Rigidbody2D>();

        myRigid.AddForce(Vector3.up * my);

        myRigid.AddForce(Vector3.right * mx);

        myRigid.AddTorque(rotz);
    }

    void Awake() { instanceCount++; }
    void OnDestroy() { instanceCount--; }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Projectile"))
        Destroy(gameObject);

    }
}