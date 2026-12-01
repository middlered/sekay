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
        if (w8 == 0) goto B10;

    B9:
        TailCall(Sekai.LogUtilityHandle.PlayHandleExceptionSE);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B10:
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
        goto B34;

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
        if (w0 == 0) goto B34;

    B6:
        if (w8 == 0) goto B30;
        _ = EnvironmentConfig.EnableErrorSound;
        if (w0 != 0) goto B31;
        goto B34;

    B30:
        UnresolvedCall();
        _ = EnvironmentConfig.EnableErrorSound;
        if (w0 == 0) goto B34;

    B31:
        _ = UnityEngine.Time.time;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        // fcmp s0, s1
        // ccmp w9, #4, #0, pl
        if (ArmCondition.EQ) goto B35;

    B34:
        return;

    B35:
        if (w9 != 0) goto B37;
        UnresolvedCall();

    B37:
        if (w19 == 0) goto B41;
        // cmp w19, #4
        if (ArmCondition.NE) goto B34;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        goto B43;

    B41:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;

    B43:
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B44:
        UnresolvedCall();
    }

}
