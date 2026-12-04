using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pig : MonoBehaviour {
    public float MaxSpeed=8f;
    public float MinSpeed=4f;
    public bool IsPig;
    public int PigBlood=2;
    
    private SpriteRenderer Sr;
    public Sprite Hurt;
    public GameObject Boom;
    public GameObject Score;
	// Use this for initialization
    private void Awake()
    {
        Sr = GetComponent<SpriteRenderer>();
        
    }
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		
	}

    private void OnCollisionEnter2D(Collision2D collision)
    {
        
        if (collision.relativeVelocity.magnitude>MaxSpeed)
        {
            print(collision.relativeVelocity.magnitude);
            Die();
        }
        else if(collision.relativeVelocity.magnitude < MaxSpeed && collision.relativeVelocity.magnitude > MinSpeed)
        {
            if (PigBlood == 0)
            {
                print(collision.relativeVelocity.magnitude);
                Die();
            }
            else
            {
                PigBlood -= 1;
                print(collision.relativeVelocity.magnitude);
                Sr.sprite = Hurt;
            }
            
        }
    }
    private void Die()
    {
        if (IsPig)
        {
            GameManager._instaces.Pig.Remove(this);
        }
        Destroy(gameObject);
        Instantiate(Boom, transform.position, Quaternion.identity);//一定情况下实例化出的对象坐标为V3(0，0，0)。暂且可能是因为动画的原因。
        print(Boom.transform.position);
        GameObject PigScore = Instantiate(Score, transform.position + new Vector3(0, 1f,0), Quaternion.identity);
        Destroy(PigScore, 1f);

        
    }
}
