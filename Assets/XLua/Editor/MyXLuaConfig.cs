using System;
using System.Reflection;
using XLua;

public static class MyXLuaConfig
{
    [BlackList]
    public static Func<MemberInfo, bool> SkipSpanMethods = (memberInfo) =>
    {
        if (memberInfo is MethodBase mb)
        {
            foreach (var p in mb.GetParameters())
            {
                var t = p.ParameterType;
                if (!t.IsGenericType) continue;
                var n = t.GetGenericTypeDefinition().FullName;
                if (n == "System.Span`1" || n == "System.ReadOnlySpan`1") return true;
            }
        }
        return false;
    };
}