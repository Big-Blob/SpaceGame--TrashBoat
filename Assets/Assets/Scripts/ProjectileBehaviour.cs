using UnityEngine;

public class ProjectileBehaviour : MonoBehaviour
{
    public float Speed = 5f;
    public Rigidbody2D _rigidBody;
  void Update()
  {
        transform.position += transform.up * Time.deltaTime * Speed;
  }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Destroy(gameObject);
    }
}
