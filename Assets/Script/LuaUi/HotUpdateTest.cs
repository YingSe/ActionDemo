using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;


public class HotUpdateTest : MonoBehaviour
{
    //private const string Url = "http://127.0.0.1:8080/lua.bundle";      //下载地址 本机8080端口的lua.bundle
    private const string BaseUrl = "http://127.0.0.1:8080/";        //从服务器的根地址读取清单根据file下载

    private IEnumerator Start()
    {
         string folder = Path.Combine(Application.persistentDataPath, "HotFix");    // 拼接可写目录和 HotFix，得到保存热更包的文件夹
         string versionFile=Path.Combine(folder, "version.txt");         // 记录本地已经下载到第几版
         string manifestUrl = BaseUrl+"version.json";        // 服务器版本清单地址
         Directory.CreateDirectory(folder);             // 确保 HotFix 文件夹存在

         int localVersion = 0;         // 本地还没有版本记录时按第 0 版处理
         if (File.Exists(versionFile))   // 本地还没有版本记录时按第 0 版处理
         {
             int.TryParse(File.ReadAllText(versionFile).Trim(), out localVersion);      // 读取 version.txt 并转成整数
         }
         Debug.Log("本地热更版本: " + localVersion); // 打印本地版本号

         HotUpdateInfo info = null;  // 用来保存从服务器读到的版本清单
         using (UnityWebRequest manifestRequest = UnityWebRequest.Get(manifestUrl)) // 创建读取 version.json 的请求
         {
             Debug.Log("读取服务器版本清单: " + manifestUrl); // 打印正在读取的地址
             yield return manifestRequest.SendWebRequest();  // 等待请求完成

             if (manifestRequest.result != UnityWebRequest.Result.Success)  // 如果请求失败
             {
                 Debug.LogError("读取版本清单失败: " + manifestRequest.error); // 打印失败原因
                 yield break;   // 读取失败就直接结束，不下载
             }
             info =JsonUtility.FromJson<HotUpdateInfo>(manifestRequest.downloadHandler.text);   // 把 JSON 转成 HotUpdateInfo 对象
         }

         if (info == null || info.version <= 0 || string.IsNullOrEmpty(info.file))  // 检查清单内容是否有效
         {
             Debug.LogError("版本清单内容不正确: " + manifestUrl); // 清单无效就报错
             yield break; // 不下载
         }
         Debug.Log("服务器最新热更版本: " + info.version); // 打印服务器版本号
         
         if(info.version <= localVersion)       // 服务器版本不比本地大，说明已经是最新版本
         {
             Debug.Log("热更已是最新版本，跳过下载"); // 打印跳过下载
             yield break; // 不再重复下载旧版本
         }
         string savePath=Path.Combine(folder,"lua_"+info.version+".bundle");    // 新包按版本号命名，例如 lua_3.bundle
         string tempPath = savePath + ".downloading";   //下载中的临时文件,下载完才改成正式名字
         string bundleUrl = BaseUrl + info.file;    //拼出热更新完整的下载地址
         using (UnityWebRequest downloadRequest = UnityWebRequest.Get(bundleUrl))// 新包按版本号命名，例如 lua_3.bundle
         {
             downloadRequest.downloadHandler = new DownloadHandlerFile(tempPath);   // 下载内容直接写入临时文件
             Debug.Log("发现新版本，开始下载: " + bundleUrl); // 打印开始下载
             yield return downloadRequest.SendWebRequest();     // 等待下载完成

             if (downloadRequest.result != UnityWebRequest.Result.Success)// 如果下载失败
             {
                 Debug.LogError("热更包下载失败: " + downloadRequest.error); // 打印失败原因
                 if(File.Exists(tempPath))File.Delete(tempPath);    // 删除没下载完的临时文件
                 yield break; // 结束，不更新版本号
             }
         }
         if(File.Exists(savePath))File.Delete(savePath);     // 同版本文件已存在时先删掉，避免改名失败
         File.Move(tempPath,savePath);   // 把临时文件改成正式的新包文件
         File.WriteAllText(versionFile, info.version.ToString());        // 下载成功后才记录新版本号
         Debug.Log("热更第 " + info.version + " 版下载成功，已保存到: " + savePath); // 打印保存位置
         Debug.Log("新版本已准备好，下次 Play 生效"); // 当前这次运行已经加载了旧包，下次启动才会用新包
    }

    [Serializable]  // 告诉 Unity 的 JsonUtility 可以把这个类当作 JSON 数据来填充
    public class HotUpdateInfo
    {
        public int version;     // 对应 version.json 里的 version 字段
        public string file;     // 对应 version.json 里的 file 字段
    }

    
}
