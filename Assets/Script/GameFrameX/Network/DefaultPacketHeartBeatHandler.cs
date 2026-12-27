using System.Collections;
using System.Collections.Generic;
using GameFrameX.Network.Runtime;
using GameFrameX.Runtime;
using Hotfix.Proto;
using UnityEngine;


    public sealed class DefaultPacketHeartBeatHandler : BasePacketHeartBeatHandler // 继承心跳基类，提供一个可以真正发送的心跳实现
    {
        public override float HeartBeatInterval { get; } = 30; // 每 30 秒发送一次心跳

        public override MessageObject Handler() // 基类里会抛异常的 Handler()，必须在这里重写
        {
            ReqHeartBeat request = new ReqHeartBeat // 创建心跳请求消息     // 对象初始化开始
            {
                Timestamp = TimerHelper.UnixTimeMilliseconds() // 填入当前 Unix 时间戳（毫秒）  创建后立刻给 Timestamp 属性赋值
            };
            request.UpdateUniqueId(); // 生成唯一请求 ID，服务器回复时用它对应
            return request;
        }
    }

