using System.Collections;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class LoadSceneMissile : MonoBehaviour
{
    [SerializeField] public Rigidbody rb = null;

    [SerializeField] private float missileSpeed = 0.0f;

    [SerializeField] private bool isChaseFlag = false;

    [SerializeField] private Transform targetTransform = null;

    [SerializeField] private ParticleSystem jetParticle = null;

    [SerializeField] private LoadSceneMover loadSceneManager = null;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (isChaseFlag)
        {
            //í«ê’ëŒè€ÇÃà íuÇ…é©êgÇÃà íuÇà⁄ìÆÇ≥ÇπÇÈèàóù
            Vector3 move = targetTransform.position - transform.position;
            Vector3 chaseVec = move.normalized;
            rb.linearVelocity = chaseVec * missileSpeed;
            jetParticle.Play();
            transform.LookAt(targetTransform);
        }
    }

    public IEnumerator MissileFire()
    {
        rb.isKinematic = false;
        rb.useGravity = true;
        yield return new WaitForSeconds(4.25f);
        isChaseFlag = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("f22"))
        {
            isChaseFlag = false;
            StartCoroutine(loadSceneManager.LoadEndMove());

            foreach (Renderer renderer in GetComponentsInChildren<Renderer>())
            {
                renderer.enabled = false;
            }
        }
    }
}
