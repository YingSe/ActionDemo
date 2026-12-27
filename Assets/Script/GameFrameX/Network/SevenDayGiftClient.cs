using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using GameFrameX.Network.Runtime;
using GameFrameX.Runtime;
using UnityEngine;
using Hotfix.Proto;
public class SevenDayGiftClient : MonoBehaviour         //客户端连接到服务器
{
    public static SevenDayGiftClient Instance { get;private set; }   // 给界面找到这个网络窗口的统一入口
    public bool IsReady{get; private set;}      // 记录角色是否已经登录好，界面要等它变成 true

    private void Awake()
    {
        Instance = this;     // 把自己登记成唯一入口，界面就能通过 Instance 找到我
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;  // 如果销毁的正是自己，就把入口清空
    }
    
    
    private INetworkChannel channel;        // 保存七日礼包专用的网络通道，后面发请求都走它

    private async void Start()
    {
        NetworkComponent network = null; // 准备一个空变量，用来装 GameFrameX 的网络组件
        float waited = 0f; // 记录已经等待了多久，防止永远等
        while (waited < 5f && network == null) //最多等 5 秒，直到拿到网络组件
        {
            network = GameEntry.GetComponent<NetworkComponent>(); // 从框架入口拿网络组件
            waited += Time.unscaledDeltaTime; // 累加这一帧实际经过的时间
            await UniTask.Yield(); // 先等下一帧，再继续检查，避免while卡住游戏
        }
        if (network == null) // 5 秒后还是没拿到组件
        {
            Debug.LogError("[七日礼包] 没找到 NetworkComponent"); // 打印红色错误
            return; // 方法到此结束，不往后走了
        }


        ProtoMessageIdHandler.Init(typeof(ReqLogin).Assembly); // 让框架扫描生成的协议类，登记“消息编号对哪个类”
        channel = network.CreateNetworkChannel("seven_day_gift", new DefaultNetworkChannelHelper()); // 创建七日礼包专用的网络通道
        channel.RegisterHeartBeatHandler(new DefaultPacketHeartBeatHandler()); // 给通道设置心跳处理器，用来保持和检查连接
        channel.Connect(new Uri("tcp://127.0.0.1:29100")); // 让通道去连接本机的 29100 端口
        Debug.Log("[七日礼包] 正在连接服务器"); // 在 Console 提示现在开始连接

        waited = 0f; // 前面的等待时间已经用完，这里清零，重新计算连接要等多久
        while (waited < 10f && !channel.Connected) // 最多等 10 秒，直到通道报告“已经连接”
        {
            waited += Time.unscaledDeltaTime; // 累加这一帧实际经过的时间
            await UniTask.Yield(); // 等下一帧再检查，不卡住游戏
        }

        if (!channel.Connected) // 10 秒后仍然没有连上
        {
            Debug.LogError("[七日礼包] 连接服务器失败或超时"); // 打印红色错误，提醒检查服务器是否启动
            return; // 结束 Start，不往下执行
        }

        Debug.Log("[七日礼包] 已连接到服务器"); // 能走到这里说明网络已经通了
        ReqLogin loginRequest = new ReqLogin // 创建一个“账号登录请求”对象
        {
            UserName = "unity_login_test", // 固定用户名，每次都用这个
            Password = "123456", // 固定密码
            Platform = "LoginPlatform.Custom", // 平台标识，沿用原来 LoginTest 的写法
            SdkType = 0, // 普通账号登录，SDK 类型填 0
            SdkToken = "123456", // 普通账号不需要 SDK 令牌，填空字符串
            Device = SystemInfo.deviceUniqueIdentifier, //     // 带上当前设备的唯一标识
        };
        RespLogin loginResponse = await channel.Call<RespLogin>(loginRequest); // 把登录请求发出去，等服务器返回账号登录结果
        Debug.Log(
            $"[七日礼包] 账号登录 ErrorCode={loginResponse.ErrorCode}, Id={loginResponse.Id}, RoleName={loginResponse.RoleName}"); // 打印错误码、账号 ID 和角色名




        ReqPlayerList listRequest = new ReqPlayerList // 创建“查询角色列表”的请求对象
        {
            Id = loginResponse.Id // 填刚刚拿到的账号 ID，表示查这个账号名下的角色
        };
        RespPlayerList listResponse = await channel.Call<RespPlayerList>(listRequest); // 把请求发给服务器，等它返回角色列表
        Debug.Log(
            $"[七日礼包] 角色数量={listResponse.PlayerList.Count}, ErrorCode={listResponse.ErrorCode}"); // 打印这个账号有几个角色，以及错误码



        long playerId; // 准备一个变量，后面用来保存角色 ID   
        if (listResponse.PlayerList.Count == 0) // 如果这个账号下一个角色都没有
        {
            ReqPlayerCreate createRequest = new ReqPlayerCreate // 创建“新建角色”的请求对象
            {
                Id = loginResponse.Id, // 填账号 ID，告诉服务器这个角色属于哪个账号
                Name = "123", // 新角色的名字
            };
            RespPlayerCreate createResponse = await channel.Call<RespPlayerCreate>(createRequest); // 把创建请求发给服务器，等它返回新建好的角色信息
            playerId = createResponse.PlayerInfo.Id; // 从返回结果里拿出服务器分配的角色 ID，存进 playerId
            Debug.Log(
                $"[七日礼包] 已创建角色，角色ID={playerId}, 角色名={createResponse.PlayerInfo.Name}, ErrorCode={createResponse.ErrorCode}"); // 打印角色 ID、名字和错误码
        }
        else // 否则，说明以前已经创建过角色了
        {
            playerId = listResponse.PlayerList[0].Id; // 直接取列表里第一个角色的 ID，不再新建
            Debug.Log($"[七日礼包] 使用已有角色，角色ID={playerId}"); // 打印使用的是哪个角色
        }
        
        ReqPlayerLogin playerLoginRequest = new ReqPlayerLogin // 创建“角色登录”的请求对象
        {
            Id = playerId, // 填上一步得到的角色 ID，不是账号 ID
        };
        RespPlayerLogin playerLoginResponse = await channel.Call<RespPlayerLogin>(playerLoginRequest); // 把角色登录请求发给服务器，等它返回结果
        Debug.Log(
            $"[七日礼包] 角色登录 ErrorCode={playerLoginResponse.ErrorCode}, Code={playerLoginResponse.Code}, 角色名={playerLoginResponse.PlayerInfo?.Name}"); // 打印错误码、状态码和角色名

        IsReady = true; // 角色已经登录完成，界面现在可以请网络窗口办事了

        ReqSevenDayGiftInfo giftInfoRequest = new ReqSevenDayGiftInfo(); // 创建一个“查询七日礼包状态”的请求对象
        RespSevenDayGiftInfo giftInfoResponse = await channel.Call<RespSevenDayGiftInfo>(giftInfoRequest); // 把查询请求发给服务器，并等它返回礼包状态
        Debug.Log(
            $"[七日礼包] 查询 ErrorCode={giftInfoResponse.ErrorCode}, DayStates={string.Join(",", giftInfoResponse.DayStates)}"); // 把错误码和七天的状态打印出来

    }
    public async Task<RespSevenDayGiftInfo> QueryGiftInfoAsync()        // 界面调用它来查询最新的七天状态
    {
        if (!IsReady || channel == null)         // 如果角色没登录好或者网络通道不存在
        {
            throw new InvalidOperationException("七日礼包网络还没准备好"); // 明确报错，避免拿空通道去发请求
        }
        return await channel.Call<RespSevenDayGiftInfo>(new ReqSevenDayGiftInfo());     // 发查询请求，并把服务器回复原样返回给界面
    }

    public async Task<RespClaimSevenDayGift> ClaimGiftAsync()        // 界面调用它来领取已经解锁的礼包
    {
        if (!IsReady || channel == null)          // 同样先检查网络是否准备好了         
        {
            throw new InvalidOperationException("七日礼包网络还没准备好"); // 没准备好就不发请求
        }
        return await channel.Call<RespClaimSevenDayGift>(new ReqClaimSevenDayGift());       // 发领取请求，并把服务器回复原样返回
    }
}
