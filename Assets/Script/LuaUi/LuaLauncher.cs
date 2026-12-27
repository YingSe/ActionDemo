using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XLua;

public class LuaLauncher : MonoBehaviour        //LUA启动器
{
   private LuaEnv luaEnv;                   //声明lua虚拟机
    private LuaFunction onUpdate;                //指向lua全局里面on_update方法的遥控
    private static LuaLauncher instance;            //单例

    private AssetBundle luaBundle;      //用来保存加载进来的LuaAB包
   void Awake()
   {
       if(instance!=null)                                               //单例防止返回开始界面多了一个
       {
           Destroy(gameObject);
           return;              
       }
       
       luaEnv = new LuaEnv();                   //创建lua虚拟机
       string folder =Application.persistentDataPath+"/HotFix";     // 新版热更包和 version.txt 都在这个目录
       string versionFile=folder +"/version.txt";   // 本地已下载的版本记录
       int version = 0;      // 没有版本文件或读不出来，就按版本 0 处理
       if (System.IO.File.Exists(versionFile))      // 如果本地已经有版本记录
       {
           int.TryParse(System.IO.File.ReadAllText(versionFile).Trim(), out version);   // 读出整数版本号
       }
       
       string updatePath=version>0?folder+"/lua_"+version+".bundle":"";    // 拼出版本化热更包路径，例如 lua_3.bundle
       string basePath=Application.streamingAssetsPath+"/HotFix/lua.bundle";// 安装包里自带的基础包
       string path = basePath;  // 最终加载路径默认是基础包

       if (version > 0 && System.IO.File.Exists(updatePath))   // 版本号有效且对应的热更包存在，才尝试加载
       {
           luaBundle=AssetBundle.LoadFromFile(updatePath);   // 加载带版本号的热更包
           if(luaBundle!=null)path=updatePath;      // 真正加载成功，才记录用的是热更包
       }

       if (luaBundle == null)
       {
           path=basePath;
           luaBundle=AssetBundle.LoadFromFile(basePath);
       }
       
       if (luaBundle == null)       //两个包都没有
       {
           Debug.LogError("Lua AB 加载失败，基础包路径: " + basePath);
           return;
       }
       Debug.Log("本次加载的 Lua AB: " + path); // 看 Console 就知道用了哪一份
       
       luaEnv.AddLoader(Loader);              //  luaBundle（AssetBundle）里加载。
       
      // TextAsset main = Resources.Load<TextAsset>("Lua/main.lua");             //资源路径拿到脚本内容
       TextAsset main= luaBundle.LoadAsset<TextAsset>("main.lua");      //从AB里取main.lua，不再从Resources里读
       
       if (main == null)                                                    //找不到文件返回
       {
           Debug.Log("找不到main.lua文件");
           return;
       }
       try
       {
           luaEnv.DoString(main.text, "main.lua");              //第一个是拿到的TextAsset内容，第二个是报错标签
           LuaFunction entry = luaEnv.Global.Get<LuaFunction>("main");       // 把全局main给entry
           if (entry != null) entry.Call();          //真正执行main()函数体
           else Debug.LogWarning("Lua main.lua 里没有全局函数 main()");
       }
       catch (System.Exception e)
       {
           Debug.LogError("Lua 执行出错: " + e.Message);
       }
       onUpdate = luaEnv.Global.Get<LuaFunction>("on_update");          //取出每帧要调的函数，没写就是null
   }

   void Update()
   {
       if (onUpdate != null)                        //Lua里面没有定义on_update
       {
           onUpdate.Call();                     //调Lua里的on_update()
       }    
   }

   private byte[] Loader(ref string filepath)                           //Xlua里的文件查找器    
   
   
   {
       //TextAsset  ta=Resources.Load<TextAsset>("Lua/"+ filepath+".lua");        //拼路径
       TextAsset ta=luaBundle.LoadAsset<TextAsset>(filepath+".lua");       //从AB里按名字取Lua脚本
       return ta!=null ? ta.bytes : null;                                       
   }

   
   void OnDestroy()
   {
       if (onUpdate != null)
       {
           onUpdate.Dispose();
           onUpdate = null;
       }

      


       if (luaEnv != null)
       {
           luaEnv.DoString("require('StartPanel').Close()");
           luaEnv.Dispose();
           luaEnv = null; 
       }
       
       if (luaBundle != null)   //AB包还在加载
       {
           luaBundle.Unload(true);     //卸载AB包里和暴力的资源
           luaBundle = null;        //清空引用
       }
   }
   
}
