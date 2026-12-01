// Sekai.Core.Live.FrontMusicInfoDebugView
namespace Sekai.Core.Live;

class FrontMusicInfoDebugView
{
    static FrontMusicInfoDebugView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public FrontMusicInfoDebugView()
    {
        TailCall(Sekai.Core.Live.LiveViewBase..ctor);
    }

    public override void OnUpdate(float time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Core.Live.LiveViewBase.OnUpdate(/* … */);
        Core.Live.FrontMusicInfoDebugView.OnUpdateMusicInfo(/* … */);
        if (w8 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;

    B4:
        TailCall(Sekai.Core.Live.FrontMusicInfoDebugView.OnUpdateModelInfo);

    B8:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B4;

    B6:
        return;
    }

    private void OnUpdateModelInfo()
    {
        if ((w8 & (1UL << 0)) == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B21:
        if (x22 != 0) goto B5;
        goto B9;

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B24:
        UnresolvedCall();
        if (x22 == 0) goto B9;

    B5:
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B12;

    B9:
        if (x0 == 0) goto B18;
        TailCall(CP.StatsParameter.SetValue);

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B12:
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        _ = UnityEngine.GameObject.activeSelf;
        if (x0 == 0) goto B18;
        // cmp w8, #0
        TailCall(CP.StatsParameter.SetValue);

    B18:
        UnresolvedCall();
    }

    private void OnUpdateMusicInfo(float time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        CP.StatsParameter.SetValue(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B20;
        if (w8 == 0) goto B8;

    B5:
        if (x0 != 0) goto B9;
        goto B16;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B8:
        UnresolvedCall();
        if (x0 == 0) goto B16;

    B9:
        // fcmp s0, s1
        CP.StatsParameter.SetValue(/* … */);
        if (w8 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B13;

    B22:
        return;

    B23:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;

    B13:
        if (x8 == 0) goto B22;
        CallIndirect(x9);
        if (x19 == 0) goto B16;
        CP.StatsParameter.SetValue(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    public void SetBarCountAction(Func<float> showBarCount)
    {
        TailCall(Unresolved);
    }

    public override void Setup(BaseLiveController baseController)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Core.Live.LiveViewBase.Setup(/* … */);
        Core.Live.FrontMusicInfoDebugView.SetupMusicInfo(/* … */);
        if (w8 == 0) goto B35;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;

    B4:
        if (x0 == 0) goto B31;
        CP.StatsParameter.set_IsActive(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B36;
        if ((w8 & (1UL << 0)) == 0) goto B37;

    B34:
        if (x8 != 0) goto B14;
        goto B15;

    B35:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B4;

    B10:
        if (x0 == 0) goto B31;
        CP.StatsParameter.set_IsActive(/* … */);
        goto B17;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B34;

    B37:
        UnresolvedCall();
        if (x8 == 0) goto B15;

    B14:
        if (x8 != 0) goto B17;

    B15:
        if (x0 == 0) goto B31;
        CP.StatsParameter.SetValue(/* … */);

    B17:
        if (w8 == 0) goto B23;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B24;

    B19:
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B40;
        // cmp w8, #1
        if (ArmCondition.NE) goto B41;
        goto B26;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B19;

    B24:
        return;

    B40:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B41;

    B26:
        if (x19 == 0) goto B41;
        // cmp w11, w10
        if (ArmCondition.HS) goto B43;

    B41:
        if (x0 == 0) goto B31;

    B42:
        TailCall(UnityEngine.GameObject.SetActive);

    B43:
        // cmp x9, x8
        if (x0 != 0) goto B42;

    B31:
        UnresolvedCall();
    }

    private void SetupModelInfo()
    {
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B13:
        if (x8 != 0) goto B6;
        goto B8;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B15:
        UnresolvedCall();
        if (x8 == 0) goto B8;

    B6:
        if (x8 == 0) goto B8;
        return;

    B8:
        if (x0 == 0) goto B10;
        TailCall(CP.StatsParameter.SetValue);

    B10:
        UnresolvedCall();
    }

    private void SetupMusicInfo(BaseLiveController baseController)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        TailCall(CP.StatsParameter.SetValue);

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
        TailCall(CP.LogUtility.LogError);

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

    private void Update()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B37;

    B35:
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B2:
        if (w8 == 0) goto B38;

    B36:
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B5:
        if (w8 == 0) goto B13;

    B6:
        if (x21 != 0) goto B39;
        goto B34;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B35;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B36;

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B13:
        UnresolvedCall();
        if (x21 == 0) goto B34;

    B39:
        CP.StatsParameter.set_IsActive(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B20;
        if (w8 == 0) goto B41;

    B40:
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B17:
        if (w8 == 0) goto B23;

    B18:
        if (x21 != 0) goto B42;
        goto B34;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B40;

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B23:
        UnresolvedCall();
        if (x21 == 0) goto B34;

    B42:
        CP.StatsParameter.set_IsActive(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B30;
        if (w8 == 0) goto B45;

    B43:
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B27:
        if (w8 == 0) goto B33;

    B28:
        if (x20 == 0) goto B34;

    B44:
        TailCall(CP.StatsParameter.set_IsActive);

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B43;

    B45:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B28;

    B33:
        UnresolvedCall();
        if (x20 != 0) goto B44;

    B34:
        UnresolvedCall();
    }

    public static bool get_Enable()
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

    public static bool get_EnableMusicFrame()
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

    public static bool get_EnableMusicId()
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

    public static bool get_EnableMusicTime()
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

    public static void set_Enable(bool value)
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

    public static void set_EnableMusicFrame(bool value)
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

    public static void set_EnableMusicId(bool value)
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

    public static void set_EnableMusicTime(bool value)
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
