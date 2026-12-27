using System;
using UnityEngine;
using UnityEngine.UI;


public class EnemyHealthBar :MonoBehaviour
{
        [SerializeField] private Enemy enemy;
        [SerializeField] Image healthBar;
        [SerializeField] Transform cam;
        [SerializeField] private Image DamageBK;
        private float delayTime;
        private float speed = 1f;
        
        void OnEnable()
        {
            enemy.health.OnChanged += UpdateBar;
            UpdateBar(enemy.health.currentHealth,enemy.health.maxHealth);
        }

        void OnDisable()
        {
            enemy.health.OnChanged -= UpdateBar;
        }

        private void LateUpdate()
        {
            transform.rotation=cam.transform.rotation;
        }

        void UpdateBar(int currentHealth, int maxHealth)
        { 
            float target = maxHealth > 0 ? (float)currentHealth / maxHealth : 0f;
            if (target < healthBar.fillAmount)        
            {
                delayTime = 1f;
            }
            healthBar.fillAmount=target;
        }

        private void Update()
        {
            if (DamageBK.fillAmount > healthBar.fillAmount)
            {
                if (delayTime > 0f)                    //先延迟 延迟秒数
                {
                    delayTime -= Time.deltaTime;
                }
                else                                //然后开始掉血
                {
                    DamageBK.fillAmount = Mathf.MoveTowards
                        (DamageBK.fillAmount, healthBar.fillAmount, speed * Time.deltaTime);
                }
            }
            // else                   //如果是回血直接跟上
            // {
            //     DamageBK.fillAmount=healthBar.fillAmount;
            // }
        }
}
