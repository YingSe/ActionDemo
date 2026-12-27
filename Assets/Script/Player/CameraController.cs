
    using System.Runtime.CompilerServices;
    using UnityEngine;
    using UnityEngine.InputSystem;
    using UnityEngine.InputSystem.LowLevel;

    public class CameraController : MonoBehaviour
    {
        private float followSpeed = 10f;
        public LayerMask obstacleMask;
        public Player player;

        private Vector3 offset = new Vector3(0, 0, -6);
        private Vector3 head = new Vector3(0, 1f, 0);
        private float sensivity = .2f;
        float yaw;
        float pitch;
        private float dist;
        private float scroll;
        private Vector2 mouse;
        private Vector3 playerPos;
        private Vector3 camPosition;
        private Quaternion rotation;
        private Vector3 dir;
        private float distance;
        private Vector3 velocity;

        void Awake()
        {

        }

        void LateUpdate()
        {
            mouse = player.controls.Player.Look.ReadValue<Vector2>(); //得到鼠标的读值
            yaw += mouse.x * sensivity; //鼠标的x位移和灵敏度
            pitch -= mouse.y * sensivity; //鼠标的y位移和灵敏度
            pitch = Mathf.Clamp(pitch, -30, 50); //鼠标y的最大和最小角度值
            rotation = Quaternion.Euler(pitch, yaw, 0f); //得到旋转四元数在x和y的基础上
            playerPos = player.transform.position + head; //得到角色身上的摄像机读取点
            scroll =player.controls.Player.Zoom.ReadValue<Vector2>().y; //得到滚轮的y读值
            if (Mathf.Abs(scroll) > 0.01f) //滚轮死区
            {
                distance = Mathf.Clamp(distance - scroll * 0.3f, 6f, 8f); //距离加减滚轮值
                offset.z = -distance; //摄像机距离减去就是在人物身后的距离
            }

            camPosition = playerPos + rotation * offset; //摄像机目标点  角色点+旋转四元数  记住交换律
            dir = camPosition - playerPos; //角色点 指向 摄像机 的向量
            dist = dir.magnitude; //得到向量长度
            dir = dir.normalized; //角色到摄像机向量归一化


            if (Physics.SphereCast(playerPos, 0.3f, dir,
                    out RaycastHit hit, dist, obstacleMask, QueryTriggerInteraction.Ignore)) //球状范围摄像机
            {
                camPosition = playerPos + dir * Mathf.Max(hit.distance - .1f, 0.2f); //计算相机碰撞
            }

            if (player.animator.GetCurrentAnimatorStateInfo(0).IsName("Counter"))
            {
                transform.position= Vector3.SmoothDamp(transform.position,
                    player.transform.position + player.transform.forward * 2f + Vector3.up * 0.5f, //是局部变量不是世界变量
                    ref velocity, 0.1f);
            }
            else
            {
                transform.position =
                    Vector3.Lerp(transform.position, camPosition, followSpeed * Time.deltaTime); //得到相机最终位置
            }
            Vector3 lookDirection = playerPos - transform.position; //摄像机看向玩家  
            if (lookDirection.magnitude > 0.01f) //防止0向量
            {
                transform.forward = lookDirection;
            }
        }

            // // void LateUpdate()
            // {
            //
            //     if (player.animator.GetCurrentAnimatorStateInfo(0).IsName("Counter")) 
            //     {
            //         transform.position=Vector3.SmoothDamp(transform.position,
            //             player.transform.position+player.transform.forward*1f +Vector3.up*0.5f,     //是局部变量不是世界变量
            //             ref velocity,0.05f);
            //         Vector3 look=(player.transform.position+player.transform.forward*1f +Vector3.up*0.5f)-transform.position;
            //         if (look.sqrMagnitude >= 0.001f)
            //         {
            //             transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(look),Time.deltaTime*10f);
            //         }
            //     }
            // }
        }
    
