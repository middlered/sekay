// Sekai.LogTimeGetter
namespace Sekai;

class LogTimeGetter
{
    public LogTimeGetter()
    {
        TailCall(System.Object..ctor);
    }

    private string GetApplicationCurrentTime()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.DateTime.ToString(/* … */);
        return Result();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if ((w0 & (1UL << 0)) != 0) goto B2;

    B8:
        return Result();
    }

    private string GetTerminalCurrentTime()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = System.DateTime.Now;
        System.DateTime.ToString(/* … */);
        return Result();
    }

    public string GetTime()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Cysharp.Text.ZString.CreateStringBuilder(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = System.DateTime.Now;
        System.DateTime.ToString(/* … */);
        LogTimeGetter.GetApplicationCurrentTime(/* … */);
        _ = UnityEngine.Time.frameCount;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        Cysharp.Text.Utf16ValueStringBuilder.AppendFormat<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Text.Utf16ValueStringBuilder.ToString(/* … */);
        if (w8 != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        if (x19 != 0) goto B14;
        return Result();

    B14:
        UnresolvedCall();
        goto B17;
        goto B17;
        goto B17;

    B17:
        // cmp w1, #1
        if (ArmCondition.NE) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B12;
        goto B11;

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
