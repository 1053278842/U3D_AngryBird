using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour {
    public List<Bird>  Birds;
    public List<Pig> Pig;
    private Vector3 StartBirdPos;//初始位置
    private Quaternion StartBirdQuaternion;//起始角度

    public static GameManager _instaces;//定义一个单例

    public GameObject win;
    public GameObject lose;
    public GameObject[] Starts;

    private void Awake()
    {
        _instaces = this;//单例赋值
        if (Birds.Count>0)
        {
            StartBirdPos = Birds[0].transform.position;
            StartBirdQuaternion = Birds[0].transform.rotation;
        }
       
    }
	// Use this for initialization
	void Start () {
        Initialized();//初始化小鸟绑定的位置
	}
	
	// Update is called once per frame
	void Update () {
		
	}
    private void Initialized()
    {
        for (int i = 0; i < Birds.Count; i++)
        {
            if (i==0)//默认第一只
            {
                Birds[i].enabled = true;//代码可用
                Birds[i].sp.enabled = true;
                Birds[i].transform.position = StartBirdPos;
                Birds[i].transform.rotation = StartBirdQuaternion;
            }
            else
            {
                Birds[i].enabled = false ;
                Birds[i].sp.enabled = false;
            }
        }
    }

    //是否启动下一只小鸟，即判断输赢
    public void NextBird()
    {
        if (Pig.Count>0)
        {
            if (Birds.Count>0)
            {
                Initialized();//重新初始化小鸟
            }
            else
            {
                lose.SetActive(true);
                print("失败");
            }
        }
        else
        {
            win.SetActive(true);
            print("Win!");
        }
    }

    public void ShowStart()
    {
        StartCoroutine("Show");
    }
    IEnumerator Show()
    {
        for (int i = 0; i < Birds.Count + 1; i++)
        {
            yield return new WaitForSeconds(0.3f);
            Starts[i].SetActive(true);
        }
    }


}
