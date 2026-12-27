using System;
using UnityEngine;

 
    public class Health 
    {
        public int maxHealth { get;private set; }                       //最大血量，外部只能读只有本类能改
        public int currentHealth{get; private set;}             //当前血量

        public bool isDead                              //一个只读属性
        {
            get
            {
                return currentHealth <= 0;
            }
        }

        public event Action<int, int> OnChanged;            //血量变了事件，带 当前血，最大血
        public event Action OnDied;                     //死亡事件
        
        public Health(int max)              //构造函数初始化最大血量
        {
            maxHealth = Math.Max(1,max);        //至少给一滴血，防止传0或附属
            currentHealth = maxHealth;              //开始是满血
        }

        public void TakeDamage(int damage)            //受伤
        {
            if (isDead || damage <= 0) return;          //已经死了或者伤害是0或负数返回防护盾
            currentHealth =Math.Max(currentHealth - damage, 0);         //扣血，但最低是0
            OnChanged?.Invoke(currentHealth, maxHealth);                //通知所有订阅者血量变了
            if (currentHealth == 0)                                     //如果刚好是0 触发死亡事件
            {
                OnDied?.Invoke();
            }
        }

        // public void Heal(int heal)               //治疗
        // {
        //     if(isDead || heal<=0) return;
        //     currentHealth = Math.Min(currentHealth + heal,maxHealth);
        //     OnChanged?.Invoke(currentHealth, maxHealth);
        // }

        public void Reset()                  //重置，给对象池用
        {
            currentHealth = maxHealth;                          //血会慢
            OnChanged?.Invoke(currentHealth, maxHealth);        //通知UI血满了
        }
        
    }
