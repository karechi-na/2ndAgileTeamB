using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Target : MonoBehaviour
{
    [SerializeField] private Transform target = null;

    [SerializeField] private Rigidbody rb = null;

    [SerializeField] private float speed = 0.0f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float distance = Vector3.Distance(transform.position, target.position);

        Vector3 escape = target.position + transform.position;
        Vector3 escapeVec = escape.normalized;

        if(distance >= 30.0f)
        {
            rb.linearVelocity = escapeVec * speed;
        }
        
    }
}
