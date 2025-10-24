using UnityEngine;
using DG.Tweening;

/// <summary>
/// エンジン挙動
/// </summary>
public class JetEngine : MonoBehaviour
{
    //float型の0の数値
    private static readonly float floatZero = 0.0f;

    //int型の0の数値
    private static readonly int intZero = 0;

    [Header("ジェットのパーティクル")]
    [SerializeField] private ParticleSystem jetParticle = null;

    [Header("エンジンの駆動部分のオブジェクト配列")]
    [SerializeField] private GameObject[] enginePropera = null;

    [Header("エンジンが起動しているかのトリガー")]
    [SerializeField] public bool engineOn = false;

    [Header("プロペラの回転角度")]
    [SerializeField] private float properaRotationValue = 0.0f; //-250.0f

    [Header("オブジェクト回転処理の間隔")]
    [SerializeField] private float objectRotationTime = 0.0f; //1.0f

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
            transform.DOLocalRotate(new Vector3(floatZero, floatZero, 90f), objectRotationTime, RotateMode.LocalAxisAdd);

            //プロペラ格納配列内のオブジェクト全てを回転
            for (int i = intZero; i < enginePropera.Length; i++)
            {
                enginePropera[i].transform.DOLocalRotate(new Vector3(floatZero, properaRotationValue, floatZero), objectRotationTime, RotateMode.LocalAxisAdd);
            }
            
            //ジェットのパーティクルを再生
            jetParticle.Play();
        }
        else
        {
            //本体とプロペラの回転処理停止
            transform.DOKill();

            //全てのプロペラのTweenを止めるためプロペラ数ループ処理
            for(int i = intZero;i < enginePropera.Length; i++)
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
            //ジェットのパーティクルを再生
            jetParticle.Play();
        }
    }
}
