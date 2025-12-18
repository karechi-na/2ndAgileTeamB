using DG.Tweening;
using UnityEngine;

public class F22Mover : MonoBehaviour
{
    [SerializeField] private int lookObjectNumber = 0;

    [SerializeField] private Transform[] lookObjectTransforms = null;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void F22LookAt()
    {
        if(lookObjectTransforms[lookObjectNumber] != null)
        {
            transform.DOLookAt(lookObjectTransforms[lookObjectNumber].position, 3.0f).OnComplete(
            () =>
            {
                lookObjectNumber++;
                F22LookAt();
            });
        }
        
    }
}
