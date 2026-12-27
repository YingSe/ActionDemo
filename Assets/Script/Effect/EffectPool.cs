
    using UnityEngine;
    using System.Collections.Generic;


    public class EffectPool                                     //特效池
    {
        readonly GameObject prefab;                             //特效预制体
        private readonly Transform root;                         //特效出现的根
        private readonly float lifeTime;                           //特效存活时间
        
        readonly Queue<GameObject> free=new Queue<GameObject>();                //等待播放的特效
        readonly List<Item> busy=new List<Item>();             //正在播放的特效

        struct Item
        {
            public GameObject effect;           //特效本身
            public float expireAt;         //到期时间
        }


        public EffectPool(GameObject prefab, Transform root, int prewarm = 3, float lifeTime = 1.5f)  //prewarm是预热数量    构造函数
        {
            this.prefab=prefab;
            this.root=root;
            this.lifeTime=lifeTime;
            for (int i = 0; i < prewarm; i++)
            {
                free.Enqueue(Create());
            }
        }

        GameObject Create()                                             //提前制造特效
        {
            GameObject effect =UnityEngine.Object.Instantiate(prefab,root);
            effect.SetActive(false);
            return effect;
        }

        void Recycle()                                                //回收到期的特效
        {
            float now = Time.time;                      
            for (int i = busy.Count - 1; i >= 0; i--)                 //倒着删因为有RemoveAt，前面下标不会被影响
            {
                if (now < busy[i].expireAt) continue;                 //还没到期跳过
                busy[i].effect.SetActive(false);                      //到期失活
                free.Enqueue(busy[i].effect);                         //放回仓库尾部
                busy.RemoveAt(i);                                     //从正在用的名单里删除
            }
        }

        public void Play(Vector3 pos, Quaternion rot)           //借一个出来播放
        {
            Recycle();                                              //先回收，防止多造
            
            GameObject effect=free.Count>0?free.Dequeue():Create();                 //还有就从队头拿一个
            
            effect.transform.SetPositionAndRotation(pos, rot);                      //放到指定位置指定朝向
            effect.SetActive(false);                                    //先关
            effect.SetActive(true);                                     //再开强制触发一次OnEnable，防止拿出来的就特效还在上一轮播到一半的状态
            
            busy.Add(new Item{effect=effect,expireAt=Time.time+lifeTime});        //多记一笔账好让Recycle回收
        }
    }
