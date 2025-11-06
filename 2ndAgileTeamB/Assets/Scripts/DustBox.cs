using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DustBox : MonoBehaviour
{
    [Header("チェックしたいシーン名")]
    [SerializeField] private string checkSceneName = "";

    [Header("現在のシーン")]
    [SerializeField] private Scene nowPlayScene = default;

    [SerializeField] private string nowSceneName = "";

    [Header("子オブジェクトの格納配列")]
    [SerializeField] private List<GameObject> childlenObjectList = new List<GameObject>();

    [Header("リストをチェックしているか否かのトリガー")]
    [SerializeField] private bool listChecking = false;

    [SerializeField] private int indexNum = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        nowPlayScene = SceneManager.GetActiveScene();

        nowSceneName = nowPlayScene.name;

        if(checkSceneName == nowPlayScene.name && !listChecking)
        {
            StartCoroutine(ChildCheckList());
        }
        
        if(checkSceneName != nowPlayScene.name)
        {
            listChecking = false;
        }
    }

    private IEnumerator ChildCheckList()
    {
        listChecking = true;

        for (int i = 0; i < Singleton.instance.dustIndex;i++)
        {
           childlenObjectList.Add(transform.GetChild(i).gameObject);
        }

        yield return new WaitForSeconds(0.2f);

        for (int i = 0;i < childlenObjectList.Count; i++)
        {
            Destroy(childlenObjectList[i].gameObject);
        }

        yield return new WaitForSeconds(0.2f);

        childlenObjectList.RemoveAll(item => item == null);

        
    }
}
