using UnityEngine;
using DG.Tweening;

/// <summary>
/// エンジン挙動
/// </summary>
public class JetEngine : MonoBehaviour
{
    //0の数値
    private static readonly float zero = 0.0f;

    [Header("ジェットのパーティクル")]
    [SerializeField] private ParticleSystem jetParticle = null;

    [Header("エンジンの駆動部分のオブジェクト配列")]
    [SerializeField] private GameObject[] enginePropera = null;


    [Header("エンジンが起動しているかのトリガー")]
    [SerializeField] public bool engineOn = false;

    [Header("プロペラの回転角度")]
    [SerializeField] private float properaRotationValue = 0.0f;

    /// <summary>
    /// ゲーム開始時処理
    /// </summary>
    private void Start()
    {
        properaRotationValue = -250.0f;
    }

    /// <summary>
    /// 更新
    /// </summary>
    private void Update()
    {
        //エンジン本体がずれないために補正をかける
        transform.DOLocalRotate(new Vector3(90f, transform.localEulerAngles.y, transform.localEulerAngles.z), 0.01f);

        //エンジンがオンになっている場合は本体とプロペラを回転させる
        if (engineOn)
        {
            //本体回転
            transform.DOLocalRotate(new Vector3(zero, zero, 90f), 1f, RotateMode.LocalAxisAdd);

            //配列内のプロペラ全てを回転
            for (int i = 0; i < enginePropera.Length; i++)
            {
                enginePropera[i].transform.DOLocalRotate(new Vector3(zero, properaRotationValue, zero), 1f, RotateMode.LocalAxisAdd);
            }
            
            //ジェットのパーティクルを再生
            jetParticle.Play();
        }
        else
        {
            //本体とプロペラの回転処理停止
            transform.DOKill();

            for(int i = 0;i < enginePropera.Length; i++)
            {
                enginePropera[i].transform.DOKill();
            }
           
            //ジェットのパーティクルを停止
            jetParticle.Stop();
        }
    }

    /// <summary>
    /// エンジン起動メソッド
    /// </summary>
    public void EngineStart()
    {
        //エンジンのトリガーがオフだったらエンジントリガーをオンにしてパーティクルを再生
        if (!engineOn)
        {
            engineOn = true;
            jetParticle.Play();
        }
    }
}
