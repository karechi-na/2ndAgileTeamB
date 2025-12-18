using UnityEngine;
using DG.Tweening;
using UnityEngine.InputSystem;

//未使用スクリプト
public class Move : MonoBehaviour
{
    [SerializeField] private Rigidbody rb = null;

    [SerializeField] private float moveSpeed = 0.0f;

    [SerializeField] private Vector3 input = Vector3.zero;

    [SerializeField] private WeaponHuch ww = null;

    [SerializeField] private Flare flare = null;

    [SerializeField] private bool rotation = false;

    [SerializeField] private Misairu[] misairu = null;

    [SerializeField] private int misairuNum = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        var keyBord = Keyboard.current;

        if (keyBord == null)
        {
            return;
        }

        var aKey = keyBord.aKey;

        var dKey = keyBord.dKey;

        var wKey = keyBord.wKey;

        var sKey = keyBord.sKey;

        var spaseKey = keyBord.spaceKey;

        var shift = keyBord.shiftKey;

        var enter = keyBord.enterKey;

        var alt = keyBord.altKey;

        rb.linearVelocity = transform.rotation * new Vector3(0f, 0f, moveSpeed);

        if (alt.isPressed)
        {
            rotation = false;
        }
        else
        {
            rotation = true;
        }

            float eulerAngleZ = transform.eulerAngles.z;

        if(wKey.isPressed)
        {
            input.x -= 0.01f;

            transform.DORotate(new Vector3(-20.0f, 0.0f, 0.0f), 1f, RotateMode.LocalAxisAdd);

            ww.WingSlatMove(1, false);
            ww.WingSlatMove(2, false);
            ww.WingSlatMove(3, false);
            ww.WingSlatMove(4, false);
        }
        else if (sKey.isPressed)
        {
            transform.DORotate(new Vector3(20.0f, 0.0f, 0.0f), 1f, RotateMode.LocalAxisAdd);
            input.x += 0.01f;
            ww.WingSlatMove(1, true);
            ww.WingSlatMove(2, true);
            ww.WingSlatMove(3, true);
            ww.WingSlatMove(4, true);
        }
        else
        {
            input.x = 0;

            ww.WingSlatMove(0, false);
        }

        if (rotation)
        {
            //rb.AddTorque(input, ForceMode.Impulse);
        }
        else
        {
          //  rb.AddTorque(Vector3.zero, ForceMode.Impulse);
        }

        if (dKey.isPressed)
        {
            transform.DORotate(new Vector3(0.0f, 0.0f, -20.0f), 1f, RotateMode.LocalAxisAdd);
            input.z += 0.01f;
            ww.WingSlatMove(1, true);
            ww.WingSlatMove(2, false);
            ww.WingSlatMove(3, true);
            ww.WingSlatMove(4, false);
        }
        else if (aKey.isPressed)
        {
            transform.DORotate(new Vector3(0.0f, 0.0f, 20.0f), 1f, RotateMode.LocalAxisAdd);
            input.z -= 0.01f;
            ww.WingSlatMove(1, false);
            ww.WingSlatMove(2, true);
            ww.WingSlatMove(3, false);
            ww.WingSlatMove(4, true);
        }
        else
        {
            input.z = 0;

            ww.WingSlatMove(0, false);
        }

        if (spaseKey.isPressed)
        {
            transform.DORotate(new Vector3(0f, transform.eulerAngles.y, 0f), 1f);
        }

        if (enter.wasPressedThisFrame)
        {
            
            bool flareCon = flare.FlareCondition();
            if (!flareCon)
            {
                flare.FlareSet();
            }
        }

        if (alt.wasPressedThisFrame)
        {
            if (ww.huchOpen)
            {
                if (!misairu[misairuNum].isEngineOn)
                {
                    misairu[misairuNum].MissillFire();
                    misairuNum++;
                    if (misairuNum >= 2)
                    {
                        misairuNum = 0;
                    }
                }
                
            }
            else
            {
                ww.huchOpen = true;
            }
        }
        
    }
}
