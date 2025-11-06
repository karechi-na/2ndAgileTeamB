using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class LookOnControlle : MonoBehaviour
{
    [SerializeField] public PlayerController lookOnTargetPos = null;

    [SerializeField] public int playerNum = 0;

    [SerializeField] public bool targetSearch = false;

    [SerializeField] public BoxCollider eyeCol = null;

    //[SerializeField] private Image targetCursol = null;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player")  && targetSearch)
        {
            
            lookOnTargetPos = other.gameObject.GetComponent<PlayerController>();

            //targetCursol.DOColor(Color.red, 1f);

            if(lookOnTargetPos.playerNum == playerNum)
            {
                lookOnTargetPos = null;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") )
        {
            lookOnTargetPos = null;

            //targetCursol.DOColor(Color.green, 1f);
        }
    }
}
