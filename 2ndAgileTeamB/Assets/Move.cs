using UnityEngine;
using DG.Tweening;
using UnityEngine.InputSystem;

public class Move : MonoBehaviour
{
    [SerializeField] private Rigidbody rb = null;

    [SerializeField] private float moveSpeed = 0.0f;

    [SerializeField] private Vector3 input = Vector3.zero;

    [SerializeField] private WeaponHuch ww = null;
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

        rb.linearVelocity = transform.rotation * new Vector3(0f, 0f, moveSpeed);

        

        float eulerAngleZ = transform.eulerAngles.z;

        if(wKey.isPressed)
        {
            input.x -= 0.01f;
            //transform.DORotate(new Vector3(-10f, 0f, 0f), 1f, RotateMode.WorldAxisAdd);

            //if(eulerAngleZ <= 20f && eulerAngleZ >= -20f)
            //{
            //}
            //else
            //{
            //    transform.DORotate(new Vector3(0f, 10f, 0f), 1f, RotateMode.WorldAxisAdd);
            //}

            ww.WingSlatMove(1, false);
            ww.WingSlatMove(2, false);
            ww.WingSlatMove(3, false);
            ww.WingSlatMove(4, false);
        }
        else if (sKey.isPressed)
        {
            //transform.DORotate(new Vector3(10f, 0f, 0f), 1f, RotateMode.WorldAxisAdd);
            //if(eulerAngleZ <= 20f && eulerAngleZ >= -20f)
            //{
            //}
            //else
            //{
            //    transform.DORotate(new Vector3(0f, -10f, 0f), 1f, RotateMode.WorldAxisAdd);
            //}
            input.x += 0.01f;
            ww.WingSlatMove(1, true);
            ww.WingSlatMove(2, true);
            ww.WingSlatMove(3, true);
            ww.WingSlatMove(4, true);
        }
        else
        {
            if (input.x > 0.0f)
            {
                input.x -= 0.01f;
            }
            else if (input.x < 0.0f)
            {
                input.x += 0.01f;
            }
            else
            {
                input.x = 0.0f;
            }

            ww.WingSlatMove(0, false);
        }

        rb.AddTorque(input, ForceMode.Impulse);
        if (dKey.isPressed)
        {
            // transform.DORotate(new Vector3(0f, 0f, -10f), 1f, RotateMode.WorldAxisAdd);
            input.z += 0.01f;
            ww.WingSlatMove(1, true);
            ww.WingSlatMove(2, false);
            ww.WingSlatMove(3, true);
            ww.WingSlatMove(4, false);
        }
        else if (aKey.isPressed)
        {
            //transform.DORotate(new Vector3(0f, 0f, 10f), 1f, RotateMode.WorldAxisAdd);
            input.z -= 0.01f;
            ww.WingSlatMove(1, false);
            ww.WingSlatMove(2, true);
            ww.WingSlatMove(3, false);
            ww.WingSlatMove(4, true);
        }
        else
        {
            if(input.z > 0.0f)
            {
                input.z -= 0.01f;
            }
            else if(input.z < 0.0f)
            {
                input.z += 0.01f;
            }
            else 
            {
                input.z = 0.0f;
            }

            ww.WingSlatMove(0, false);
        }

        if (spaseKey.isPressed)
        {
            transform.DORotate(new Vector3(0f, transform.eulerAngles.y, 0f), 1f);
        }
    }
}
