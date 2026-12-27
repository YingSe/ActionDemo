using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using XLua;

public static class HotFix
{
    private const string LuaDir = "Assets/HotFix/Lua";  //Lua源文件目录(不能再Resources里)
    private const string OutPutPath="Assets/StreamingAssets/HotFix";            //AB包输出的目录
    private const string BundleName = "lua.bundle";         //生成的AB文件名

    [MenuItem("Tools/HotFix")] //在Unity增加一个HotFix入口
    public static void BuildLuaBundle()
    {
        if (!Directory.Exists(LuaDir))      // 如果 Lua 源目录不存在
        {
            Debug.LogError("找不到 Lua 源目录: " + LuaDir); // 在 Console 输出红色错误
            return; // 直接结束，不继续打包
        }
        
        string[] guids=AssetDatabase.FindAssets("t:TextAsset",new[] {LuaDir});  //找出目录下所有文本资源的GUID

        List<string> assets = new List<string>();       //用来装AB包的资源路径

        foreach (string guid in guids)
        {
            string path=AssetDatabase.GUIDToAssetPath(guid);        //把GUI转回Assets/路径
            if (path.EndsWith(".lua.txt"))              //只留下.lua.txt的文件
            {
                assets.Add(path);       //把这个路径加入打包列表
            }
        }

        if (assets.Count == 0)      //如果一个Lua都没有
        {
            Debug.LogError("没有找到 .lua.txt，请检查目录: " + LuaDir); // 报错提示检查路径
            return; // 结束，不打包
        }

        Directory.CreateDirectory(OutPutPath);      // 输出目录不存在就创建，存在则不动

        AssetBundleBuild build = new AssetBundleBuild
        {
            assetBundleName = BundleName,       //设置包的文件名  
            assetNames = assets.ToArray()           //设置包的资源列表,List转成数组
        };
        
        AssetBundleManifest manifest=BuildPipeline.BuildAssetBundles(
            OutPutPath,                 //1 .AB输出到哪个目录
            new[] {build},      //2. 要构建的包配置数组，
            BuildAssetBundleOptions.ForceRebuildAssetBundle,    //3. 强制重打，防止改了没更新
            EditorUserBuildSettings.activeBuildTarget);             //4. 按照道歉切换的平台打包

        if (manifest == null)       //如果返回为空,说明构建失败
        {
            Debug.LogError("Lua AB 构建失败，请看 Console 的红色报错"); // 输出失败日志
            return; // 结束
        }
        
        AssetDatabase.Refresh(); // 通知 Unity 刷新资源，让它认识新生成的 AB
        Debug.Log("Lua AB 构建成功 → " + OutPutPath + "/" + BundleName + "，文件数=" + assets.Count); // 输出成功日志和文件数
    }
    
}
