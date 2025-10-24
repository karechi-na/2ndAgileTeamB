using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Miairu : MonoBehaviour
{
    //使用しないスクリプト
    //[SerializeField] private Transform target = null;

    //[SerializeField] private ParticleSystem ex = null;

    //[SerializeField] private ParticleSystem jet = null;
    
    //[SerializeField] private Rigidbody rb = null;

    //[SerializeField] private float moveSpeed = 0.0f;

    //[SerializeField] private float chaseTime = 0.0f;

    //[SerializeField] private float chaseDelta = 0.0f;

    //[SerializeField] private bool isChase = false;
    //// Start is called before the first frame update
    //void Start()
    //{
        
    //}

    //// Update is called once per frame
    //void Update()
    //{
    //    if(Input.GetKeyDown(KeyCode.A))
    //    {
    //        isChase = true;
    //    }

    //    if (isChase)
    //    {
    //        chaseDelta += Time.deltaTime;

    //        Vector3 escape = target.position - transform.position;
    //        Vector3 escapeVec = escape.normalized;

    //        if (chaseDelta >= chaseTime)
    //        {
    //            rb.linearVelocity = new Vector3 (0, 0, moveSpeed);
    //        }
    //        else if (chaseDelta >= 1.0f)
    //        {
    //            rb.useGravity = false;
    //            transform.DOLookAt(target.position, 1f);
    //            rb.linearVelocity = escapeVec * moveSpeed;
    //            jet.Play();
    //        }
    //        else if (chaseDelta < 1.0f)
    //        {
    //            rb.useGravity = true;
    //        }
           
    //    }
    //}

    //public void Chase()
    //{
        
    //}

    //private void OnTriggerEnter(Collider other)
    //{
    //    if (other.CompareTag("target"))
    //    {
    //        ex.Play();
    //        transform.DOKill();
    //    }
    //}
}
