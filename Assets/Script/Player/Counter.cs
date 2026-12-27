
    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;

    public class Counter
    {
        private readonly Player player;
        private readonly Camera camera;

        private readonly Collider[] buffer = new Collider[32];
        public const float CheckRange = 8f;     //弹刀检测范围
        private readonly LayerMask targetLayer=LayerMask.GetMask("Enemy");
        private readonly List<Enemy> warningList = new List<Enemy>();
        private float distance=2.5f;
        public bool counterLock;
        
        public Counter(Player player,Camera camera)
        {
            this.player = player;
            this.camera = camera;
       
        }

        // public bool CanCounter()                
        // {
        //     int count=Physics.OverlapSphereNonAlloc(player.transform.position,CheckRange,buffer);
        //     for (int i = 0; i < count; i++)
        //     {
        //         Enemy e = buffer[i].GetComponentInParent<Enemy>();
        //         if (e != null && e.isWarning) return true;
        //     }
        //     return false;
        // }

        public bool canFreeze { get; set; }
        // private float LockFowardTime;
        //
        // public bool IsLocked
        // {
        //     get { return Time.time < LockFowardTime; }
        // }
        public void Tick()                  //弹刀动作
        {
            if (!player.controls.Player.Counter.WasPressedThisFrame()) return ;
            List<Enemy> list = GetWarningEnemy();
            if (list.Count == 0) return;
            Enemy enemy=list[0];
            Vector3 targetPos=enemy.transform.position+enemy.transform.forward*distance;
            targetPos.y=player.transform.position.y;                //转换之后高度不变
            CharacterController cc = player.controller;
             cc.enabled = false;
             player.transform.position=targetPos;
              cc.enabled=true;
            player.transform.forward=-(enemy.transform.position-player.transform.position).normalized;
            enemy.Interrupt();
             // LockFowardTime = Time.time + 0.35f;
            player.animator.CrossFadeInFixedTime("Counter", 0.1f);
            counterLock = true;
            canFreeze = true;
        }

        
        public List<Enemy> GetWarningEnemy()
        {
            warningList.Clear();
            int count=Physics.OverlapSphereNonAlloc(player.transform.position,CheckRange,buffer,targetLayer);
            for (int i = 0; i < count; i++)
            {
                Enemy e = buffer[i].GetComponentInParent<Enemy>();
                if (e != null && !e.isWarning) continue;
                if (warningList.Contains(e)) continue;
                warningList.Add(e);
            }
            return warningList;
        }
    }
