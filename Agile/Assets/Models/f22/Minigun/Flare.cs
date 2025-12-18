using UnityEngine;
using DG.Tweening;
using System.Collections;

public class Flare : MonoBehaviour
{
    [Header("フレアを発射したかどうかのトリガー")]
    [SerializeField] private bool flareted = false;

    [Header("フレアの子オブジェクト")]
    [SerializeField] private GameObject[] fireObj = null;

    [Header("子オブジェクトの初期位置のVectror")]
    [SerializeField] private Vector3[] fireObjStartPos = null;

    [Header("煙パーティクル")]
    [SerializeField] private ParticleSystem smokeCloud = null;

    [Header("フレア自体の初期位置")]
    [SerializeField] private Vector3 startPos = Vector3.zero;

    [Header("フレアの拡散位置のランダム数値")]
    [SerializeField] private float randomNum = 0;

    [Header("フレアのRigidbody")]
    [SerializeField] private Rigidbody rb = null;

    /// <summary>
    /// ゲーム開始時処理
    /// </summary>
    private void Start()
    {
        //最初に子オブジェクトの初期位置を取得
        for (int i = 0; i < fireObj.Length ; i++)
        {
            fireObjStartPos[i] = fireObj[i].transform.localPosition;
            fireObj[i].SetActive(false);
        }

        startPos = transform.localPosition;
    }

    /// <summary>
    /// 更新
    /// </summary>
    private void Update()
    {
        //数値をランダムにふる
        randomNum = Random.Range(-1.0f,2.0f);
    }

    /// <summary>
    /// フレア発射コルーチンを呼び出すメソッド
    /// </summary>
    public void FlareSet()
    {
        
        StartCoroutine("FlareStart");
    }

    /// <summary>
    /// フレアの状態を返すメソッド
    /// </summary>
    /// <returns></returns>
    public bool FlareCondition()
    {
        return flareted;
    }

    /// <summary>
    /// フレア発射コルーチン
    /// </summary>
    /// <returns></returns>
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
