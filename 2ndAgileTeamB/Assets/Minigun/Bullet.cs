using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;

    [SerializeField] private GameObject target;

    [SerializeField] private float bulletSpeed = 0.0f;

    [SerializeField] private float lifeDelta = 0.0f;

    [SerializeField] private Transform bodyTransform = null;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.eulerAngles = bodyTransform.eulerAngles;
        rb.linearVelocity = transform.rotation * new Vector3(0.0f, 0.0f, bulletSpeed);
        lifeDelta += Time.deltaTime;

        if(lifeDelta >= 7.0f)
        {
            Destroy(gameObject);
        }
    }

    public void BulletFire(Transform transform)
    {
        bodyTransform = transform;
    }
}
