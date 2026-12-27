using System.Collections;
using System.Collections.Generic;
using GameFrameX.Runtime;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GamePanel : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI TimerText;
    float elapsedTime;
    private GameObject SetPanel;

    [SerializeField] private Button SetButton;
    void Awake()
    {
        TimerText.text = "00:00";
        SetButton.onClick.AddListener(() =>
            {
                if (SetPanel != null) return;   // 已经打开了就直接返回，避免叠出多个界面
                GameObject prefab=Resources.Load<GameObject>("UI/SetPanel");
                SetPanel=Instantiate(prefab,transform.parent);     //实例化
                Time.timeScale = 0f;            //暂停游戏
                
               
            }
        );
    }

    void Update()
    {
        elapsedTime += Time.deltaTime;
        int nowTime=(int)elapsedTime;
        int minute = nowTime / 60;
        int second = nowTime % 60;
        TimerText.text = minute.ToString("00") + ":" + second.ToString("00");
        
        
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (Cursor.lockState != CursorLockMode.Locked
            && Mouse.current.leftButton.wasPressedThisFrame
            && (EventSystem.current==null || !EventSystem.current.IsPointerOverGameObject()))
        {
            Cursor.lockState = CursorLockMode.Locked;
        }
        
    }
}
