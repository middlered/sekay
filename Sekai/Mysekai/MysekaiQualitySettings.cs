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
        if ((w20 & (1UL << 0)) != 0) goto B7;
        if (w8 == 0) goto B6;
        // cmp w8, w19
        if (ArmCondition.NE) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        // cmp w8, w19
        if (ArmCondition.EQ) goto B5;

    B7:
        if (w8 == 0) goto B13;
        if (w19 == 0) goto B14;

    B9:
        // cmp w19, #1
        if (ArmCondition.NE) goto B17;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(UnityEngine.Application.set_targetFrameRate);

    B13:
        UnresolvedCall();
        if (w19 != 0) goto B9;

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
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        CP.LogUtility.LogError(/* … */);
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
        if ((w20 & (1UL << 0)) != 0) goto B7;
        if (w8 == 0) goto B6;
        // cmp w8, w19
        if (ArmCondition.NE) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        // cmp w8, w19
        if (ArmCondition.EQ) goto B5;

    B7:
        if (w8 == 0) goto B15;
        if (w19 == 0) goto B16;

    B9:
        // cmp w19, #1
        if (ArmCondition.EQ) goto B18;
        // cmp w19, #2
        if (ArmCondition.NE) goto B23;
        Mysekai.MysekaiQualitySettings.SetTargetDpi(/* … */);
        if (w8 == 0) goto B33;
        if (w8 == 0) goto B34;

    B13:
        if (w8 == 0) goto B35;

    B14:
        return;

    B15:
        UnresolvedCall();
        if (w19 != 0) goto B9;

    B16:
        Mysekai.MysekaiQualitySettings.SetTargetDpi(/* … */);
        if (w8 != 0) goto B20;
        goto B19;

    B18:
        Mysekai.MysekaiQualitySettings.SetTargetDpi(/* … */);
        if (w8 != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (w8 == 0) goto B31;
        if (w8 == 0) goto B32;

    B22:
        return;

    B23:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B36;
        if ((w8 & (1UL << 0)) == 0) goto B37;

    B25:
        if (w8 == 0) goto B38;

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        CP.LogUtility.LogError(/* … */);
        return;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B32:
        UnresolvedCall();
        goto B22;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B35:
        UnresolvedCall();
        goto B14;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B37:
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B27;
        goto B28;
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
        if (w8 == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        if (w8 == 0) goto B8;

    B4:
        // fcmp s0, s1
        // fcmp s0, #0.0
        return;

    B5:
        UnresolvedCall();
        _ = UnityEngine.Screen.dpi;
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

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
