using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class CannonController : MonoBehaviour
{
    [Header("eÀTransform")]
    [SerializeField] private Transform gunBase = null;

    [Header("egTransform")]
    [SerializeField] private Transform gunBody = null;

    [Header("ƒ^[ƒQƒbƒg‚ÌTransform")]
    [SerializeField] private Transform targetTransform = null;

    [Header("eÀ‚Ì‰ñ“]‘¬“x")]
    [SerializeField] private float gunBaseRotateSpeed = 0.0f;

    [Header("eg‚Ì‰ñ“]‘¬“x")]
    [SerializeField] private float gunBodyRotateSpeed = 0.0f;

    [Header("’e‚ÌÅ‘å”­Ë‰ñ”")]
    [SerializeField] private int bulletFireMaxCount = 0;

    [Header("ƒQ[ƒ€ƒ}ƒl[ƒWƒƒ[")]
    [SerializeField] private GameManager gameManager = null;

    [Header("”­Ë‚·‚é’e‚ÌƒŠƒXƒg")]
    [SerializeField] public List<CannonBullet> bulletList = new List<CannonBullet>();

    [Header("”­Ë‚·‚é’e‚ÌƒvƒŒƒnƒu")]
    [SerializeField] private CannonBullet useBulletObject = null;

    [Header("’e‚Ì¶¬”")]
    [SerializeField] private int bulletInstanCount = 0;

    [Header("g—p‚µ‚½’e‚Ì”")]
    [SerializeField] private int bulletUseCount = 0;
    
    /// <summary>
    /// ‰Šú‰»
    /// </summary>
    private void Start()
    {
        targetTransform = gameManager.players[Random.Range(0,gameManager.players.Length)].transform;
        StartCoroutine(BulletShot());
        for(int i = 0; i < bulletInstanCount; i++)
        {
            CannonBullet bullet = Instantiate(useBulletObject,transform.position,transform.rotation);
            bulletList.Add(bullet);
            bullet.transform.parent = transform;
            bullet.gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// XV
    /// </summary>
    private void Update()
    {
        if(targetTransform == null) return;

        //–C‘ä‚Ì“y‘äˆ—
        Vector3 gunBaseTargetVector = targetTransform.position;
        gunBaseTargetVector.y = transform.position.y;

        Vector3 baseDir = gunBaseTargetVector - transform.position;

        if (baseDir.sqrMagnitude < 0.0001f) return;

        // –Ú•W‰ñ“]
        Quaternion targetRot = Quaternion.LookRotation(baseDir);

        // Y²‚Ì‚İ‰ñ“]i•âŠÔj
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRot,
            gunBaseRotateSpeed * Time.deltaTime);

        //–Cg‚Ìˆ—
        Vector3 bodyDir = targetTransform.position - gunBody.position;
        Quaternion lookOn = Quaternion.LookRotation(bodyDir);

        Vector3 bodyEuler = lookOn.eulerAngles;


        gunBody.localRotation = Quaternion.Euler(bodyEuler.x,0.0f,0.0f);

    }

    /// <summary>
    /// ’e”­ËƒRƒ‹[ƒ`ƒ“
    /// </summary>
    /// <returns></returns>
    private IEnumerator BulletShot()
    {
        yield return new WaitForSeconds(1f);
        for (int i = 0; i < Random.Range(1,bulletFireMaxCount+1); i++)
        {
            bulletList[i].gameObject.SetActive(true);
            StartCoroutine(bulletList[i].BulletInitialize(true));
            bulletUseCount++;
            yield return new WaitForSeconds(0.015f);
        }
        yield return new WaitForSeconds(10f);
        StartCoroutine(BulletShot());
    }
}
