using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class WeaponHuch : MonoBehaviour
{
    [SerializeField] private GameObject leftHuch = null;
    
    [SerializeField] private GameObject rightHuch = null;

    [SerializeField] private GameObject leftFlontWingSlat = null;

    [SerializeField] private GameObject rightFlontWingSlat = null;

    [SerializeField] private GameObject leftBackWingSlat = null;

    [SerializeField] private GameObject rightBackWingSlat = null;

    [SerializeField] private bool huchOpen = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (huchOpen)
        {
            rightHuch.transform.DOLocalRotate(new Vector3(0f, 120f, 0f), 2f);
            leftHuch.transform.DOLocalRotate(new Vector3(0f, -120f, 0f), 2f);
        }
        else
        {
            rightHuch.transform.DOLocalRotate(new Vector3(0f, 0f, 0f), 2f);
            leftHuch.transform.DOLocalRotate(new Vector3(0f, -0f, 0f), 2f);
        }
    }

    /// <summary>
    /// 翼のスラットを動かすメソッド
    /// １が左前翼、２が右前翼、３が左後翼、４が右後翼、0がリセット
    /// </summary>
    /// <param name="slatNumber"></param>
    public void WingSlatMove(int slatNumber,bool right)
    {
        switch (slatNumber)
        {
            case 0:
                
                leftFlontWingSlat.transform.DOLocalRotate(new Vector3(0.0f, 0.0f, 0.0f), 1f);
                rightFlontWingSlat.transform.DOLocalRotate(new Vector3(0.0f, 0.0f, 0.0f), 1f);
                leftBackWingSlat.transform.DOLocalRotate(new Vector3(0.0f, 0.0f, 0.0f), 1f);
                rightBackWingSlat.transform.DOLocalRotate(new Vector3(0.0f, 0.0f, 0.0f), 1f);
                break;
            case 1:
                if (!right)
                {
                    leftFlontWingSlat.transform.DOLocalRotate(new Vector3(20.0f, 0.0f, 0.0f),1f);
                }
                else
                {
                    leftFlontWingSlat.transform.DOLocalRotate(new Vector3(-20.0f, 0.0f, 0.0f), 1f);
                }
                break;
            case 2:
                if (!right)
                {
                    rightFlontWingSlat.transform.DOLocalRotate(new Vector3(20.0f, 0.0f, 0.0f), 1f);
                }
                else
                {
                    rightFlontWingSlat.transform.DOLocalRotate(new Vector3(-20.0f, 0.0f, 0.0f), 1f);
                }
                break;
            case 3:
                if (!right)
                {
                    leftBackWingSlat.transform.DOLocalRotate(new Vector3(20.0f, 0.0f, 0.0f), 1f);
                }
                else
                {
                    leftBackWingSlat.transform.DOLocalRotate(new Vector3(-20.0f, 0.0f, 0.0f), 1f);
                }
                break;
            case 4:
                if (!right)
                {
                    rightBackWingSlat.transform.DOLocalRotate(new Vector3(20.0f, 0.0f, 0.0f), 1f);
                }
                else
                {
                    rightBackWingSlat.transform.DOLocalRotate(new Vector3(-20.0f, 0.0f, 0.0f), 1f);
                }
                break;
        }
            
    }
}
