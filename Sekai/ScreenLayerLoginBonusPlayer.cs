// Sekai.ScreenLayerLoginBonusPlayer
namespace Sekai;

class ScreenLayerLoginBonusPlayer
{
    public ScreenLayerLoginBonusPlayer()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void ChainLoginBonus(List<UserLoginBonus> bonuses)
    {
        // Generated implementations: 4, 256 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B50;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B50;
        if (w8 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B50;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B50;
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B50;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B50;
        ScreenLayerNormalLoginBonus.Setup(/* … */);
        if (x20 != 0) goto B27;
        goto B50;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B50;
        TailCall(Sekai.ScreenManager.RemoveScreen);

    B19:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B50;
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B50;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B50;
        ScreenLayerBeginnerLoginBonus.Setup(/* … */);
        if (x20 == 0) goto B50;

    B27:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B28:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B50;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        return;

    B30:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B50;
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B50;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        if (x1 != 0) goto B53;
        if (w9 != 0) goto B52;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B53:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B50;
        ScreenLayerEventLoginBonus.Setup(/* … */);
        if (w8 == 0) goto B46;
        if (x22 == 0) goto B47;

    B44:
        if (x20 == 0) goto B50;

    B45:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll(/* … */);
        goto B28;

    B46:
        UnresolvedCall();
        if (x22 != 0) goto B44;

    B47:
        if (w9 != 0) goto B49;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 != 0) goto B45;

    B50:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        return;
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B4;
        TailCall(Sekai.OutGameController.PlayBgm);

    B4:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    public void Play()
    {
        TailCall(Sekai.ScreenLayerLoginBonusPlayer.ChainLoginBonus);
    }

    public void Setup(List<UserLoginBonus> bonuses)
    {
        TailCall(Unresolved);
    }

    public bool get_IsExiting()
    {
        // cmp w8, #5
        return Result();
    }

    public Action get_OnStartLoginBonusEvent()
    {
        return Result();
    }

    public void set_OnStartLoginBonusEvent(Action value)
    {
        TailCall(Unresolved);
    }

}
