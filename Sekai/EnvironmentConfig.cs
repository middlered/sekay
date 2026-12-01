// Sekai.EnvironmentConfig
namespace Sekai;

class EnvironmentConfig
{
    static EnvironmentConfig()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public EnvironmentConfig()
    {
        TailCall(System.Object..ctor);
    }

    public static string GetPlayerSettingsAssetPath()
    {
        if ((w8 & (1UL << 0)) == 0) goto B20;
        if (w8 == 0) goto B21;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B3:
        UnresolvedCall();
        UnresolvedCall();

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        if (x0 == 0) goto B25;
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B9:
        if (w8 == 0) goto B23;
        UnresolvedCall();
        if (x19 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B12:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B23;
        UnresolvedCall();
        if (x21 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B15:
        // cmp w8, #2
        if (ArmCondition.LS) goto B23;
        UnresolvedCall();
        if (x19 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B18:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B23;
        UnresolvedCall();
        TailCall(System.String.Format);

    B20:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B3;
        goto B4;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();

    B25:
        UnresolvedCall();
    }

    public static string GetPlayerSettingsAssetPath(string buildTarget)
    {
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B26:
        if (x0 == 0) goto B23;
        System.String.ToLower(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        if (x0 == 0) goto B23;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B22;

    B10:
        if (w8 == 0) goto B21;
        UnresolvedCall();
        if (x19 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B22;

    B13:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B21;
        UnresolvedCall();
        if (x21 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B22;

    B16:
        // cmp w8, #2
        if (ArmCondition.LS) goto B21;
        UnresolvedCall();
        if (x19 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B22;

    B19:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B21;
        UnresolvedCall();
        TailCall(System.String.Format);

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();

    B23:
        UnresolvedCall();
    }

    public static string GetPlayerSettingsAssetPath(string platform, string environment)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B19;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B5:
        if (w8 == 0) goto B18;
        UnresolvedCall();
        if (x20 == 0) goto B19;
        System.String.ToLower(/* … */);
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B9:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B18;
        UnresolvedCall();
        if (x21 == 0) goto B19;
        System.String.ToLower(/* … */);
        if (x0 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B13:
        // cmp w8, #2
        if (ArmCondition.LS) goto B18;
        UnresolvedCall();
        System.String.ToLower(/* … */);
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B16:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B18;
        UnresolvedCall();
        TailCall(System.String.Format);

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static string GetPlayerSettingsPath()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B3:
        UnresolvedCall();
        UnresolvedCall();

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        TailCall(System.String.Format);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B3;
        goto B4;
    }

    public static string GetPlayerSettingsPath(EnvironmentConfig.ExecuteEnvironment env)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        System.Enum.ToString(/* … */);
        if (x0 == 0) goto B8;
        System.String.ToLower(/* … */);
        System.String.Format(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    public static string GetPlayerSettingsPath(string platform, string env)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        System.String.ToLower(/* … */);
        TailCall(System.String.Format);

    B4:
        UnresolvedCall();
    }

    public static string GetPlayerSettingsPathParts_Environment()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        return Result();
    }

    public static string GetPlayerSettingsPathParts_Platform()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        return Result();
    }

    public static string GetSignedCookieUrlBase(string profile)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B6;

    B3:
        TailCall(System.String.Format);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B3;

    B6:
        return Result();
    }

    public static void LoadPlayerSettingConfig()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        EnvironmentConfig.GetPlayerSettingsPath(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;
        if (w8 == 0) goto B21;

    B8:
        if (w8 == 0) goto B22;

    B9:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B23;

    B10:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B12:
        if (w8 == 0) goto B26;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        TailCall(CP.LogUtility.LogError);

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B10;

    B23:
        return;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B26:
        UnresolvedCall();
        goto B13;
    }

    public static void LoadPlayerSettingConfig(EnvironmentConfig.ExecuteEnvironment env)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        EnvironmentConfig.GetPlayerSettingsPath(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;
        if (w8 == 0) goto B21;

    B8:
        if (w8 == 0) goto B22;

    B9:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B23;

    B10:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B12:
        if (w8 == 0) goto B26;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        TailCall(CP.LogUtility.LogError);

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B10;

    B23:
        return;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B26:
        UnresolvedCall();
        goto B13;
    }

    public static void SetAppInfo(AppInfoResponse appInfoResponse)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public static void SetupApiEndpoint(string domain)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.Format(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        System.String.Format(/* … */);
        TailCall(Unresolved);
    }

    public static void SetupLogFliter()
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B22;

    B21:
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B3:
        if (w8 == 0) goto B13;

    B4:
        if (x19 == 0) goto B14;

    B5:
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B16;

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B13:
        UnresolvedCall();
        if (x19 != 0) goto B5;

    B14:
        UnresolvedCall();

    B15:

    B16:
        CallIndirect(x8);
        if (w8 == 0) goto B19;
        CP.Realtime.MultiplayCore<object>.set_LogLevel(/* … */);
        if (w8 == 0) goto B20;

    B18:
        UnityEngine.Application.SetStackTraceLogType(/* … */);
        UnityEngine.Application.SetStackTraceLogType(/* … */);
        UnityEngine.Application.SetStackTraceLogType(/* … */);
        TailCall(UnityEngine.Application.SetStackTraceLogType);

    B19:
        UnresolvedCall();
        CP.Realtime.MultiplayCore<object>.set_LogLevel(/* … */);
        if (w8 != 0) goto B18;

    B20:
        UnresolvedCall();
        goto B18;
    }

    public static string get_ApiUrlBase()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B7;

    B3:
        if (w8 == 0) goto B12;

    B4:
        return Result();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B3;

    B7:
        if (w8 == 0) goto B13;
        if (x8 == 0) goto B14;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();
        if (x8 == 0) goto B26;

    B11:
        EnvironmentConfig.SetupApiEndpoint(/* … */);
        if (w8 != 0) goto B4;

    B12:
        UnresolvedCall();
        return Result();

    B13:
        UnresolvedCall();
        if (x8 != 0) goto B9;

    B14:
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B16:
        if (w8 == 0) goto B24;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B26:
        UnresolvedCall();
    }

    public static string get_AssetBundleDataVersion()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = EnvironmentConfig.VersionData;
        if (x0 != 0) goto B6;
        goto B63;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = EnvironmentConfig.VersionData;
        if (x0 == 0) goto B63;

    B6:
        if (x9 == 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x8 == 0) goto B63;
        return Result();

    B11:
        if (w8 == 0) goto B67;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B13:
        if (w8 == 0) goto B19;

    B14:
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B21;
        goto B24;

    B67:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B19:
        UnresolvedCall();
        goto B14;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B24;

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        EnvironmentConfig.LoadPlayerSettingConfig(/* … */);

    B24:
        UnresolvedCall();
        if (w8 == 0) goto B69;
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B26:
        if (w8 == 0) goto B31;

    B27:
        if (x8 != 0) goto B32;
        goto B63;

    B69:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B27;

    B31:
        UnresolvedCall();
        if (x8 == 0) goto B63;

    B32:
        if (x19 == 0) goto B63;
        if (x20 == 0) goto B35;
        UnresolvedCall();
        if (x0 == 0) goto B65;

    B35:
        if (w8 == 0) goto B64;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B40;
        if (w8 == 0) goto B41;

    B38:
        if (x8 != 0) goto B42;
        goto B63;

    B40:
        UnresolvedCall();
        if (w8 != 0) goto B38;

    B41:
        UnresolvedCall();
        if (x8 == 0) goto B63;

    B42:
        if (x20 == 0) goto B44;
        UnresolvedCall();
        if (x0 == 0) goto B65;

    B44:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B64;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B49;
        if (w8 == 0) goto B50;

    B47:
        if (x8 != 0) goto B51;
        goto B63;

    B49:
        UnresolvedCall();
        if (w8 != 0) goto B47;

    B50:
        UnresolvedCall();
        if (x8 == 0) goto B63;

    B51:
        if (x20 == 0) goto B53;
        UnresolvedCall();
        if (x0 == 0) goto B65;

    B53:
        // cmp w8, #2
        if (ArmCondition.LS) goto B64;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B61;
        if (w8 == 0) goto B62;

    B56:
        if (x8 == 0) goto B63;

    B57:
        if (x20 == 0) goto B59;
        UnresolvedCall();
        if (x0 == 0) goto B65;

    B59:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B64;
        UnresolvedCall();
        TailCall(System.String.Format);

    B61:
        UnresolvedCall();
        if (w8 != 0) goto B56;

    B62:
        UnresolvedCall();
        if (x8 != 0) goto B57;

    B63:
        UnresolvedCall();

    B64:
        UnresolvedCall();

    B65:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static string get_AssetBundleInfoUrlBase()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (x8 == 0) goto B8;

    B3:
        if (w9 != 0) goto B5;
        UnresolvedCall();
        if (x8 == 0) goto B20;

    B5:
        TailCall(System.String.Format);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B8:
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B10:
        if (w8 == 0) goto B18;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B20:
        UnresolvedCall();
    }

    public static string get_AssetBundleSecondaryUrlBase()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (x8 == 0) goto B8;

    B3:
        if (w9 != 0) goto B5;
        UnresolvedCall();
        if (x8 == 0) goto B20;

    B5:
        TailCall(System.String.Format);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B8:
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B10:
        if (w8 == 0) goto B18;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B20:
        UnresolvedCall();
    }

