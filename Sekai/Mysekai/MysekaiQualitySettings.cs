// Sekai.Mysekai.MysekaiQualitySettings
namespace Sekai.Mysekai;

class MysekaiQualitySettings
{
    public static void SetFpsQuality(MysekaiFpsQualityType fpsQuality, bool forceUpdate = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w20 & (1UL << 0)) != 0) goto B32;
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        // cmp w8, w19
        if (ArmCondition.EQ) goto B5;

    B32:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w19 == 0) goto B14;
        // cmp w19, #1
        if (ArmCondition.NE) goto B17;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(UnityEngine.Application.set_targetFrameRate);

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TailCall(UnityEngine.Application.set_targetFrameRate);

    B17:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B19:
        if (w8 == 0) goto B27;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        CP.LogUtility.LogError(/* … */);

    B5:
        return;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;
    }

    public static void SetImageQuality(MysekaiImageQualityType imageQuality, bool forceUpdate = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w20 & (1UL << 0)) != 0) goto B43;
        if ((w8 & (1UL << 0)) == 0) goto B6;
        // cmp w8, w19
        if (ArmCondition.NE) goto B43;

    B42:
        return;

    B6:
        UnresolvedCall();
        // cmp w8, w19
        if (ArmCondition.EQ) goto B42;

    B43:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w19 == 0) goto B55;
        // cmp w19, #1
        if (ArmCondition.EQ) goto B50;
        // cmp w19, #2
        if (ArmCondition.NE) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();

    B47:
        _ = UnityEngine.Screen.dpi;
        if (w8 == 0) goto B76;
        if ((w8 & (1UL << 0)) == 0) goto B77;

    B12:
        if (w8 == 0) goto B78;

    B49:
        goto B79;

    B50:
        if ((w8 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();

    B52:
        _ = UnityEngine.Screen.dpi;
        if (w8 == 0) goto B62;
        if ((w8 & (1UL << 0)) == 0) goto B63;

    B13:
        if (w8 == 0) goto B64;

    B54:
        goto B65;

    B55:
        if ((w8 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();

    B57:
        _ = UnityEngine.Screen.dpi;
        if (w8 == 0) goto B66;
        if ((w8 & (1UL << 0)) == 0) goto B67;

    B59:
        if (w8 == 0) goto B68;

    B60:
        goto B69;

    B23:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B84;
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B37:
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B62:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B63:
        UnresolvedCall();
        if (w8 != 0) goto B54;

    B64:
        UnresolvedCall();
        // cmp w8, #0

    B65:
        goto B70;

    B66:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B59;

    B67:
        UnresolvedCall();
        if (w8 != 0) goto B60;

    B68:
        UnresolvedCall();
        // cmp w8, #0

    B69:

    B70:
        // fcmp s0, s1
        // fcmp s0, #0.0
        if (w8 == 0) goto B74;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B72:
        UnresolvedCall();
        if (w8 != 0) goto B75;

    B73:
        UnresolvedCall();
        goto B75;

    B74:
        if ((w8 & (1UL << 0)) == 0) goto B72;

    B20:
        if (w8 == 0) goto B73;

    B75:
        return;

    B76:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B77:
        UnresolvedCall();
        if (w8 != 0) goto B49;

    B78:
        UnresolvedCall();
        // cmp w8, #0

    B79:
        // fcmp s0, s1
        // fcmp s0, #0.0
        if (w8 == 0) goto B83;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B81:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B82:
        UnresolvedCall();
        goto B22;

    B83:
        if ((w8 & (1UL << 0)) == 0) goto B81;

    B21:
        if (w8 == 0) goto B82;

    B22:
        return;

    B84:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B37;

    B25:
        if (w8 == 0) goto B38;

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        if (w8 != 0) goto B85;
        UnresolvedCall();

    B85:
        CP.LogUtility.LogError(/* … */);
        return;
    }

    public static void SetQuality(MysekaiOptionSettingData data, bool forceUpdate = false)
    {
        if (x0 == 0) goto B2;
        Mysekai.MysekaiQualitySettings.SetImageQuality(/* … */);
        TailCall(Sekai.Mysekai.MysekaiQualitySettings.SetFpsQuality);

    B2:
        UnresolvedCall();
    }

    private static void SetTargetDpi(int targetDpi)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        _ = UnityEngine.Screen.dpi;
        if (w8 == 0) goto B10;

    B9:
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B3:
        if (w8 == 0) goto B8;

    B4:
        // fcmp s0, s1
        // fcmp s0, #0.0
        return;

    B5:
        UnresolvedCall();
        _ = UnityEngine.Screen.dpi;
        if (w8 != 0) goto B9;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B8:
        UnresolvedCall();
        goto B4;
    }

    public static MysekaiFpsQualityType get_FpsQuality()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public static MysekaiImageQualityType get_ImageQuality()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    private static void set_FpsQuality(MysekaiFpsQualityType value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return;
    }

    private static void set_ImageQuality(MysekaiImageQualityType value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return;
    }

}
