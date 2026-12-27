using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
public class Move           
{
     readonly Player player;        //记下唯一的一个玩家以后不许换
     readonly Camera camera;        //记下哪个相机
     private Enemy enemy;           //预留一个敌人的字段
     private const float gravity = 9.81f;       //重力大小不许更改
     private float verticalVelocity;        //往下掉的速度越来越快
     public Move(Player player,Camera camera)       //构造函数，使用时候必须有的玩家和相机
     {
         this.player = player;
         this.camera = camera;
     }
     public bool CanMove          //是否可以移动
     {
         get
         {
             return player.attack == null || !player.attack.IsAttacking;        //不在攻击 ，不在正在攻击状态
         }
     }
    public void Update()
    {
       // if(player.counter.IsLocked)return;
        Vector2 input=player.controls.Player.Move.ReadValue<Vector2>();     //读键盘左右前后
        if (!CanMove)       //如果不能走
        {
            input=Vector2.zero;         //输出清零当作没按
        }
        bool HasInput=input.sqrMagnitude>0.01f;     //防止手抖  玩家是否按下
        player.animator.SetBool("HasInput", HasInput);      //把上面的玩家是否按下传进来
        if (HasInput)       //如果按下
        {
            Vector3 dir = camera.transform.forward;     //先拿到相机的朝向
            dir.y = 0f;         //把上下抹平，防止走的时候y变化
            dir.Normalize();        //把长度拉成1，只留方向，不留长短
            Vector3 dirRight = Vector3.Cross(Vector3.up, dir);      //用向上和向前叉一下算出向右
            dirRight.Normalize();       //向右拉成单位长度
            Vector3 moveDir = dir * input.y + dirRight * input.x;       // 前方向 * 前后输入  +  右方向 * 左右输入 =真正方向
            moveDir.Normalize();        //真正方向拉成单位1，防止斜着走变快
            player.transform.rotation =Quaternion.Slerp(player.transform.rotation       //玩家现在朝向
                ,Quaternion.LookRotation(moveDir)       //想要朝那
                ,Time.deltaTime*20f);       //一帧一帧转动
        }
     
    }
    public void OnAnimatorMove()            //动画每帧迈一步时候，unity来问这一步迈多远在代码里
    {
        
        Vector3 delta=player.animator.deltaPosition;        //动画算出这一帧的位移
        delta.y=0f;                                             //把上下清0

        if (player.attack != null && player.attack.IsAttacking)                 //当处于攻击的时候禁用根运动防止冲过头
        {
            Enemy target = player.attack != null ? player.attack.CurrentTarget : null;          //拿出正在打谁，正在攻击的目标
            if (target != null)                                                             //有目标
            {
                Vector3 dir = target.transform.position - player.transform.position;            //从玩家指向目标
                dir.y = 0f;                                                                     //只看水平方向不管高低
              
                if (dir.magnitude < 1f)                                                     //如果距离小于1f
                {
                    Vector3 local = player.transform.InverseTransformDirection(delta); //世界转角色局部坐标
                    local.z = 0f;                           //把往前冲的部分删掉，z归0
                    delta = player.transform.TransformDirection(local); //局部  转成 世界
                }
            }
        }
        if (player.controller.isGrounded)               //如果脚踩在地上
        {
            if (verticalVelocity < 0f) verticalVelocity = -1f;                    //接地的时候给一个向下的下落速度让isGrounded为true
        }
        verticalVelocity -= gravity * Time.deltaTime;                       //每帧被重力往下拽一点，越掉越快
        delta.y=verticalVelocity*Time.deltaTime;                            //把掉多块换算成这帧掉多远，当作竖直位移
        player.controller.Move(delta);                                  //真正走出这一步
        
    }

    
}
