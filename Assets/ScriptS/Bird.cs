using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bird : MonoBehaviour {
    //属性
    private bool isClick;

    //引用
    
    public float MaxDis = 3f;
    [HideInInspector]//在Inspector面板中隐藏
    public SpringJoint2D sp;
    private Rigidbody2D rb;
    //画线组件引用
    public LineRenderer Rline;
    public Transform RightPos;
    public Transform LeftPos;
    public LineRenderer Lline;

    public GameObject Boom;
    private TestMyTrail MyTrail;
    
    private void Awake()
    {
        sp = GetComponent<SpringJoint2D>();
        rb = GetComponent<Rigidbody2D>();
        MyTrail = GetComponent<TestMyTrail>();
    }

    void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
        if (isClick)//按下时
        {
            transform.position = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            //此时小鸟的坐标是世界坐标，而鼠标的坐标是屏幕坐标。需要转换
            //小鸟的坐标为主摄像机的坐标，但是。摄像机的Z轴代表的视距（负数），小鸟也相同的话，会移出2D平面，形成Z轴不同的3D平面
            //所以需要以下两种方法转换

            //transform.position += new Vector3(0, 0, 10);//每次获得摄像机坐标时，再在此基础上Z轴+10
            transform.position += new Vector3(0, 0, -Camera.main.transform.position.z);//减去摄像机的视距距离，即负负得正。且任何时候Z轴都满足0.
            if (Vector3.Distance(transform.position, RightPos.position)>MaxDis) //V3中的Distance（）返回两物体的距离（正数）
                //求出超出最大距离MaxDis时，小鸟该停留的位置（求出小鸟的向量->求出向量方向->得出此方向向量最大值.->重新规定小鸟的坐标）
            {
                Vector3 Pos = (transform.position - RightPos.position).normalized;//单位化向量(normalized将所求得的向量转化为单位向量，即方向)
                Pos *= MaxDis;//得出该方向的最大向量
                transform.position = Pos + RightPos.position;//将最大向量加上起始位置
            }
            Line();
        }
	}
 
    private void OnMouseDown()//按下鼠标（刚体目标）
    {
        isClick = true;
        rb.isKinematic = true;//有动力（不进行物理计算，即不会去理动力，惯性啥的）
    }
    private void OnMouseUp()//松台鼠标
    {
        isClick = false;
        rb.isKinematic = false;//无动力，计算物理（惯性）等价“Dynamic”
        Invoke("Fly", 0.1f);    //延时调用时为了让小鸟0.1s内差生动力，随后取消
        //Fly();
        //我懂了，改来改去，只是让刚体Body Type：Dynamic（进行物理计算）持续0.1s，即Dynamic只出现了0.1s我大概清楚了，IsKinematic勾选后不会计算物理方面的值，但是Dynamic是计算的，IsKinematic加上0.1S的延时调用。就让Dynamic运算了0.1s的值，所以速度就不会很快。做个实验：不对IsKinematic值做改变，也不延时调用，如果很快的拉一下小鸟和慢慢拉小鸟，两者的速度就不同（明显前者速度慢些），大概是因为前者Dynamic的运算时间很短，而后者很长。所以速度有差异。大概是这样解释的吧
        Rline.enabled = false;
        Lline.enabled = false;
    }
    void Fly()
    {
        MyTrail.TrailStart();
        sp.enabled = false;
        Invoke("Die", 4f);
       
    }
    //画线
    void Line()
    {
        Rline.enabled = true;
        Lline.enabled = true;
        Rline.SetPosition(0, RightPos.position);
        Rline.SetPosition(1, transform.position);
        Lline.SetPosition(0, LeftPos.position);
        Lline.SetPosition(1, transform.position);
    }
    
    void Die()
    {
        GameManager._instaces.Birds.Remove(this);
        Destroy(gameObject);
        Instantiate(Boom, transform.position, Quaternion.identity);
        GameManager._instaces.NextBird();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        MyTrail.InvokeClearTrail();
    }
}
