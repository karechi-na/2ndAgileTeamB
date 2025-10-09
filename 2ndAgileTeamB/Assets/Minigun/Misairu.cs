using UnityEngine;
using DG.Tweening;
using System.Collections;

public class Misairu : MonoBehaviour
{
    [Header("起動済みかどうか")]
    [SerializeField] public bool engineOn = false;

    [Header("ジェットのパーティクル")]
    [SerializeField] private ParticleSystem jet = null;

    [Header("目標地点のTransform")]
    [SerializeField] private Transform target = null;

    [Header("戦闘機のオブジェクト")]
    [SerializeField] private GameObject f22 = null;

    [Header("ミサイル格納庫のTransform")]
    [SerializeField] private Transform huchPos = null;

    [Header("RigidBody")]
    [SerializeField] private Rigidbody rb = null;

    [Header("移動速度")]
    [SerializeField] private float moveSpeed = 0.0f;

    [Header("移動時間(目標)")]
    [SerializeField] private float moveTime = 0.0f;

    [Header("移動時間(現在)")]
    [SerializeField] private float moveDelta = 0.0f;

    [Header("爆発パーティクル")]
    [SerializeField] private ParticleSystem explosion = null;

    [Header("発射できるかどうか")]
    [SerializeField] private bool canFire = false;

    [SerializeField] private bool targetChaseMood = false;

    [Header("発射元のプレイヤー")]
    [SerializeField] private PlayerController myPlayer = null;

    [Header("ミサイルの発射元番号")]
    [SerializeField] private int userNum = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //if(!engineOn && canFire)
        //{
        //    transform.position = huchPos.position;

        //    transform.eulerAngles = f22.transform.eulerAngles;
        //}

        if (engineOn && target != null)
        {
            transform.LookAt(target.position);
        }

        if (targetChaseMood)
        {
            Vector3 move = target.position - transform.position;
            Vector3 chaseVec = move.normalized;
            rb.linearVelocity = chaseVec * moveSpeed;
        }
    }

    public void TargetSetting(Transform targetPos)
    {
        target = targetPos;
    }

    public void InstanMisaill(PlayerController player, Vector3 eulerAngle)
    {
        if (!engineOn)
        {
            transform.eulerAngles = eulerAngle;

            myPlayer = player;

            userNum = myPlayer.playerNum;
        }
    }

    public void MisairuFire()
    {
        if (target != null)
        {
            StartCoroutine("TargetChase");
        }
        else
        {
            StartCoroutine("NotTargetMisairu");
        }
    }

    public bool MisairuCondition()
    {
        return canFire;
    }

    public void MisairuAcses()
    {
        canFire = true;
    }

    private IEnumerator NotTargetMisairu()
    {
        engineOn = true;
        //this.gameObject.transform.parent = null;
        rb.useGravity = true;
        rb.isKinematic = false;
        yield return new WaitForSeconds(1f);
        rb.useGravity = false;
        rb.linearVelocity = transform.rotation * new Vector3(0.0f, 0.0f, moveSpeed);
        jet.Play();
        if (engineOn)
        {
            yield return new WaitForSeconds(20.0f);
            rb.linearVelocity = Vector3.zero;
            explosion.Play();
            gameObject.SetActive(false);
            //StartCoroutine("MisairuReset");
        }
        else
        {
            rb.linearVelocity = Vector3.zero;
            explosion.Play();
            gameObject.SetActive(false);
            //StartCoroutine("MisairuReset");
        }
    }

    private IEnumerator TargetChase()
    {
        engineOn = true;
        gameObject.transform.parent = null;
        rb.useGravity = true;
        rb.isKinematic = false;
        yield return new WaitForSeconds(1f);
        targetChaseMood = true;
        rb.useGravity = false;
        jet.Play();

        yield return new WaitForSeconds(10.0f);
        if (targetChaseMood)
        {
            StartCoroutine("NotTargetMisairu");
        }
    }

    private IEnumerator MisairuReset()
    {
        jet.Stop();
        rb.linearVelocity = Vector3.zero;
        yield return new WaitForSeconds(2.0f);
        explosion.Stop();
        //transform.position = huchPos.position;
        //gameObject.transform.parent = f22.transform;
       // transform.eulerAngles = f22.transform.eulerAngles;
        rb.isKinematic = false;
        rb.useGravity = false;
        engineOn = false;
        yield return new WaitForSeconds(0.5f);
        gameObject.SetActive(false);
       // MisairuAcses();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Ground") || other.CompareTag("Flare"))
        {
            targetChaseMood = false;
            target = null;
            explosion.Play();
            StartCoroutine("MisairuReset");
            
        }

        if (other.CompareTag("Player"))
        {
            var collisionPlayer = other.GetComponent<PlayerController>();

            if(collisionPlayer != null && collisionPlayer.playerNum != userNum)
            {
                if(collisionPlayer.state == PlayerController.PlayerState.Runner)
                {
                    targetChaseMood = false;
                    target = null;
                    explosion.Play();
                    collisionPlayer.state = PlayerController.PlayerState.Hunter;
                    myPlayer.state = PlayerController.PlayerState.Runner;
                    StartCoroutine("MisairuReset");
                }
                else
                {
                    targetChaseMood = false;
                    target = null;
                    explosion.Play();
                    StartCoroutine("MisairuReset");
                }
                
            }
        }
    }
}
