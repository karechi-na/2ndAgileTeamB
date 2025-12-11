using UnityEngine;
using DG.Tweening;
using System.Collections;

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

    [SerializeField] private ParticleSystem[] jetObject = null;

    [SerializeField] private float[] checkSpeed = default;

    [SerializeField] public float nowSpeed = 0.0f;

    [SerializeField] private JetColor jetState = JetColor.None;
    public enum JetColor 
    {
        [Tooltip("何も設定されていない状態")] None = -1,
        [Tooltip("通常ジェット")] normalJet = 0,
        [Tooltip("強ジェット")] higperJet = 1,
        [Tooltip("最大ジェット")] fullMaxJet = 2,
       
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
            transform.DOLocalRotate(new Vector3(floatZero, floatZero, 90f), objectRotationTime, RotateMode.LocalAxisAdd);

            //プロペラ格納配列内のオブジェクト全てを回転
            for (int i = intZero; i < enginePropera.Length; i++)
            {
                enginePropera[i].transform.DOLocalRotate(new Vector3(floatZero, properaRotationValue, floatZero), objectRotationTime, RotateMode.LocalAxisAdd);
            }


            switch (jetState) 
            {
                case JetColor.normalJet:
                    jetObject[0].Play();
                    jetObject[1].Stop();
                    jetObject[2].Stop();
                    break;
                case JetColor.higperJet:
                    jetObject[0].Stop();
                    jetObject[1].Play();
                    jetObject[2].Stop();
                    break;
                case JetColor.fullMaxJet:
                    jetObject[0].Stop();
                    jetObject[1].Stop();
                    jetObject[2].Play();
                    break;
            }

            if(nowSpeed < checkSpeed[0])
            {
                jetState = JetColor.normalJet;
            }
            else if (nowSpeed < checkSpeed[1])
            {
                jetState = JetColor.higperJet;
            }
            else if(nowSpeed >= checkSpeed[1])
            {
                jetState= JetColor.fullMaxJet;
            }

            //ジェットのパーティクルを再生
            //jetParticle.Play();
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
