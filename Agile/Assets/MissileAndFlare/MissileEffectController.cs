using UnityEngine;
using DG.Tweening;
using System.Collections;

public class MissileEffectController : MonoBehaviour
{
    [SerializeField] private Transform mainLightObject = null;

    [SerializeField] private Vector3 randamScale = Vector3.zero;
    
    [SerializeField] private Vector3 activeScale = Vector3.zero;

    [SerializeField] public bool isJetOnFlag = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        randamScale = new Vector3(Random.Range(30.0f, 400.0f), Random.Range(30.0f, 400.0f), Random.Range(30.0f, 400.0f));
        if (isJetOnFlag)
        {
            transform.DOScale(activeScale, 1.0f);
            mainLightObject.DOScale(randamScale,0.75f);
        }
        else
        {
            transform .DOScale(Vector3.zero, 1.0f);
        }
    }

    
}
