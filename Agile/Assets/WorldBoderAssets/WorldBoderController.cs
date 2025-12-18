using UnityEngine;
using DG.Tweening;

/// <summary>
/// ワールドボーダーのスクリプト
/// (プレイヤーが複数いる場合はその人数分別のマテリアルを設定しなければならない)
/// </summary>
public class WorldBoderController : MonoBehaviour
{
    [Header("ボーダーのレンダラーリスト")]
    [SerializeField] private Renderer[] boderObjectRenderer = null;

    [Header("コピー元のマテリアル　[プレイヤーごとに違うマテリアルを設定して使う]")]
    [SerializeField] private Material originalBoderMaaterial = null;

    [Header("ゲームシーン中で使用するボーダーのマテリアル")]
    [SerializeField] private Material useBoderMaterial = null;

    [Header("プレイヤーのTransform")]
    [SerializeField] private Transform playerTransform = null;

    [Header("プレイヤーとの距離")]
    [SerializeField] private float playerDistance = 0.0f;

    [Header("ボーダーを可視化する距離")]
    [SerializeField] private float boderVisualizationDistance = 0.0f;

    [Header("ゲームスタート時にマテリアルを作るかどうかのフラグ")]
    [SerializeField] private bool isStartMaterialCreateing = false;

    [Header("マテリアルをすでに生成したかのフラグ")]
    [SerializeField] private bool isMaterialCreated = false;

    [Header("不可視のボーダーカラー")]
    [SerializeField] private Color32 invisibleBoderColor = new Color32(0, 0, 0, 0);

    [Header("可視化したボーダーカラー")]
    [SerializeField] private Color32 visualizationBoderColor = new Color32(0, 0, 0, 0);

    [Header("カラーの変更速度")]
    [SerializeField] private float colorChangeTime = 0.0f;
    /// <summary>
    /// ゲーム開始時処理
    /// </summary>
    void Start()
    {
        //ボーダーに使うマテリアルを元のマテリアルを元に生成し設定
        if (isStartMaterialCreateing && originalBoderMaaterial != null)
        {
            Material copyBoderMaterial = new Material(originalBoderMaaterial);
            useBoderMaterial = copyBoderMaterial;
            for (int i = 0; i < boderObjectRenderer.Length; i++)
            {
                boderObjectRenderer[i].material = useBoderMaterial;
            }

            isMaterialCreated = true;
        }

        invisibleBoderColor = new Color32(0,0,0,0);

        visualizationBoderColor = new Color32(255,255,255,255);

        useBoderMaterial.DOColor(invisibleBoderColor,colorChangeTime);
    }

    /// <summary>
    /// 更新
    /// </summary>
    void Update()
    {
        //プレイヤーとボーダーの距離を常に計算
        playerDistance = Vector3.Distance(transform.position, playerTransform.position);

        //プレイヤーが設定した距離よりも接近したらマテリアルのアルファ値を255に、それよりも離れているなら0にする。
        if(boderVisualizationDistance >= playerDistance)
        {
            //使用マテリアルが未生成ならマテリアルを設定
            if (!isMaterialCreated)
            {
                UseMaterialSetting();
            }
            else
            {
                useBoderMaterial.DOColor(visualizationBoderColor,colorChangeTime);
            }
        }
        else
        {
            //使用マテリアルが未生成ならマテリアルを設定
            if (!isMaterialCreated)
            {
                UseMaterialSetting();
            }
            else
            {
                useBoderMaterial.DOColor(invisibleBoderColor, colorChangeTime);
            }
        }
    }

    /// <summary>
    /// ボーダーのマテリアルをコピーして設定するメソッド
    /// </summary>
    public void UseMaterialSetting()
    {
        if(!isMaterialCreated && originalBoderMaaterial != null)
        {
            //ボーダーに使うマテリアルを元のマテリアルを元に生成し設定
            Material copyBoderMaterial = new Material(originalBoderMaaterial);
            useBoderMaterial = copyBoderMaterial;
            for (int i = 0; i < boderObjectRenderer.Length; i++)
            {
                boderObjectRenderer[i].material = useBoderMaterial;
            }

            isMaterialCreated = true;
        }
    }
}
