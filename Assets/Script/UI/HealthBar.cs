
    using UnityEngine;
    using UnityEngine.UI;

    public class HealthBar :MonoBehaviour
    {
        [SerializeField]  Player player;
        [SerializeField] Image healthBar;

        [SerializeField] private Image DamageBK;
        private float delayTime;
        private float speed = 1f;
        void OnEnable()
        {
            player.health.OnChanged += UpdateBar;
            UpdateBar(player.health.currentHealth,player.health.maxHealth);
        }

        void OnDisable()
        {
            player.health.OnChanged -= UpdateBar;
        }
       

        void UpdateBar(int currentHealth, int maxHealth)
        { 
            healthBar.fillAmount = maxHealth > 0 ? (float)currentHealth / maxHealth : 0f;
        }
        
        private void Update()
        {
            if (DamageBK.fillAmount > healthBar.fillAmount)
            {
                    DamageBK.fillAmount = Mathf.MoveTowards
                        (DamageBK.fillAmount, healthBar.fillAmount, speed * Time.deltaTime);
                
            }
            // else                   //如果是回血直接跟上
            // {
            //     DamageBK.fillAmount=healthBar.fillAmount;
            // }
        }


    }
