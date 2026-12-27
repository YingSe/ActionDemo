using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{


    [SerializeField] int maxHp=100;
    private Health _health;

    public Health health
    {
        get { return _health ?? (_health = new Health(maxHp)); }
    }

   
    public static Player Instance{get;private set;}
   public Animator animator;
   public CharacterController controller;
   public  PlayerControls controls;
   public Transform Vfx;
   public Attack attack;
    public Move move;
    public Die die;
   public Counter counter;
 
   private string attackId;              //当前对应特效
  
    void Awake()
    {
        Instance = this;
        animator=GetComponent<Animator>();
        controller=GetComponent<CharacterController>();
        controls=new PlayerControls();
        move=new Move(this,Camera.main);
        attack = new Attack(this);
        die = new Die(this);
        counter = new Counter(this,Camera.main);
        health.OnDied += die.Died;              //健康值订阅死亡事件
      
   
    }
    

    void OnEnable()
    {
        Cursor.lockState = CursorLockMode.Locked;
        controls.Enable();
        attack.InAttack();
    }

    void OnDisable()
    {
        controls.Disable();
        attack.OutAttack();
        Time.timeScale = 1f;
    }

    void Update()
    {
        
        attack.Tick();
        counter.Tick();
        if(counter.counterLock)return;
        move.Update();

        // if (Input.GetKeyDown(KeyCode.K))
        // {
        //     Effect("Daoguang03");
        // }
        List<Enemy> list = counter.GetWarningEnemy();                    //找到列表的的第一个怪物
        if (list.Count == 0) return;
        Enemy target=list[0];
    }

    void OnAnimatorMove()
    {
        move.OnAnimatorMove();
    }


    [SerializeField] private Vector3 center;   //偏移位置
    [SerializeField]  Vector3 length;     //触发事件碰撞盒大小
    private readonly Collider[] buffer=new Collider[16];    //结果缓冲区:16个命中容量
    [SerializeField]  LayerMask targetMask;
    public void hit()
    {
        bool crit = false;
        Vector3 targetPos=transform.position+transform.rotation*center;        //把判定范围随着角色的方向转
       int count=Physics.OverlapBoxNonAlloc(
           targetPos,length, buffer,transform.rotation,targetMask, QueryTriggerInteraction.Ignore);
       bool hitAny = false;                 //防止打到多个敌人顿针重复
       for (int i = 0; i < count; i++)
       {
           Collider col = buffer[i];
           if (col == null) continue;
           Enemy e = col.GetComponentInParent<Enemy>();
           if (e == null) continue;
           
           e.TakeDamage(10,crit);
           
           Vector3 point=col.ClosestPoint(transform.position+Vector3.up*1.2f);
           Quaternion rot=Quaternion.LookRotation(point - transform.position);
           VFXManager.Instance.PlayHit(attackId,point,rot);
           
           
           hitAny = true;
       }
       if(hitAny)HitStop();
    }
    void OnDrawGizmosSelected()
    {
        if (this == null) return;
        Vector3 targetPos=transform.position+transform.rotation*center;           //把判定范围随着角色的方向转
        Gizmos.color = Color.red;
        Gizmos.matrix = Matrix4x4.TRS(targetPos, transform.rotation, Vector3.one);
        Gizmos.DrawWireCube(Vector3.zero,length*2f);
        
        
        Gizmos.matrix = Matrix4x4.identity;      // ← 必须重置,否则球被 ①的 TRS 影响
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, Counter.CheckRange);
        
        
     
    }
    public void TakeDamage(int damage)
    {
        health.TakeDamage(damage);
    }

    IEnumerator SlowTime(float scale,float realSeconds)                     //修改时间方法
    {
        Time.timeScale = scale;
        yield return new WaitForSecondsRealtime(realSeconds);
        Time.timeScale = 1f;
    }

    public void Slow()                              //弹刀触发顿针
    {
       // if (!counter.canFreeze) return;                
        counter.canFreeze=false;                                 //防止多次触发
        StartCoroutine(SlowTime(.4f,.3f));                   
    }

    public void HitStop()                           //攻击顿针
    {
        StartCoroutine(SlowTime(1f,0f));
    }
    

    public void CounterLock()
    {
        counter.counterLock=false;
    }

    public void Effect(string vfxId)
    {
        attackId=vfxId;
        VFXManager.Instance.Play(vfxId,transform.position,transform.rotation);
    }
}
