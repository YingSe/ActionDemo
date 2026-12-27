using System.Collections;
using UnityEngine;


    public class Enemy :MonoBehaviour
    {
        [SerializeField] private GameObject warning;
        [SerializeField] int maxHp=100;
        private Health _health;
        public Health health
        {
            get
            {
                return _health ?? (_health = new Health(maxHp));
            }
        }
        public Animator anim;
        private float attackCold=1f;
        private float nextAttack;
        bool attacking;
        private bool isDead=false;      //是否死亡
        public bool IsDead             //是否死亡清除
        {
            get
            {
                return isDead;
            }
        }
        private string currentState="Idle";
        public Transform player;
        private static readonly string[] ComboStates =
        {
            "Monster_Durahan_Ani_Attack_01_01", "Monster_Durahan_Ani_Attack_02", "Monster_Durahan_Ani_Attack_03", 
            "Monster_Durahan_Ani_Attack_04_01", "Monster_Durahan_Ani_Attack_05","Monster_Durahan_Ani_Attack_06_01"
        };
        void Awake()
        {
            
            anim=GetComponent<Animator>();
            health.OnDied += Die;
        }
        void Update()
        {
            if (anim.GetCurrentAnimatorStateInfo(0).IsName("Parry"))
            {
                return; //防止怪物直接切换到move状态
            }
            if(isDead) return;
            if (attacking) return;      //这一招还没打完
            if(Player.Instance==null)return;
            
            player=Player.Instance.transform;
            Vector3 dir=player.position-transform.position;
            dir.y=0;
            float distance=dir.magnitude;
            if (distance > 10f)
            {
                anim.SetBool("Move", false);
                return;
            }
            if (distance <= 3f)                 //攻击
            {
                anim.SetBool("Move", false);
                if (Time.time >= nextAttack)
                {
                    nextAttack = Time.time + attackCold;
                    PlayAttack(ComboStates[Random.Range(0,ComboStates.Length)]);
                }
            }
            else             //移动
            {
                anim.SetBool("Move", true);
            }
            if (dir.sqrMagnitude > 0.00001f)             //防止0向量空引用
            {
                transform.rotation = Quaternion.Slerp(transform.rotation,
                    Quaternion.LookRotation(dir, Vector3.up),
                    Time.deltaTime * 10f);
            }
        }


        

        void PlayAttack(string stateName)
        {
            attacking = true;
            currentState=stateName;
            anim.CrossFadeInFixedTime(stateName,0.1f);
        }

        public void OnAttackEnd()
        {
            attacking = false;
        }

        public void TakeDamage(int damage,bool crit)
        {
            health.TakeDamage(damage);
            
            VFXManager.Instance.PlayDamageNum(transform.position+Vector3.up*1f,crit,damage);         //受伤生成数字
           
        }
        void Die()
        {
            isDead = true;
            attacking = false;
            anim.CrossFadeInFixedTime("Die",0.1f);
            StartCoroutine(DiedTime());
        }
        IEnumerator DiedTime()
        {
            yield return new WaitForSeconds(2f);
            gameObject.SetActive(false);
        }
        [SerializeField] private Vector3 center; 
        [SerializeField]  Vector3 length; 
        private readonly Collider[] buffer=new Collider[16]; 
        [SerializeField]  LayerMask targetMask;
        public void hit()
        { 
            Vector3 targetPos=transform.position+transform.rotation*center;        //把判定范围随着角色的方向转
            int count=Physics.OverlapBoxNonAlloc(
                targetPos,length, buffer,transform.rotation,targetMask, QueryTriggerInteraction.Ignore);
        
            for (int i = 0; i < count; i++)
            {
                Collider col = buffer[i];
                if (col == null) continue;
                Player p = col.GetComponentInParent<Player>();
                if (p == null) continue;
                
                p.TakeDamage(10);                                                               //造成伤害
                break;
            }
        }
        void OnDrawGizmosSelected()
        {
            if (this == null) return;
            Vector3 targetPos=transform.position+transform.rotation*center;           //把判定范围随着角色的方向转
            Gizmos.color = Color.red;
            Gizmos.matrix = Matrix4x4.TRS(targetPos, transform.rotation, Vector3.one);
            Gizmos.DrawWireCube(Vector3.zero,length*2f);
        }

        public bool isWarning
        {
            get
            {
                return warning!=null &&   warning.activeSelf;
            }
        }
        public void ShowWarning()
        {
            warning.SetActive(true);
        }
        public void CloseWarning()
        {
            warning.SetActive(false);
        }
        
        public void Interrupt()
        {
            // attacking = false;                       //把怪物攻击给掐掉不然永远进不去update
            CloseWarning();
            anim.CrossFadeInFixedTime("Parry",.1f);
            // transform.forward=player.position-transform.position;
           
        }
    }

    
