using JetBrains.Annotations;
using UnityEngine;

public class State : MonoBehaviour
{
    protected int MAX_LIFE = 3;
    protected int MAX_HEALTH = 100;
    //목숨, 체력을 사용 시
    public int life = 1;
    public int health = 100;

    //행동 가능 여부를 판단하는 필드, 각 조건에 대해서는 상속을 받는 클래스에서 구체화 
    [SerializeField] protected bool canAct = true;
    public bool CanAct { get { return canAct; }  set { canAct = value; } }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public virtual void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Die();
        }
    }

    public virtual void Die()
    {
        if (life > 0)
        {
            life--;
            health = MAX_HEALTH;
        }
        else
        {
            //죽음 처리
            CanAct = false;
            Debug.Log("Player is dead");
        }
    }

    public virtual bool CheckCanAct()
    {
        if (life <= 0 || health <= 0)
        {
            CanAct = false;
        }
        else
        {
            CanAct = true;
        }

        return CanAct;
    }

}
