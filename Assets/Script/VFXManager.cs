
    using UnityEngine;
    using System.Collections.Generic;
    public class VFXManager: MonoBehaviour
    {
        [Header("伤害数字")]
        public GameObject damageNumPrefab;
        
        private DamageNumPool damageNum;
        [System.Serializable]
        public class Entry                                                     //自己声明一个类
        {
            public string id;
            public string prefabPath;
            public string hitId;
            public int prewarm = 3;
            public float lifeTime = 1.5f;
        }
        [System.Serializable]
        public class EntryList                                                          //自己声明一个类型，
        {
            public Entry[] items;
        }
        public static VFXManager Instance{get; private set;}                                        //单例模式全局存在
        readonly Dictionary<string,EffectPool> pools=new Dictionary<string, EffectPool>();          //不同攻击特效对应对象池存实例
        readonly Dictionary<string,string> hitMap=new Dictionary<string,string>();                  //受击特效对象池存实例
    
        
        


        void Awake()
        {
            Instance = this;
            TextAsset json=Resources.Load<TextAsset>("vfx_config");                     //读取json文件路径
            EntryList list=JsonUtility.FromJson<EntryList>(json.text);                           //将json.text解析成EnrtyList格式存到list
            damageNum=new DamageNumPool(damageNumPrefab, transform, 10, 1.5f);      
            foreach (Entry e in list.items)                                                             //list仅仅作为连接词
            {
                GameObject prefab = Resources.Load<GameObject>(e.prefabPath);                           //拿取预制体 
                if (prefab == null) continue;                                                        //如果没有预制体，跳过,防止拿null去建池子
                pools.Add(e.id,new EffectPool(prefab,transform,e.prewarm,e.lifeTime));                  //每条配置建一个池子
                if (!string.IsNullOrEmpty(e.hitId))                                                     //检查受击字符串是不是空
                {
                    hitMap[e.id] = e.hitId;                                                             //将攻击特效对应的受击特效存入
                }
            }
        }

        

        public void Play(string id, Vector3 pos, Quaternion rot)                                 //播放特效
        {
            if (!pools.TryGetValue(id, out EffectPool pool))                                    //找id，拿Pool
            {
                return;
            }
            pool.Play(pos,rot);                                                                   //执行EffectPool pool里面的Play方法
        }
        public void PlayHit(string attackId, Vector3 pos, Quaternion rot)                          //先将攻击对应的受击拿到然后交给Play播放
        {
            if (string.IsNullOrEmpty(attackId)) return;                                              
            if (!hitMap.TryGetValue(attackId, out string hitId))
            {
                return;
            }
            Play(hitId,pos,rot);
        }

        public void PlayDamageNum(Vector3 pos,bool crit,int value)                                  //播放受伤数字
        {
            if (damageNum != null)
            {
                damageNum.Play(pos,value,crit);
            }
        }
        // void Update()
        // {
        //     if (Input.GetKeyDown(KeyCode.K))
        //         PlayDamageNum(transform.position + Vector3.up * 1.2f, false, 123);
        // }

       
        
    }
