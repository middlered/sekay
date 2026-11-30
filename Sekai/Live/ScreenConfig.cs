// Sekai.Live.ScreenConfig
namespace Sekai.Live;

class ScreenConfig
{
    static ScreenConfig()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Screen.width;
        _ = UnityEngine.Screen.height;
        _ = UnityEngine.Screen.dpi;
        // fcmp s0, s2
        // fcmp s0, s1
        // fcmp s0, s9
        // fcmp s1, s9
        _ = UnityEngine.Screen.dpi;
        // fcmp s0, s8
        // fcmp s0, s1
        // fcmp s0, s9
        // fcmp s1, s9
        // fcmp s0, s2
        // fcmp s0, s1
        // fcmp s0, s9
        // fcmp s1, s9
        // fcmp s0, s8
        // fcmp s0, s1
        // fcmp s0, s9
        // fcmp s1, s9
        _ = UnityEngine.Screen.dpi;
        // fcmp s0, s2
        // fcmp s0, s1
        // fcmp s0, s9
        // fcmp s1, s9
        _ = UnityEngine.Screen.dpi;
        // fcmp s0, s2
        // fcmp s0, s1
        // fcmp s0, s9
        // fcmp s1, s9
        _ = UnityEngine.Screen.dpi;
        // fcmp s0, s2
        // fcmp s0, s1
        // fcmp s0, s9
        // fcmp s1, s9
        _ = UnityEngine.Screen.dpi;
        // fcmp s0, s2
        // fcmp s0, s1
        // fcmp s0, s9
        // fcmp s1, s9
        return Result();
    }

    public static void DownResolution(MVQualityType qualityType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w19, #2
        if (ArmCondition.EQ) goto B9;
        // cmp w19, #1
        if (ArmCondition.NE) goto B14;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Screen.SetResolution(/* … */);
        if (w8 == 0) goto B19;
        if (w9 != 0) goto B13;
        goto B24;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Screen.SetResolution(/* … */);
        if (w8 == 0) goto B21;
        if (w9 == 0) goto B24;

    B13:
        return;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Screen.SetResolution(/* … */);
        if (w8 == 0) goto B23;
        if (w9 != 0) goto B13;
        goto B24;

    B19:
        UnresolvedCall();
        if (w9 != 0) goto B13;
        goto B24;

    B21:
        UnresolvedCall();
        if (w9 != 0) goto B13;
        goto B24;

    B23:
        UnresolvedCall();
        if (w9 != 0) goto B13;

    B24:
        UnresolvedCall();
        return;
    }

    public static void DownResolution(ScreenConfig.ResolutionQuality resolutionQuality)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (w8 == 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        // cmp w9, w19
        if (ArmCondition.NE) goto B10;

    B5:
        return;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        // cmp w9, w19
        if (ArmCondition.EQ) goto B5;

    B10:
        // cmp w19, #1
        if (ArmCondition.EQ) goto B17;
        if (w19 != 0) goto B22;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Screen.SetResolution(/* … */);
        if (w8 == 0) goto B27;
        if (w9 != 0) goto B21;
        goto B32;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Screen.SetResolution(/* … */);
        if (w8 == 0) goto B29;
        if (w9 == 0) goto B32;

    B21:
        return;

    B22:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnityEngine.Screen.SetResolution(/* … */);
        if (w8 == 0) goto B31;
        if (w9 != 0) goto B21;
        goto B32;

    B27:
        UnresolvedCall();
        if (w9 != 0) goto B21;
        goto B32;

    B29:
        UnresolvedCall();
        if (w9 != 0) goto B21;
        goto B32;

    B31:
        UnresolvedCall();
        if (w9 != 0) goto B21;

    B32:
        UnresolvedCall();
        return;
    }

    public static void DownResolutionStreaming(ScreenConfig.ResolutionQuality resolutionQuality)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (w8 == 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        // cmp w9, w19
        if (ArmCondition.NE) goto B10;

    B5:
        return;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        // cmp w9, w19
        if (ArmCondition.EQ) goto B5;

    B10:
        // cmp w19, #1
        if (ArmCondition.EQ) goto B17;
        if (w19 != 0) goto B22;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Screen.SetResolution(/* … */);
        if (w8 == 0) goto B27;
        if (w9 != 0) goto B21;
        goto B32;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Screen.SetResolution(/* … */);
        if (w8 == 0) goto B29;
        if (w9 == 0) goto B32;

    B21:
        return;

    B22:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnityEngine.Screen.SetResolution(/* … */);
        if (w8 == 0) goto B31;
        if (w9 != 0) goto B21;
        goto B32;

    B27:
        UnresolvedCall();
        if (w9 != 0) goto B21;
        goto B32;

    B29:
        UnresolvedCall();
        if (w9 != 0) goto B21;
        goto B32;

    B31:
        UnresolvedCall();
        if (w9 != 0) goto B21;

    B32:
        UnresolvedCall();
        return;
    }

    public static void ResetResolution()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Screen.SetResolution(/* … */);
        if (w8 == 0) goto B7;
        if (w8 == 0) goto B8;

    B6:
        return;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B8:
        UnresolvedCall();
        goto B6;
    }

    public static ScreenConfig.ResolutionQuality get_CurrentResolutionQuality()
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

    private static void set_CurrentResolutionQuality(ScreenConfig.ResolutionQuality value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return;
    }

}
