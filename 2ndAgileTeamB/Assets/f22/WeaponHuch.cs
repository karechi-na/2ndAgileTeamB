using UnityEngine;
using DG.Tweening;

/// <summary>
/// 戦闘機武器庫と翼の挙動
/// </summary>
public class WeaponHuch : MonoBehaviour
{
    private static readonly float zeroFloat = 0.0f;
    [Header("武器庫ハッチの左側オブジェクト")]
    [SerializeField] private GameObject leftHuch = null;

    [Header("武器庫ハッチの右側オブジェクト")]
    [SerializeField] private GameObject rightHuch = null;

    [Header("左前翼のスラット")]
    [SerializeField] private GameObject leftFlontWingSlat = null;

    [Header("右前翼のスラット")]
    [SerializeField] private GameObject rightFlontWingSlat = null;

    [Header("左尾翼のスラット")]
    [SerializeField] private GameObject leftBackWingSlat = null;

    [Header("右尾翼のスラット")]
    [SerializeField] private GameObject rightBackWingSlat = null;

    [Header("ハッチが開いているかのトリガー")]
    [SerializeField] public bool huchOpen = false;

    [Header("ハッチの開閉速度")]
    [SerializeField] private float huchMoveTime = 0.0f; //2

    [Header("開閉時のハッチの角度")]
    [SerializeField] private float openHuchAngle = 0.0f; //120||-120

    [Header("スラットの動く速度")]
    [SerializeField] private float slatMoveTime = 0.0f;　//1

    [Header("スラットの動く角度")]
    [SerializeField] private float slatAngle = 0.0f; //-20||20

    /// <summary>
    /// 更新
    /// </summary>
    private void Update()
    {
        //ハッチのトリガーがオンだったら左右のハッチの扉の角度を変える　オフのときは閉じる
        if (huchOpen)
        {
            rightHuch.transform.DOLocalRotate(new Vector3(zeroFloat, openHuchAngle, zeroFloat), huchMoveTime);
            leftHuch.transform.DOLocalRotate(new Vector3(zeroFloat, -openHuchAngle, zeroFloat), huchMoveTime);
        }
        else
        {
            rightHuch.transform.DOLocalRotate(Vector3.zero, huchMoveTime);
            leftHuch.transform.DOLocalRotate(Vector3.zero, huchMoveTime);
        }
    }

    /// <summary>
    /// 翼のスラットを動かすメソッド
    /// １が左前翼、２が右前翼、３が左後翼、４が右後翼、0がリセット
    /// </summary>
    /// <param name="slatNumber"></param>
    public void WingSlatMove(int slatNumber,bool right)
    {
        //引数ごとにスラットの角度を変える
        switch (slatNumber)
        {
            case 0:
                
                leftFlontWingSlat.transform.DOLocalRotate(Vector3.zero, slatMoveTime);
                rightFlontWingSlat.transform.DOLocalRotate(Vector3.zero, slatMoveTime);
                leftBackWingSlat.transform.DOLocalRotate(Vector3.zero, slatMoveTime);
                rightBackWingSlat.transform.DOLocalRotate(Vector3.zero, slatMoveTime);
                break;
            case 1:
                if (!right)
                {
                    leftFlontWingSlat.transform.DOLocalRotate(new Vector3(slatAngle, zeroFloat,zeroFloat),slatMoveTime);
                }
                else
                {
                    leftFlontWingSlat.transform.DOLocalRotate(new Vector3(-slatAngle, zeroFloat, zeroFloat), slatMoveTime);
                }
                break;
            case 2:
                if (!right)
                {
                    rightFlontWingSlat.transform.DOLocalRotate(new Vector3(slatAngle, zeroFloat, zeroFloat), slatMoveTime);
                }
                else
                {
                    rightFlontWingSlat.transform.DOLocalRotate(new Vector3(-slatAngle, zeroFloat, zeroFloat), slatMoveTime);
                }
                break;
            case 3:
                if (!right)
                {
                    leftBackWingSlat.transform.DOLocalRotate(new Vector3(slatAngle, zeroFloat, zeroFloat), slatMoveTime);
                }
                else
                {
                    leftBackWingSlat.transform.DOLocalRotate(new Vector3(-slatAngle, zeroFloat, zeroFloat), slatMoveTime);
                }
                break;
            case 4:
                if (!right)
                {
                    rightBackWingSlat.transform.DOLocalRotate(new Vector3(slatAngle, zeroFloat, zeroFloat), slatMoveTime);
                }
                else
                {
                    rightBackWingSlat.transform.DOLocalRotate(new Vector3(-slatAngle, zeroFloat, zeroFloat), slatMoveTime);
                }
                break;
        }
            
    }
}
