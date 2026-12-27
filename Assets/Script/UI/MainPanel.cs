using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainPanel : MonoBehaviour
{
    [SerializeField] private Button SevenDayButton;
    private GameObject giftPanel;
    
    private void Start()
    {
        
        SevenDayButton.onClick.AddListener(OpenSevenDayGift);       //打开七天礼包按钮监听
    }

    private void OpenSevenDayGift()
    {
        if (giftPanel != null) return;   // 已经打开了就直接返回，避免叠出多个界面
        GameObject prefab=Resources.Load<GameObject>("UI/SevenDayPanel");
        giftPanel=Instantiate(prefab,transform.parent);     //实例化
    }

}
