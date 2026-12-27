using System.Collections;                            
using GameFrameX.Runtime;                               
using UnityEngine;                                       

public class GameFrameRateFix : MonoBehaviour            //解除帧率
{                                                   
    private IEnumerator Start()                          // Unity 启动时自动调用；返回 IEnumerator 表示协程方法
    {                                                
        float timeout = 5f;                              // 最多等待 5 秒，防止 GameFrameX 没启动时一直等
        BaseComponent baseComponent = null;               // 用来保存 GameFrameX 的 BaseComponent 组件引用
        while (timeout > 0f && baseComponent == null)    // 在超时前且还没找到组件时继续循环
        {                                               
            baseComponent = GameEntry.GetComponent<BaseComponent>();   // 从 GameFrameX 入口获取 BaseComponent
            timeout -= Time.unscaledDeltaTime;           // 每帧扣除真实时间（不受 timeScale 影响）
            yield return null;                           // 暂停到下一帧再继续
        }                                      

        if (baseComponent == null)                       // 超时后仍没找到组件
        {                                            
            Debug.LogWarning("[GameFrameRateFix] 没找到 GameFrameX BaseComponent");   // 在 Console 输出黄色警告
            yield break;                                 // 结束协程，后面的代码不再执行
        }                                          

        baseComponent.FrameRate = -1;                    // -1 表示不限制帧率；也可以改成 60 或 120
    }                                                  
}                                                       