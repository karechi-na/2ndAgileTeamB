using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class DestroyExplosionParticle : MonoBehaviour
{
    [SerializeField] private GameObject explosionSphere = null;

    [SerializeField] private GameObject explosionLightObject = null;

    [SerializeField] private GameObject[] Rainbows = null;

    [SerializeField] private Renderer[] rainbowRenderes = null;

    [SerializeField] private Vector3 explosionMaxScale = Vector3.zero;

    [SerializeField] private Material[] useRainbowMaterial = null;

    [SerializeField] private Material useExplosionMaterial = null;

    [SerializeField] private Material useExplosionLightMaterial = null;

    [SerializeField] private Renderer otherExplosionRenderer = null;
    
    [SerializeField] private Renderer[] otherExplosionLightRenderer = null;

    [SerializeField] private bool isAction = false;

    [SerializeField] private Light explosionPointLight = null;
    /// <summary>
    /// 生成された瞬間一番最初に処理
    /// </summary>
    private void Awake()
    {
        //虹オブジェクトのレンダラーを取得するためのループ
        for(int i = 0; i < Rainbows.Length; i++)
        {
            rainbowRenderes[i] = Rainbows[i].GetComponent<Renderer>();
        }

        //1つの虹オブジェクトに含まれるマテリアルの数分だけマテリアルを生成
        Material[] changeRainbowMaterial = new Material[rainbowRenderes[0].materials.Length];

        //生成したマテリアルに虹オブジェクトのマテリアルをコピー
        for (int i = 0; i < changeRainbowMaterial.Length; i++)
        {
            changeRainbowMaterial[i] = rainbowRenderes[0].materials[i];
        }

        //使用するマテリアル配列にコピー生成したマテリアルを全て格納
        useRainbowMaterial = changeRainbowMaterial;

        //虹オブジェクトのマテリアルをコピー生成したまてりある
        for(int i = 0; i < rainbowRenderes.Length; i++)
        {
            rainbowRenderes[i].materials = useRainbowMaterial;

        }

        Renderer explosionSphereMaterial = explosionSphere.GetComponent<Renderer>();


        Material explosionMaterial = new Material(explosionSphereMaterial.material);

        useExplosionMaterial = explosionMaterial;

        explosionSphereMaterial.material = useExplosionMaterial;

        otherExplosionRenderer.material = useExplosionMaterial;

        Renderer explosionLightRendere =explosionLightObject. GetComponent<Renderer>();       

        Material lightMaterial = new Material(explosionLightRendere.material);

        useExplosionLightMaterial = lightMaterial;

        explosionLightRendere.material = useExplosionLightMaterial;

        for (int i = 0; i < otherExplosionLightRenderer.Length; i++)
        {

            otherExplosionLightRenderer[i].material = useExplosionLightMaterial;
        }
    }
   
    /// <summary>
    /// 爆破開始
    /// </summary>
    /// <returns></returns>
    public IEnumerator ExplosionStart()
    {
        //数値変更　　　変えたい数値　　　　　　　　　　　　　　　　　　　　　　　　　目標数値　目標時間
        DOTween.To(() => explosionPointLight.range, x => explosionPointLight.range = x, 50f, 2.0f);

        //各オブジェクト拡大
        Rainbows[1].transform.DOScale(explosionMaxScale *2 , 0.25f);
        Rainbows[0].transform.DOScale(explosionMaxScale , 0.25f);
        explosionSphere.transform.DOScale(explosionMaxScale*5, 2.5f);


        yield return new WaitForSeconds(1.5f);

        //虹オブジェクトのマテリアルのアルファ値を0にするためのループ処理
        for (int i = 0; i < useRainbowMaterial.Length; i++)
        {
            useRainbowMaterial[i].DOColor(new Color32(255, 255, 255, 0), 3f).OnComplete(
                () =>
                {
                    //useRainbowMaterial[i].EnableKeyword("_EMISSION");
                    //useRainbowMaterial[i].SetColor("_EmissionColor", new Color(0, 0, 0) * 0);
                }
                );

        }

        //爆破光オブジェクトのマテリアルのアルファ値を0にする
        useExplosionLightMaterial.DOColor(new Color32(255, 255, 255, 0), 1f).OnComplete(
            () =>
            {
                //useExplosionLightMaterial.EnableKeyword("_EMISSION");
                //useExplosionLightMaterial.SetColor("_EmissionColor", new Color(0, 0, 0) *0);
            }
            );

        //LightのRangeを6秒かけて0にする
        DOTween.To(() => explosionPointLight.range, x => explosionPointLight.range = x, 0f, 6.0f);

        //爆破オブジェクトのアルファ値を0にする
        useExplosionMaterial.DOColor(new Color32(255, 255, 255, 0), 3f).OnComplete(
            () =>
            {
                //useExplosionMaterial.EnableKeyword("_EMISSION");
                //useExplosionMaterial.SetColor("_EmissionColor", new Color(0, 0, 0) * 0);
            }
            );
        //Destroy(gameObject);
    }
}
