using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Hotfix.Proto;
using UnityEngine;
using UnityEngine.UI;

public enum GiftDayState
    {
        Locked=0, // 还没解锁
        Claimable=1,   // 已经解锁，可以领取
        Claimed=2,    // 已经领取过了
    }

public class SevenDayGiftPanel : MonoBehaviour
{
    [SerializeField] private Image[] tickImages;    // 七个对勾，按第1天到第7天的顺序拖进来
    [SerializeField] private Button claimButton;    //领取按钮
    [SerializeField]private Button quitButton;       // 礼包界面的关闭按钮
    private GiftDayState[] dayStates=new GiftDayState[7];    // 用七个格子记录七天的状态，默认全是 Locked（未解锁）
    private  async void Start()
    {
        claimButton.onClick.AddListener(OnClaimClicked);    // 给领取按钮登记方法
        quitButton.onClick.AddListener(CloseGift);      // 给关闭按钮登记方法
        claimButton.interactable = false;       // 数据还没查回来之前先禁用领取按钮，防止乱点
        while (SevenDayGiftClient.Instance == null || !SevenDayGiftClient.Instance.IsReady)     // 等网络窗口出现，并且等角色登录完成
        {
            await UniTask.Yield();      // 先等下一帧再检查，不卡住游戏
        }

        RespSevenDayGiftInfo response = await SevenDayGiftClient.Instance.QueryGiftInfoAsync(); // 请网络窗口向服务器查询这个玩家的七天礼包状态
        if (response.ErrorCode!= 0) // 如果服务器返回了错误码
        {
            Debug.LogError("[七日礼包界面] 查询失败，错误码=" + response.ErrorCode); // 在 Console 打印红色错误，方便找原因
            return; // 查询失败就不再往下刷新界面
        }
        Debug.Log("[七日礼包界面] 收到状态=" + string.Join(",", response.DayStates)); // 把服务器真实返回的七天数字打印出来，确认收对了
        
        
       for (int i = 0; i < dayStates.Length; i++)
       {
           dayStates[i]=(GiftDayState)response.DayStates[i];     // 把服务器给的第 i 天数字转成界面的状态
           SetTick(tickImages[i], dayStates[i]);        // 第 i 天是什么状态，就把第 i 个对勾显示成什么样
       }
       claimButton.interactable = response.DayStates.Contains(1);   // 只要服务器说有一天是数字 1（可领取），领取按钮才能点
    }

    private void SetTick(Image tick, GiftDayState state)
    {
        tick.gameObject.SetActive(state!=GiftDayState.Locked);  // 没解锁就隐藏，另外两种状态都显示
        tick.color=state==GiftDayState.Claimed?Color.gray:Color.green;    // 已领取是灰色，可领取是绿色
    }

    private async void OnClaimClicked()    // 点击“领取”按钮  async 允许我们在这里等服务器回复
    {
       claimButton.interactable = false;    // 请求发出去后先禁用按钮，防止玩家着急连续点很多次
       RespClaimSevenDayGift response=await SevenDayGiftClient.Instance.ClaimGiftAsync();   // 请网络窗口向服务器发真正的领取请求，并等它回复
       if (response.ErrorCode != 0)     // 如果服务器说领取失败
       {
           Debug.LogError("[七日礼包界面] 领取失败，错误码=" + response.ErrorCode); // 打印红色错误，告诉我们失败原因
           claimButton.interactable = true; // 这次没成功，把按钮恢复可点，让玩家可以重试
           return; // 失败的回复不能拿来刷新状态，直接结束方法
       }
       Debug.Log("[七日礼包界面] 领取成功，新状态=" + string.Join(",", response.DayStates)); // 打印服务器领完后返回的七天状态，确认结果
       for (int i = 0; i < dayStates.Length; i++)          // 从第 1 天到第 7 天逐天刷新界面
       {
            dayStates[i] = (GiftDayState)response.DayStates[i]; // 把服务器返回的第 i 天新数字转成界面状态
            SetTick(tickImages[i],dayStates[i]);    // 再让对勾变成灰色
       }
       claimButton.interactable = response.DayStates.Contains(1);   // 如果领完还有可领取的天，按钮继续可点；全领完了就自动变灰
    }

    private void CloseGift()
    {
        Destroy(gameObject);        // 销毁脚本所在的整个 SevenDayPanel 界面
    }
    
}