    public static string get_AssetBundleUrlBase()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (x8 == 0) goto B8;

    B3:
        if (w9 != 0) goto B5;
        UnresolvedCall();
        if (x8 == 0) goto B20;

    B5:
        TailCall(System.String.Format);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B8:
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B10:
        if (w8 == 0) goto B18;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B20:
        UnresolvedCall();
    }

    public static string get_AssetHash()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (x8 == 0) goto B8;

    B3:
        if (w8 == 0) goto B11;

    B4:
        if (x8 != 0) goto B12;
        goto B21;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B8:
        ApplicationLocalVersionData.LoadFromStorage(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B11:
        UnresolvedCall();
        if (x8 == 0) goto B21;

    B12:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B17;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x0 == 0) goto B21;
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x8 == 0) goto B21;
        return Result();

    B21:
        UnresolvedCall();
    }

    public static string get_ClientAppHash()
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B26;

    B24:
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B3:
        if (w8 == 0) goto B14;

    B4:
        if (w8 == 0) goto B15;

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B16;

    B6:
        if (w8 == 0) goto B27;

    B25:
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B8:
        if (w8 == 0) goto B22;

    B9:
        if (x8 == 0) goto B23;

    B10:
        return Result();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B6;

    B16:
        if (w8 == 0) goto B19;
        EnvironmentConfig.LoadPlayerSettingConfig(/* … */);
        if (w8 != 0) goto B25;
        goto B27;

    B19:
        UnresolvedCall();
        EnvironmentConfig.LoadPlayerSettingConfig(/* … */);
        if (w8 != 0) goto B25;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B22:
        UnresolvedCall();
        if (x8 != 0) goto B10;

    B23:
        UnresolvedCall();
    }

    public static string get_ClientVersion()
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B89;

    B87:
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B3:
        if (w8 == 0) goto B14;

    B4:
        if (w8 == 0) goto B15;

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B16;

    B6:
        if (w8 == 0) goto B90;

    B88:
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B8:
        if (w8 == 0) goto B22;

    B9:
        if (x8 != 0) goto B23;
        goto B84;

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B87;

    B89:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B6;

    B16:
        if (w8 == 0) goto B19;
        EnvironmentConfig.LoadPlayerSettingConfig(/* … */);
        if (w8 != 0) goto B88;
        goto B90;

    B19:
        UnresolvedCall();
        EnvironmentConfig.LoadPlayerSettingConfig(/* … */);
        if (w8 != 0) goto B88;

    B90:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B22:
        UnresolvedCall();
        if (x8 == 0) goto B84;

    B23:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B29;
        if (w8 == 0) goto B93;
        if ((w8 & (1UL << 0)) == 0) goto B35;

    B26:
        if (w8 == 0) goto B36;

    B27:
        if (x8 != 0) goto B94;
        goto B84;

    B29:
        UnresolvedCall();
        if (w8 == 0) goto B103;
        if ((w8 & (1UL << 0)) == 0) goto B42;

    B31:
        if (w8 == 0) goto B43;

    B32:
        if (x8 != 0) goto B44;
        goto B84;

    B93:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B35:
        UnresolvedCall();
        if (w8 != 0) goto B27;

    B36:
        UnresolvedCall();
        if (x8 == 0) goto B84;

    B94:
        if ((w8 & (1UL << 0)) == 0) goto B95;
        if (w8 == 0) goto B96;

    B39:
        if (x8 != 0) goto B97;
        goto B84;

    B95:
        UnresolvedCall();
        if (w8 != 0) goto B39;

    B96:
        UnresolvedCall();
        if (x8 == 0) goto B84;

    B97:
        if ((w8 & (1UL << 0)) == 0) goto B101;
        if (w8 == 0) goto B102;

    B99:
        if (x8 != 0) goto B60;
        goto B84;

    B101:
        UnresolvedCall();
        if (w8 != 0) goto B99;

    B102:
        UnresolvedCall();
        if (x8 == 0) goto B84;

    B60:
        TailCall(System.String.Format);

    B103:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B31;

    B42:
        UnresolvedCall();
        if (w8 != 0) goto B32;

    B43:
        UnresolvedCall();
        if (x8 == 0) goto B84;

    B44:
        if (x20 == 0) goto B84;
        if (x21 == 0) goto B47;
        UnresolvedCall();
        if (x0 == 0) goto B86;

    B47:
        if (w8 == 0) goto B85;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B61;
        if (w8 == 0) goto B62;

    B50:
        if (x8 != 0) goto B63;
        goto B84;

    B61:
        UnresolvedCall();
        if (w8 != 0) goto B50;

    B62:
        UnresolvedCall();
        if (x8 == 0) goto B84;

    B63:
        if (x21 == 0) goto B65;
        UnresolvedCall();
        if (x0 == 0) goto B86;

    B65:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B85;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B70;
        if (w8 == 0) goto B71;

    B68:
        if (x8 != 0) goto B72;
        goto B84;

    B70:
        UnresolvedCall();
        if (w8 != 0) goto B68;

    B71:
        UnresolvedCall();
        if (x8 == 0) goto B84;

    B72:
        if (x21 == 0) goto B74;
        UnresolvedCall();
        if (x0 == 0) goto B86;

    B74:
        // cmp w8, #2
        if (ArmCondition.LS) goto B85;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B82;
        if (w8 == 0) goto B83;

    B77:
        if (x8 == 0) goto B84;

    B78:
        if (x19 == 0) goto B80;
        UnresolvedCall();
        if (x0 == 0) goto B86;

    B80:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B85;
        UnresolvedCall();
        TailCall(System.String.Format);

    B82:
        UnresolvedCall();
        if (w8 != 0) goto B77;

    B83:
        UnresolvedCall();
        if (x8 != 0) goto B78;

    B84:
        UnresolvedCall();

    B85:
        UnresolvedCall();

    B86:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static string get_ClientVersionAPI()
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B38;

    B36:
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B3:
        if (w8 == 0) goto B14;

    B4:
        if (w8 == 0) goto B15;

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B16;

    B6:
        if (w8 == 0) goto B39;

    B37:
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B8:
        if (w8 == 0) goto B22;

    B9:
        if (x8 != 0) goto B40;
        goto B35;

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B36;

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B6;

    B16:
        if (w8 == 0) goto B19;
        EnvironmentConfig.LoadPlayerSettingConfig(/* … */);
        if (w8 != 0) goto B37;
        goto B39;

    B19:
        UnresolvedCall();
        EnvironmentConfig.LoadPlayerSettingConfig(/* … */);
        if (w8 != 0) goto B37;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B22:
        UnresolvedCall();
        if (x8 == 0) goto B35;

    B40:
        if ((w8 & (1UL << 0)) == 0) goto B27;
        if (w8 == 0) goto B28;

    B25:
        if (x8 != 0) goto B41;
        goto B35;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B28:
        UnresolvedCall();
        if (x8 == 0) goto B35;

    B41:
        if ((w8 & (1UL << 0)) == 0) goto B33;
        if (w8 == 0) goto B34;

    B31:
        if (x8 == 0) goto B35;

    B32:
        TailCall(System.String.Format);

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B31;

    B34:
        UnresolvedCall();
        if (x8 != 0) goto B32;

    B35:
        UnresolvedCall();
    }

    public static string get_ClientVersionForTitle()
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B26;

    B24:
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B3:
        if (w8 == 0) goto B14;

    B4:
        if (w8 == 0) goto B15;

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B16;

    B6:
        if (w8 == 0) goto B27;

    B25:
        _ = EnvironmentConfig.ClientVersion;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B8:
        if (w8 == 0) goto B22;

    B9:
        if (x8 == 0) goto B23;

    B10:
        TailCall(System.String.Format);

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B6;

    B16:
        if (w8 == 0) goto B19;
        EnvironmentConfig.LoadPlayerSettingConfig(/* … */);
        if (w8 != 0) goto B25;
        goto B27;

    B19:
        UnresolvedCall();
        EnvironmentConfig.LoadPlayerSettingConfig(/* … */);
        if (w8 != 0) goto B25;

    B27:
        UnresolvedCall();
        _ = EnvironmentConfig.ClientVersion;
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B22:
        UnresolvedCall();
        if (x8 != 0) goto B10;

    B23:
        UnresolvedCall();
    }

    public static PlayerSettingConfig get_ConfigData()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public static bool get_EnableDebugger()
    {
        return Result();
    }

    public static bool get_EnableErrorSound()
    {
        return Result();
    }

    public static string get_EnvironmentProfile()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        return Result();
    }

    public static string get_InformationServerUrlBase()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public static string get_SStateAPIUrlBase()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B7;

    B3:
        if (w8 == 0) goto B12;

    B4:
        return Result();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B3;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();

    B11:
        _ = EnvironmentConfig.ClientAppHash;
        System.String.Format(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B12:
        UnresolvedCall();
        return Result();
    }

    public static string get_SekaiGameAPIDomain()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B7;

    B3:
        if (w8 == 0) goto B12;

    B4:
        CP.Extensions.StringExtensions.HasPlaceholder(/* … */);
        return Result();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B3;

    B7:
        if (w8 == 0) goto B13;
        if (x8 == 0) goto B14;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();
        if (x8 == 0) goto B26;

    B11:
        EnvironmentConfig.SetupApiEndpoint(/* … */);
        if (w8 != 0) goto B4;

    B12:
        UnresolvedCall();
        goto B4;

    B13:
        UnresolvedCall();
        if (x8 != 0) goto B9;

    B14:
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B16:
        if (w8 == 0) goto B24;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B26:
        UnresolvedCall();
    }

    public static string get_SekaiWebDomain()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public static string get_SignedCookieAPIUrlBase()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B7;

    B3:
        if (w8 == 0) goto B10;

    B4:
        return Result();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B3;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B10:
        UnresolvedCall();
        return Result();
    }

    public static ApplicationLocalVersionData get_VersionData()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x8 == 0) goto B7;

    B3:
        if (w8 == 0) goto B10;

    B4:
        return Result();

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B7:
        ApplicationLocalVersionData.LoadFromStorage(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B10:
        UnresolvedCall();
        return Result();
    }

    public static void set_ConfigData(PlayerSettingConfig value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Unresolved);
    }

    public static void set_VersionData(ApplicationLocalVersionData value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Unresolved);
    }

}
