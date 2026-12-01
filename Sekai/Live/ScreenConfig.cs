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
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        // cmp w19, #2
        if (ArmCondition.EQ) goto B31;
        // cmp w19, #1
        if (ArmCondition.NE) goto B37;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnityEngine.Screen.SetResolution(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        if (w9 == 0) goto B41;

    B13:
        return;

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnityEngine.Screen.SetResolution(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        if (w9 != 0) goto B13;
        goto B41;

    B37:
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        UnityEngine.Screen.SetResolution(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (w9 != 0) goto B13;

    B41:
        UnresolvedCall();
        return;
    }

    public static void DownResolution(ScreenConfig.ResolutionQuality resolutionQuality)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B34;

    B33:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        // cmp w9, w19
        if (ArmCondition.NE) goto B35;

    B5:
        return;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B33;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        // cmp w9, w19
        if (ArmCondition.EQ) goto B5;

    B35:
        // cmp w19, #1
        if (ArmCondition.EQ) goto B40;
        if (w19 != 0) goto B46;
        if (w9 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnityEngine.Screen.SetResolution(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        if (w9 == 0) goto B32;

    B21:
        return;

    B40:
        if (w9 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnityEngine.Screen.SetResolution(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:
        if (w9 != 0) goto B21;
        goto B32;

    B46:
        if (w9 != 0) goto B48;
        UnresolvedCall();

    B48:
        UnityEngine.Screen.SetResolution(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (w9 != 0) goto B21;

    B32:
        UnresolvedCall();
        return;
    }

    public static void DownResolutionStreaming(ScreenConfig.ResolutionQuality resolutionQuality)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B34;

    B33:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        // cmp w9, w19
        if (ArmCondition.NE) goto B35;

    B5:
        return;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B33;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        // cmp w9, w19
        if (ArmCondition.EQ) goto B5;

    B35:
        // cmp w19, #1
        if (ArmCondition.EQ) goto B40;
        if (w19 != 0) goto B46;
        if (w9 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnityEngine.Screen.SetResolution(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        if (w9 == 0) goto B32;

    B21:
        return;

    B40:
        if (w9 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnityEngine.Screen.SetResolution(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:
        if (w9 != 0) goto B21;
        goto B32;

    B46:
        if (w9 != 0) goto B48;
        UnresolvedCall();

    B48:
        UnityEngine.Screen.SetResolution(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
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
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Screen.SetResolution(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        return;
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
