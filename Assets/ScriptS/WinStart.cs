using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WinStart : MonoBehaviour {

	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		
	}
    //胜利动画播放完之后调用此方法
    public void Show()
    {
        GameManager._instaces.ShowStart();
    }
}
