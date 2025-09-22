using UnityEngine;
using DG.Tweening;
using System.Collections;
using UnityEditor;

public class Flare : MonoBehaviour
{
    [SerializeField] private bool flareted = false;

    [SerializeField] private GameObject[] fireObj = null;

    [SerializeField] private Vector3[] fireObjStartPos = null;

    [SerializeField] private ParticleSystem smokeCloud = null;

    [SerializeField] private Vector3 startPos = Vector3.zero;

    [SerializeField] private float randomNum = 0;

    [SerializeField] private Rigidbody rb = null;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < fireObj.Length ; i++)
        {
            fireObjStartPos[i] = fireObj[i].transform.localPosition;
            fireObj[i].SetActive(false);
        }

        startPos = transform.localPosition;
    }

    // Update is called once per frame
    void Update()
    {
        if (!flareted)
        {
           
        }

        randomNum = Random.Range(-1.0f,2.0f);
    }

    public void FlareSet()
    {
        
        StartCoroutine("FlareStart");
    }

    public bool FlareCondition()
    {
        return flareted;
    }

    private IEnumerator FlareStart()
    {
        flareted = true;
        rb.isKinematic = false;
        smokeCloud.Play();
        rb.useGravity = true;
        rb.linearVelocity = transform.rotation * new Vector3(0f, 0f, 10);
        yield return new WaitForSeconds(0.5f);
        for(int i = 0; i < fireObj.Length; i++)
        {
            fireObj[i].SetActive(true);
            fireObj[i].transform.DOLocalMove(new Vector3(transform.localPosition.x + i* 3 * randomNum, transform.localPosition.y + i * 10 * randomNum , transform.localPosition.z - 10.0f), 2f);
        }
        yield return new WaitForSeconds(2f);
        for(int j = 0; j < fireObj.Length; j++)
        {
            fireObj[j].transform.localPosition = fireObjStartPos[j];
            fireObj[j].SetActive(false);
        }
        yield return new WaitForSeconds(1f);
        rb.linearVelocity = Vector3.zero;
        rb.isKinematic = true;
        rb.useGravity = false;
        transform.localPosition = startPos;
        flareted = false;
        smokeCloud.Stop();
        
    }
}
