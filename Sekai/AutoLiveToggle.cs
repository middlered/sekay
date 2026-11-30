// Sekai.AutoLiveToggle
namespace Sekai;

class AutoLiveToggle
{
    public AutoLiveToggle()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnToggleOff()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x8 != 0) goto B9;

    B5:
        return;

    B6:

    B7:
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B5;

    B9:
        TailJumpIndirect(x2);

    B10:
        UnresolvedCall();
    }

    private void OnToggleOn()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Utility.UserDataUtility.GetBoostCount(/* … */);
        if (w0 != 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w8 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if (x8 != 0) goto B13;

    B9:
        return;

    B10:

    B11:
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B9;

    B13:
        TailJumpIndirect(x2);

    B14:
        if ((w9 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (w8 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        if (x8 != 0) goto B23;
        goto B24;

    B20:

    B21:
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B24;

    B23:
        CallIndirect(x9);

    B24:
        if (x0 == 0) goto B31;
        CallIndirect(x9);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B31;
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B31:
        UnresolvedCall();
    }

    private void SetAutoState(bool active)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B5;
        if (w8 != 0) goto B7;
        goto B6;

    B5:

    B6:

    B7:
        return;
    }

    public void Setup(AutoLiveToggle.AutoType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        AutoLiveUtility.GetAutoLiveRemainingCount(/* … */);
        Utility.UserDataUtility.GetBoostCount(/* … */);
        // cmp w21, #1
        if (ArmCondition.EQ) goto B11;
        // cmp w20, #1
        if (ArmCondition.GE) goto B11;
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (w8 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        if (x8 != 0) goto B22;
        goto B23;

    B11:
        _ = AutoLiveToggle.IsAuto;
        if ((w0 & (1UL << 0)) == 0) goto B15;
        // cmp w21, #1
        if (ArmCondition.EQ) goto B17;
        // cmp w8, #0
        if (ArmCondition.LE) goto B16;
        goto B17;

    B15:

    B16:

    B17:
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        goto B23;

    B19:

    B20:
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B23;

    B22:
        CallIndirect(x9);

    B23:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B26;
        UnresolvedCall();
        TailCall(Sekai.AutoLiveToggle.UpdateBalloonText);

    B26:
        UnresolvedCall();
    }

    private void UpdateBalloonText(int autoQuantity)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #1
        if (ArmCondition.LT) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        WordingManager.Get(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        System.String.Format(/* … */);
        if (x19 == 0) goto B11;
        CallIndirect(x9);
        return;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B11;
        TailJumpIndirect(x3);

    B11:
        UnresolvedCall();
    }

    public bool get_IsAuto()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B5;
        if (w8 != 0) goto B6;
        // cmp w8, #0
        return Result();

    B5:
        // cmp w8, #0
        return Result();

    B6:
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;
    }

    public Action get_OnToggleOffEvent()
    {
        return Result();
    }

    public Action get_OnToggleOnEvent()
    {
        return Result();
    }

    public UIPartsToggle get_Toggle()
    {
        return Result();
    }

    public void set_OnToggleOffEvent(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnToggleOnEvent(Action value)
    {
        TailCall(Unresolved);
    }

}
