using UnityEngine;
using DG.Tweening;
using UnityEngine.InputSystem;
using System.Collections;
using System;

public class NormalGun : MonoBehaviour
{
    [SerializeField] private GameObject rotationBarrelBase = null;

    [SerializeField] private GameObject[] barrel = null;

    [SerializeField] private Bullet bullet = null;

    [SerializeField] private Transform bodyTransform = null;

    [SerializeField] private Transform firePos = null;

    [SerializeField] private float fireDelta = 0.0f;

    [SerializeField] private ParticleSystem fireEx = null;

    [SerializeField] private ParticleSystem overHiatSmoke = null;

    public enum GunStatus { STAY, FIRE, OVERHEAT }
    public GunStatus status = GunStatus.STAY;

    [SerializeField] private int gunDefence = 0;

    [SerializeField] private int fired = 0;

    [SerializeField] private float a = 0.0f;

    [SerializeField] public bool isUse = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //var keyBord = Keyboard.current;

        //if (keyBord == null)
        //{
        //    return;
        //}

        //var fKey = keyBord.fKey;

        if(isUse)
        {
            if(gunDefence > fired && status != GunStatus.OVERHEAT)
            {
                status = GunStatus.FIRE;
                if (a <= 50)
                {
                    a += 0.1f;
                }
            }

            
        }
        else
        {
            if(status != GunStatus.OVERHEAT)
            {
                status = GunStatus.STAY;
            }
            
            if(a > 0)
            {
                a -= 0.5f;
            }
            else
            {
                a = 0.0f;
            }
        }
        rotationBarrelBase.transform.DOLocalRotate(new Vector3(0f, a, 0f), 0.01f, RotateMode.LocalAxisAdd);

        if (status == GunStatus.FIRE)
        {
            fireDelta += Time.deltaTime;
            if (fireDelta >= 0.05f)
            {
                Bullet b = Instantiate(bullet);
                b.transform.position = firePos.position;
                b.BulletFire(bodyTransform);
                fired++;
                fireEx.Play();
                fireDelta = 0.0f;
            }
        }
        else if(status == GunStatus.OVERHEAT)
        {
            if (fired > 0)
            {
                fireDelta += Time.deltaTime;
                
            }
           

            if (fireDelta >= 0.05f)
            {
                fired--;
                fireDelta = 0.0f;
            }

            if (fired == 0)
            {
                status = GunStatus.STAY;
            }

            

        }
        else if(status == GunStatus.STAY)
        {
            if(fired > 0)
            {
                fireDelta += Time.deltaTime;
               
            }
           

            if (fireDelta >= 0.05f)
            {
                fired--;
                fireDelta = 0.0f;
            }

            fireEx.Stop();
        }

        if(fired > gunDefence)
        {
            status = GunStatus.OVERHEAT;
        }

        if(fired > 0)
        {
            overHiatSmoke.Play();
        }
        else
        {
            overHiatSmoke.Stop();
        }
    }

    private IEnumerator Guttring()
    {
        if(status == GunStatus.STAY)
        {
            for(int i = 0; i < 100; i++)
            {
                Bullet b = Instantiate(bullet);
                b.transform.position = transform.position;
                b.BulletFire(bodyTransform);
                fired++;
                yield return new WaitForSeconds(0.25f);
            }
        } 
        yield return new WaitForSeconds(gunDefence);
    }
}
