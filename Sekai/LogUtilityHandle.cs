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
        if (w8 == 0) goto B7;

    B6:
        TailCall(Sekai.LogUtilityHandle.PlayHandleExceptionSE);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B7:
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
        goto B25;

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
        if (w0 == 0) goto B25;

    B6:
        if (w8 == 0) goto B26;

    B25:
        return;

    B26:
        TailCall(Unresolved);
    }

}
