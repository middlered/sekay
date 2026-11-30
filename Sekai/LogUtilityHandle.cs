// Sekai.LogUtilityHandle
namespace Sekai;

class LogUtilityHandle
{
    static LogUtilityHandle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public LogUtilityHandle()
    {
        TailCall(System.Object..ctor);
    }

    public static void HandleException(string logString, string stackTrace, LogType type)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.LogUtilityHandle.PlayHandleExceptionSE);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.LogUtilityHandle.PlayHandleExceptionSE);
    }

    public static void HandleExceptionError(Exception exception)
    {
        return;
    }

    public static void HandleLogError(string formatMessage, object[] args)
    {
        return;
    }

    public static void HandleLogErrorReport(LogReportType type, string formatMessage)
    {
        return;
    }

    public static void PlayHandleExceptionSE(LogType type)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = UnityEngine.Application.isPlaying;
        if (w0 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B13;

    B6:
        if (w8 == 0) goto B9;
        _ = EnvironmentConfig.EnableErrorSound;
        if (w0 != 0) goto B10;
        goto B13;

    B9:
        UnresolvedCall();
        _ = EnvironmentConfig.EnableErrorSound;
        if (w0 == 0) goto B13;

    B10:
        _ = UnityEngine.Time.time;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        // fcmp s0, s1
        // ccmp w9, #4, #0, pl
        if (ArmCondition.EQ) goto B14;

    B13:
        return;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (w19 == 0) goto B20;
        // cmp w19, #4
        if (ArmCondition.NE) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        goto B22;

    B20:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;

    B22:
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B23:
        UnresolvedCall();
    }

}
