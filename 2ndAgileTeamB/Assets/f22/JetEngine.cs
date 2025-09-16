using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class JetEngine : MonoBehaviour
{
    [SerializeField] private ParticleSystem jetParticle = null;

    [SerializeField] private GameObject engine1 = null;

    [SerializeField] private MeshRenderer engine1Mesh = null;

    [SerializeField] private GameObject engine2 = null;

    [SerializeField] private MeshRenderer engine2Mesh = null;

    [SerializeField] private GameObject engine3 = null;

    [SerializeField] private MeshRenderer engine3Mesh = null;

    [SerializeField] private GameObject engine4 = null;

    [SerializeField] private MeshRenderer engine4Mesh = null;

    [SerializeField] private GameObject engine5 = null;

    [SerializeField] private MeshRenderer engine5Mesh = null;

    [SerializeField] public bool engineOn = false;

    [SerializeField] private Material engineStopMate = null;
    
    [SerializeField] private Material engineOnMate = null;

    [SerializeField] private Material[] giaMate = null;

    [SerializeField] private Transform body = null;
    // Start is called before the first frame update
    void Start()
    {
        engine1Mesh = engine1.GetComponent<MeshRenderer>();
        engine2Mesh = engine2.GetComponent<MeshRenderer>();
        engine3Mesh = engine3.GetComponent<MeshRenderer>();
        engine4Mesh = engine4.GetComponent<MeshRenderer>();
        engine5Mesh = engine5.GetComponent<MeshRenderer>();
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.DOLocalRotate(new Vector3(90f, transform.localEulerAngles.y, transform.localEulerAngles.z), 0.01f);
        if (engineOn)
        {
            transform.DOLocalRotate(new Vector3(0f, 0f, 90f), 1f, RotateMode.LocalAxisAdd);
            engine1.transform.DOLocalRotate(new Vector3(0f, -250f, 0f), 1f, RotateMode.LocalAxisAdd);
            
            engine2.transform.DOLocalRotate(new Vector3(0f, -250f, 0f), 1f, RotateMode.LocalAxisAdd);
            
            engine3.transform.DOLocalRotate(new Vector3(0f, -250f, 0f), 1f, RotateMode.LocalAxisAdd);
            
            engine4.transform.DOLocalRotate(new Vector3(0f, -250f, 0f), 1f, RotateMode.LocalAxisAdd);
            
            engine5.transform.DOLocalRotate(new Vector3(0f, -250f, 0f), 1f, RotateMode.LocalAxisAdd);
            
            jetParticle.Play();
        }
        else
        {
            transform.DOKill();

            engine1.transform.DOKill();
           
            engine2.transform.DOKill();
           
            engine3.transform.DOKill();
           
            engine4.transform.DOKill();
           
            engine5.transform.DOKill();
           
            jetParticle.Stop();
        }
    }

    public void EngineStart()
    {
        if (!engineOn)
        {
            engineOn = true;
            jetParticle.Play();
        }
    }
}
