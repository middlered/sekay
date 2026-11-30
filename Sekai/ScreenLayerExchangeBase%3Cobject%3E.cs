// Sekai.ScreenLayerExchangeBase<object>
namespace Sekai;

class ScreenLayerExchangeBase<object>
{
    protected ScreenLayerExchangeBase()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void CreateLeftTabData()
    {
        CallIndirect(x9);
        if (x0 == 0) goto B2;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    private T GetTabCellData(T tabCellData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<ScreenLayerExchangeBase.<>c__DisplayClass15_0<object>>(/* … */);
        if (x21 == 0) goto B10;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B7;
        return Result();

    B7:
        if (x8 == 0) goto B10;
        if (w9 == 0) goto B11;
        return Result();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B2:
        UnresolvedCall();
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
        CallIndirect(x9);
        if (x0 == 0) goto B2;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    protected virtual void OnSelectTabCell(T tabCellData)
    {
        ScreenLayerExchangeBase<object>.GetTabCellData(/* … */);
        TailCall(Unresolved);
    }

    public override void OnWillExit()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B2:
        UnresolvedCall();
    }

    protected virtual void SetupLeftTab()
    {
        // Generated implementations: 1, 252 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (w8 == 0) goto B6;
        ScreenLayerExchangeBase<object>.GetTabCellData(/* … */);
        goto B9;

    B6:
        if (x8 == 0) goto B35;
        if (w9 == 0) goto B36;

    B9:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B35;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (w8 == 0) goto B16;

    B12:
        if ((w9 & (1UL << 0)) == 0) goto B17;

    B13:
        if (x24 != 0) goto B28;
        goto B18;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B16:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B17:
        UnresolvedCall();
        if (x24 != 0) goto B28;

    B18:
        if ((w8 & (1UL << 0)) == 0) goto B31;
        if (w8 == 0) goto B32;

    B20:
        if ((w9 & (1UL << 0)) == 0) goto B33;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();

    B28:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B35;
        if (x22 == 0) goto B35;
        CallIndirect(x9);
        TailJumpIndirect(x3);

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B32:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
    }

}
