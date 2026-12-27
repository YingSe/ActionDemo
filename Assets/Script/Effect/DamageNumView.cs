using System;
using TMPro;
using UnityEngine;

namespace Script.Effect
{
    public class DamageNumView :MonoBehaviour                               //数字特效朝向文件 
    {
        public float lifeTime=1.5f;
        private float startTime;
        public float riseHeight=1.2f;
        
        
        
        private Transform cam;
        private TMP_Text txt;
        private Vector3 startPos;
       
        

        void OnEnable()
        {
            cam=Camera.main.transform;                                              //初始化拿到相机transform
            if(txt==null) txt=GetComponent<TMP_Text>();
            startPos=transform.position;                                        //记下出发的位置
            startTime=Time.time;                                                    //记下出发的时间
            txt.alpha = 1f;                                                     //清除上一轮的透明度
        }

        void LateUpdate()
        {
            float t=Mathf.Clamp01((Time.time-startTime)/lifeTime);                      //换算成消失进度

            // float ease = 1f - (1f - t) * (1f - t);              //先快后慢消失
            float y=riseHeight*4f*t*(1f-t);                     //t*(1f-t)是抛物线  4f是把最高点拉到1f

            transform.position = startPos + Vector3.up * y;         //设置初始高度
            
            txt.alpha=Mathf.Clamp01((1f-t)/0.4f);                   //消失程度，在下落的时候才消失
                        
            transform.rotation =Quaternion.LookRotation( transform.position- cam.position) ;        //Vector3转换成rotation四元数
        }
    }
}