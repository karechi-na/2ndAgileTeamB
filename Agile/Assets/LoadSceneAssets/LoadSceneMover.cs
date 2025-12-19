using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Unity.VisualScripting;


public class LoadSceneMover : MonoBehaviour
{
    [SerializeField] private F22 f22Object = null;

    [SerializeField] private Transform sceneCamera = null;

    [SerializeField] private Transform[] cameraPosition = null;

    [SerializeField] private int cameraPositionNumber = 0;

    [Header("最初に設定してあるスカイボックス")]
    [SerializeField] private Material firstSkyBox = null;

    [Header("変更先のスカイボックス")]
    [SerializeField] private Material secondSkyBox = null;

    [SerializeField] private Transform[] enemyF22 = null;

    [SerializeField] private WeaponHuch huch = null;

    [SerializeField] private LoadSceneMissile missile = null;

    [SerializeField] private GameObject playerExplosionPrefab = null;
    [SerializeField] private GameObject playerExplosionEffect = null;

    private float skippingTime = 0.0f;

    [Header("ロードシーンのアニメーション終了時にtrueになるフラグ")]
    public bool loadComplete = false;

    [Header("画面暗転用Image")]
    [SerializeField] private Image blackOutImage = null;

    void Start()
    {
        if (firstSkyBox != null)
        {
            StartCoroutine(LoadStart());
        }

    }

    // Update is called once per frame
    void Update()
    {
        if (skippingTime < 5.1f)
        {
            skippingTime += Time.deltaTime;
        }

        sceneCamera.LookAt(f22Object.transform.position);

        if (cameraPositionNumber == 2)
        {
            sceneCamera.position = cameraPosition[cameraPositionNumber].position;
        }

        if (cameraPositionNumber == 4)
        {
            f22Object.transform.DOLookAt(cameraPosition[cameraPositionNumber].position, 3.0f);
        }

        if (cameraPositionNumber == 5)
        {
            sceneCamera.position = cameraPosition[cameraPositionNumber].position;
            enemyF22[1].DOLookAt(f22Object.transform.position, 5.5f);
            enemyF22[2].DOLookAt(f22Object.transform.position, 6.75f);
        }

        if (cameraPositionNumber >= 5 && cameraPositionNumber < 7)
        {
            enemyF22[0].DOLookAt(f22Object.transform.position, 1f);
            sceneCamera.LookAt(enemyF22[0]);
        }

        if (cameraPositionNumber == 7)
        {

        }

        if (skippingTime > 5.0f)
        {
            if (Singleton.instance.gamePads[0].aButton.isPressed ||
                Singleton.instance.gamePads[1].aButton.isPressed ||
                Singleton.instance.gamePads[2].aButton.isPressed ||
                Singleton.instance.gamePads[3].aButton.isPressed)
            {
                loadComplete = true;
            }
        }
    }

    private IEnumerator LoadStart()
    {
        sceneCamera.transform.position = cameraPosition[cameraPositionNumber].position;
        yield return new WaitForSeconds(2.5f);
        cameraPositionNumber++;
        yield return new WaitForSeconds(0.75f);
        f22Object.Accel += 1;
        sceneCamera.DOMove(new Vector3(cameraPosition[cameraPositionNumber].position.x, cameraPosition[cameraPositionNumber].position.y, cameraPosition[cameraPositionNumber].position.z), 3.0f);
        yield return new WaitForSeconds(3.1f);
        f22Object.Accel++;
        yield return new WaitForSeconds(1.5f);
        cameraPositionNumber++;
        f22Object.Accel = 6;
        yield return new WaitForSeconds(3.5f);
        cameraPositionNumber++;
        sceneCamera.position = cameraPosition[cameraPositionNumber].position;
        yield return new WaitForSeconds(1.5f);
        cameraPositionNumber++;
        yield return new WaitForSeconds(7.0f);
        cameraPositionNumber++;
        RenderSettings.skybox = secondSkyBox;
        DynamicGI.UpdateEnvironment();
        yield return new WaitForSeconds(7.0f);
        cameraPositionNumber++;
        sceneCamera.position = cameraPosition[cameraPositionNumber].position;
        sceneCamera.transform.parent = cameraPosition[cameraPositionNumber].transform;
        yield return new WaitForSeconds(0.5f);
        //huch.huchOpen = true;
        sceneCamera.DOLookAt(missile.transform.position, 4f);
        yield return new WaitForSeconds(3.5f);
        cameraPositionNumber++;
        sceneCamera.transform.parent = null;
        sceneCamera.transform.position = cameraPosition[cameraPositionNumber].position;
        sceneCamera.transform.parent = cameraPosition[cameraPositionNumber];
        StartCoroutine(missile.MissileFire());
        var f22Look = f22Object.GetComponent<F22Mover>();
        f22Look.F22LookAt();
        cameraPositionNumber++;
    }

    public IEnumerator LoadEndMove()
    {
        GameObject cameraPosition = new GameObject();
        cameraPosition.name = "endCamPos";
        cameraPosition.transform.position = new Vector3(f22Object.transform.position.x + 100, f22Object.transform.position.y + 150, f22Object.transform.position.z - 100);
        sceneCamera.transform.parent = null;
        sceneCamera.position = cameraPosition.transform.position;
        sceneCamera.LookAt(f22Object.transform.position);
        f22Object.Accel = 0;
        //f22Object.maxPower = 0;
        //f22Object.RBD.linearVelocity = Vector3.zero;

        // Render非表示
        foreach (Renderer renderer in f22Object.gameObject.GetComponentsInChildren<Renderer>())
        {
            renderer.enabled = false;
        }

        // 爆発演出用プレハブ(機体)を生成
        // 生成した機体プレハブのクラスを取得
        GameObject deathPrefab = Instantiate(playerExplosionPrefab, f22Object.transform.position, Quaternion.identity);
        FragmentMove fragmentMove = deathPrefab.GetComponent<FragmentMove>();

        // 爆発演出用プレハブ(爆破エフェクト)を生成
        // 生成した爆破エフェクトプレハブのクラスを取得
        GameObject deathEffect = Instantiate(playerExplosionEffect, f22Object.transform.position, Quaternion.identity);
        DestroyExplosionParticle destroyExplosionParticle = deathEffect.GetComponent<DestroyExplosionParticle>();

        // 各プレハブの爆破処理を実行
        fragmentMove.Explode(); // 機体爆散処理呼び出し
        StartCoroutine(destroyExplosionParticle.ExplosionStart()); // 爆破エフェクトコルーチン呼び出し

        Debug.Log("1");

        // 5秒待機(2秒待機 + 3秒で画面暗転)
        // yield return null;

        Debug.Log("12");

        Debug.Log("Is this alive? " + this);
        Debug.Log("GameObject active? " + gameObject.activeInHierarchy);
        Debug.Log("MonoBehaviour enabled? " + enabled);

        Debug.Log("Before Fade");
        var t = DOTween.To(
            () => blackOutImage.color.a,
            a => blackOutImage.color = new Color(0, 0, 0, a),
            1f,
            3f
        ).SetUpdate(true); // TimeScale無視

        yield return t.WaitForCompletion();


        //yield return blackOutImage.DOFade(1, 3.0f);//.WaitForCompletion()

        Debug.Log("3");

        loadComplete = true;
    }
}
