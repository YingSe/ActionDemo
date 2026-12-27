
    using UnityEngine;
    using UnityEngine.InputSystem;

    public class Attack
    {
        private const float CountWindow = 0.6f;

        private static readonly string[] ComboStates =
        {
            "Attack_01", "Attack_02", "Attack_03", "Attack_04", "Attack_05"
        };

        private static readonly int AttackHash = Animator.StringToHash("Attack");   //转换成id减少开销

        readonly Player player;
         readonly Animator anim;
        private Enemy currentTarget;
         public Enemy CurrentTarget
         {
             get
             {
                 return currentTarget;
             }
        }
         private bool subscribed;                          //订阅防止重复添加事件
         private bool pressed;
         
         private float stateStart;
         private float stateLength;
         private int step;


         public float GetClipLength(string name)                           
         {
             foreach (var clip in anim.runtimeAnimatorController.animationClips)
             {
                 if(clip.name == name || clip.name.EndsWith("_"+name))                //防止取到动作尾部
                 {
                     return clip.length;
                 }
             }
             return 1f;                                     //兜底
         }
         public bool IsAttacking
         {
             get
             {
                 return step > 0;
             }
         }
        public Attack(Player player)
        {
            this.player = player;
            this.anim=player.animator;
        }
        void OnAttack(InputAction.CallbackContext ctx)
        {
            if (ctx.performed) pressed = true;
        }
        public void InAttack()
        {
            if(subscribed)return;       
            subscribed = true;
      
            player.controls.Player.Attack.performed += OnAttack;
        }

        public void OutAttack()
        {
            if(!subscribed) return;
            subscribed = false;
            player.controls.Player.Attack.performed -= OnAttack;
        }
        void Play(int next)                   //调用攻击
        {
            if (next > ComboStates.Length)
            {
                return;
            }
            step = next;
            stateStart = Time.time;
            stateLength=GetClipLength(ComboStates[step-1]);
            anim.SetBool(AttackHash, true);
            Lock();
            anim.CrossFadeInFixedTime(ComboStates[step-1],0f);
        }
        public void EndCombo()                       //攻击结束尾部
        {
            step = 0;
            anim.SetBool(AttackHash,false);
     
        }
        public void Tick()                            //调用攻击原理
        {
            if(player.animator.GetCurrentAnimatorStateInfo(0).IsName("Counter"))return;
            if (step == 0)
            {
                if (pressed)
                {
                    pressed = false;                    //消耗一次按键
                    Play(1);
                }
                return;
            }
            float t = (Time.time - stateStart) / stateLength; //t是现在在百分之多少
            if (pressed && t >= CountWindow)
            {
                pressed = false;
                Play(step+1);
                return;
            }
            if (t >= 1f)EndCombo();                           //当走过百分之百的时候重置
            pressed=false;
        }

        public void Lock()
        {
           
                                                                                                                
            if (currentTarget == null  || currentTarget.IsDead ) currentTarget = FindTarget();    
            //当有这个目标 或者 目标已经死的时候再判断一次 防止锁虚空
            if (currentTarget == null) return;
       
            Vector3 dir=currentTarget.transform.position-player.transform.position;
            dir.y = 0f;
           
            if (dir.sqrMagnitude < 0.0001f) return;
            player.transform.forward = dir;
            
        }
        private readonly Collider[] buffer=new Collider[16];
        
        readonly LayerMask tartgetLayer=LayerMask.GetMask("Enemy");
        public Enemy FindTarget()                       //找到要攻击的目标
        {
           
            int count=Physics.OverlapSphereNonAlloc(player.transform.position,12f,buffer,tartgetLayer);   //这个12f是球检测的距离
            Enemy bestTarget = null;
            float bestTargetDistance = 12f;                        //这个12f是两个对象的水平距离
            for (int i = 0; i < count; i++)
            {
                Collider col=buffer[i];               //可能找到子物体
                if (col == null) continue;
                Enemy currentEnemy = col.GetComponentInParent<Enemy>();            //找到根物体
                if (currentEnemy == null) continue;                             
                if(currentEnemy.IsDead) continue;                                       //死了不锁尸体
                Vector3 dir=currentEnemy.transform.position-player.transform.position;      
                dir.y = 0f;
                float distance=dir.magnitude;
                if (distance >bestTargetDistance) continue;
                bestTarget= currentEnemy;
                bestTargetDistance=distance;
            }
            return bestTarget;
        }
        
        
    }
