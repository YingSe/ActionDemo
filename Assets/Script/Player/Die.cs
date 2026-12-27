
    public class Die
    {
        readonly Player player;
        public Die(Player player)           //构造函数，当对象被创建的时候把Player保存进自己的字段
        {
            this.player = player;
        }

        public void Died()
        {   player.animator.CrossFadeInFixedTime("Die",.1f);
        }
    }
 