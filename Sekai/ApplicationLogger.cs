// Sekai.ApplicationLogger
namespace Sekai;

class ApplicationLogger
{
    static ApplicationLogger()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        TailCall(Unresolved);
    }

    public ApplicationLogger()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(CP.SingletonMonoBehaviour<object>..ctor);
    }

    private byte[] AesEncrypt(string plainText)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<CP.FastAESCrypt>(/* … */);
        _ = System.Text.Encoding.UTF8;
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x20 == 0) goto B7;
        TailCall(CP.FastAESCrypt.Encrypt);

    B7:
        UnresolvedCall();
    }

    public void CreateLogBinFile()
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.FileUtility.Exists(/* … */);
        if (w0 == 0) goto B4;
        CP.FileUtility.DeleteFile(/* … */);

    B4:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        ApplicationLogger.GetUserInformation(/* … */);
        ApplicationLogger.AesEncrypt(/* … */);
        ApplicationLogFile.Write(/* … */);
        if (x21 == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        CP.FileUtility.GetFilePaths(/* … */);
        if (w8 == 0) goto B142;
        if (x21 == 0) goto B143;

    B9:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B19;

    B139:
        if (x9 == 0) goto B140;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B145;
        if (ArmCondition.NE) goto B12;

    B140:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B22;
        goto B107;

    B142:
        UnresolvedCall();
        if (x21 != 0) goto B9;

    B143:
        if (w9 != 0) goto B144;
        UnresolvedCall();

    B144:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B139;

    B19:
        UnresolvedCall();

    B145:
        CallIndirect(x9);
        if (x0 == 0) goto B107;

    B22:

    B23:
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        goto B29;

    B28:

    B29:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B95;
        if (x22 == 0) goto B109;
        if (x9 == 0) goto B35;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B35:
        UnresolvedCall();
        goto B37;

    B36:

    B37:
        CallIndirect(x8);
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        System.IO.Path.GetFileName(/* … */);
        System.String.Format(/* … */);
        ApplicationLogger.AesEncrypt(/* … */);
        ApplicationLogFile.Write(/* … */);
        if (x24 == 0) goto B110;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = System.Environment.CurrentManagedThreadId;
        UnresolvedCall();
        if (x9 == 0) goto B46;

    B44:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B47;
        if (ArmCondition.NE) goto B44;

    B46:
        UnresolvedCall();
        goto B48;

    B47:

    B48:
        CallIndirect(x8);
        if (x0 == 0) goto B66;

    B49:
        if (x9 == 0) goto B53;

    B51:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B54;
        if (ArmCondition.NE) goto B51;

    B53:
        UnresolvedCall();
        goto B55;

    B54:

    B55:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B67;
        if (x24 == 0) goto B84;
        if (x9 == 0) goto B61;

    B59:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B62;
        if (ArmCondition.NE) goto B59;

    B61:
        UnresolvedCall();
        goto B63;

    B62:

    B63:
        CallIndirect(x8);
        if (x0 == 0) goto B85;
        // cmp x8, x26
        if (ArmCondition.GE) goto B69;
        ApplicationLogFile.Write(/* … */);
        if (x23 != 0) goto B49;

    B66:
        UnresolvedCall();
        goto B112;

    B67:
        if (x25 != 0) goto B70;
        goto B77;

    B69:
        if (x25 == 0) goto B77;

    B70:
        if (x9 == 0) goto B74;

    B72:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B75;
        if (ArmCondition.NE) goto B72;

    B74:
        UnresolvedCall();
        goto B76;

    B75:

    B76:
        CallIndirect(x8);

    B77:
        if (x24 != 0) goto B108;
        // cmp w19, #9
        if (ArmCondition.EQ) goto B80;
        if (w19 != 0) goto B95;

    B80:
        if ((w23 & (1UL << 0)) != 0) goto B94;
        System.String.Format(/* … */);
        ApplicationLogger.AesEncrypt(/* … */);
        ApplicationLogFile.Write(/* … */);
        if (x22 == 0) goto B111;
        if (x22 != 0) goto B23;
        goto B107;

    B84:
        UnresolvedCall();
        goto B112;

    B85:
        UnresolvedCall();
        goto B112;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;

    B91:
        // cmp w1, #1
        if (ArmCondition.NE) goto B105;
        UnresolvedCall();
        UnresolvedCall();
        if (x25 != 0) goto B70;
        goto B77;

    B94:
        ApplicationLogger.AesEncrypt(/* … */);
        ApplicationLogFile.Write(/* … */);

    B95:
        if (x19 == 0) goto B103;
        if (x9 == 0) goto B100;

    B98:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B101;
        if (ArmCondition.NE) goto B98;

    B100:
        UnresolvedCall();
        goto B102;

    B101:

    B102:
        CallIndirect(x8);

    B103:
        if (x0 != 0) goto B113;
        return;

    B105:

    B106:
        UnresolvedCall();
        goto B130;

    B107:
        UnresolvedCall();
        goto B112;

    B108:
        UnresolvedCall();
        goto B112;

    B109:
        UnresolvedCall();
        goto B112;

    B110:
        UnresolvedCall();
        goto B112;

    B111:
        UnresolvedCall();

    B112:

    B113:
        UnresolvedCall();
        goto B106;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B129;
        goto B135;

    B129:

    B130:
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;

    B135:
        // cmp w1, #1
        if (ArmCondition.NE) goto B137;
        UnresolvedCall();
        UnresolvedCall();
        goto B95;

    B137:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private string CreateLogFilePath(DateTime date)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = System.DateTime.Date;
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();
    }

    private string CreateLogMessage(ILogUtilityIO.LogType logType, string message, string stackTrance, object[] args)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        _ = System.DateTime.Now;
        if (w8 == 0) goto B7;

    B3:
        TimeUtility.GetCurrentTime(/* … */);
        if (x22 != 0) goto B8;
        goto B20;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        _ = System.DateTime.Now;
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        TimeUtility.GetCurrentTime(/* … */);
        if (x22 == 0) goto B20;

    B8:
        if (x8 == 0) goto B10;
        System.String.Format(/* … */);

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        System.DateTime.ToString(/* … */);
        System.DateTime.ToString(/* … */);
        System.String.Format(/* … */);
        if (x22 == 0) goto B20;
        if (w8 == 0) goto B19;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B19;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B19;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B19;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B19;
        UnresolvedCall();
        System.String.Concat(/* … */);
        return Result();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
    }

    private void DeleteExceededFile()
    {
        // Generated implementations: 2, 132 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        CP.FileUtility.GetFilePaths(/* … */);
        if (x0 != 0) goto B6;
        goto B27;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        CP.FileUtility.GetFilePaths(/* … */);
        if (x0 == 0) goto B27;

    B6:
        // cmp w8, #3
        if (ArmCondition.LT) goto B26;
        if (w8 == 0) goto B10;
        if (x20 != 0) goto B14;
        goto B11;

    B10:
        UnresolvedCall();
        if (x20 != 0) goto B14;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B17;
        if (x21 != 0) goto B21;
        goto B18;

    B17:
        UnresolvedCall();
        if (x21 != 0) goto B21;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B21:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Take<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B26;

    B24:
        if (x0 == 0) goto B27;
        CallIndirect(x9);
        CP.FileUtility.DeleteFile(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B24;

    B26:
        return;

    B27:
        UnresolvedCall();
    }

    private string[] GetApplicationLogFilePaths()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.FileUtility.GetFilePaths);
    }

    private string GetLogFileDirectoryPath()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(UnityEngine.Application.get_persistentDataPath);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.Application.get_persistentDataPath);
    }

    private string GetUserInformation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if (x21 == 0) goto B15;
        if (x8 == 0) goto B12;
        _ = UserInformationModel.UserId;
        UnresolvedCall();
        if (x20 == 0) goto B15;

    B6:
        if (x22 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B38;

    B8:
        if (w8 == 0) goto B37;
        UnresolvedCall();
        if (x8 == 0) goto B16;
        _ = UserInformationModel.UserName;
        if (x0 != 0) goto B19;
        goto B20;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        WordingManager.Get(/* … */);
        if (x20 != 0) goto B6;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        WordingManager.Get(/* … */);
        if (x0 == 0) goto B20;

    B19:
        UnresolvedCall();
        if (x0 == 0) goto B38;

    B20:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B37;
        UnresolvedCall();
        if (w8 == 0) goto B24;
        _ = EnvironmentConfig.ClientVersion;
        if (x0 != 0) goto B25;
        goto B26;

    B24:
        UnresolvedCall();
        _ = EnvironmentConfig.ClientVersion;
        if (x0 == 0) goto B26;

    B25:
        UnresolvedCall();
        if (x0 == 0) goto B38;

    B26:
        // cmp w8, #2
        if (ArmCondition.LS) goto B37;
        UnresolvedCall();
        _ = UnityEngine.SystemInfo.operatingSystem;
        if (x0 == 0) goto B29;
        UnresolvedCall();
        if (x0 == 0) goto B38;

    B29:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B37;
        UnresolvedCall();
        _ = UnityEngine.SystemInfo.graphicsDeviceName;
        if (x0 == 0) goto B32;
        UnresolvedCall();
        if (x0 == 0) goto B38;

    B32:
        // cmp w8, #4
        if (ArmCondition.LS) goto B37;
        UnresolvedCall();
        _ = UnityEngine.SystemInfo.deviceModel;
        if (x0 == 0) goto B35;
        UnresolvedCall();
        if (x0 == 0) goto B38;

    B35:
        // cmp w8, #5
        if (ArmCondition.LS) goto B37;
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void InitializeWording()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        WordingManager.Get(/* … */);
        TailCall(Unresolved);
    }

    private bool IsMatchDate(DateTime date)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = System.DateTime.Year;
        _ = System.DateTime.Year;
        // cmp w20, w0
        if (ArmCondition.NE) goto B11;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = System.DateTime.Month;
        _ = System.DateTime.Month;
        // cmp w20, w0
        if (ArmCondition.NE) goto B11;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = System.DateTime.Day;
        _ = System.DateTime.Day;
        // cmp w19, w0
        return Result();

    B11:
        return Result();
    }

    private void LogMessageReceived(string body, string stackTrace, LogType unityLogType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B9;
        UnresolvedCall();
        CallConstructor<System.Diagnostics.StackTrace>(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        System.String.Format(/* … */);
        if (x8 == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B5:
        if (w8 == 0) goto B12;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        ApplicationLogger.CreateLogMessage(/* … */);
        ApplicationLogger.WriteLog(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B7;
        goto B8;
    }

    public override void OnFinalize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.Application.LogCallback>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Application.remove_logMessageReceived);
    }

    protected override void OnInitialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.SingletonMonoBehaviour<object>.OnInitialize(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = UnityEngine.Application.persistentDataPath;
        System.String.Concat(/* … */);
        UnresolvedCall();
        CP.FileUtility.Exists(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        CP.FileUtility.CreateDirectory(/* … */);

    B8:
        System.String.Concat(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = System.DateTime.Now;
        ApplicationLogger.CreateLogFilePath(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        ApplicationLogger.InitializeWording(/* … */);
        ApplicationLogger.DeleteExceededFile(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Application.LogCallback>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(UnityEngine.Application.add_logMessageReceived);
    }

    public void SetLogWritingType(ApplicationLogger.LogWritingType logWritingType)
    {
        if (w1 == 0) goto B2;
        return;

    B2:
        TailCall(Sekai.ApplicationLogger.WriteBufferingLog);
    }

    private void WriteBufferingLog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        _ = System.Text.StringBuilder.Length;
        // cmp w0, #1
        if (ArmCondition.LT) goto B15;
        System.String.Format(/* … */);
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B6:
        if (w8 == 0) goto B18;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.StackTraceUtility.ExtractStackTrace(/* … */);
        ApplicationLogger.CreateLogMessage(/* … */);
        ApplicationLogger.WriteLog(/* … */);
        if (x0 == 0) goto B20;
        TailCall(System.Text.StringBuilder.Clear);

    B15:
        return;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B20:
        UnresolvedCall();
    }

    private void WriteLog(string logMessage)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ApplicationLogger.AesEncrypt(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B5;
        if (w8 != 0) goto B7;
        TailCall(Sekai.ApplicationLogger.WriteLogFile);

    B5:
        if (x0 == 0) goto B8;
        TailCall(System.Text.StringBuilder.Insert);

    B7:
        UnresolvedCall();
        System.String.Format(/* … */);
        ApplicationLogger.AesEncrypt(/* … */);
        ApplicationLogger.WriteLogFile(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public void WriteLog(ILogUtilityIO.LogType logType, string message, object[] args)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.StackTraceUtility.ExtractStackTrace(/* … */);
        ApplicationLogger.CreateLogMessage(/* … */);
        TailCall(Sekai.ApplicationLogger.WriteLog);
    }

    private void WriteLogFile(byte[] logBytes)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = System.DateTime.Now;
        ApplicationLogger.IsMatchDate(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        ApplicationLogger.CreateLogFilePath(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        ApplicationLogger.DeleteExceededFile(/* … */);

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.ApplicationLogFile.Write);

    B8:
        UnresolvedCall();
    }

    public string get_LogBinFilePath()
    {
        return Result();
    }

    private void set_LogBinFilePath(string value)
    {
        TailCall(Unresolved);
    }

}
