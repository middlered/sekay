// Sekai.ScreenLayerCharacterArchiveCharacterSelect
namespace Sekai;

class ScreenLayerCharacterArchiveCharacterSelect
{
    public ScreenLayerCharacterArchiveCharacterSelect()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        ScreenLayerCharacterSelectBase.OnBoot(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    private void OnClickCharacterCell(CharacterSelectCellBase clickCell)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B5;

    B4:
        CharacterSelectCellBase.EndAnimation(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B33:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B23;
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        CharacterSelectCellBase.EndAnimationForSelect(/* … */);
        goto B5;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        UnresolvedCall();
        CallConstructor<CharacterArchive.ScreenLayerCharacterArchive.BootData>(/* … */);
        if (x19 == 0) goto B24;
        if (x8 == 0) goto B24;
        if (x20 == 0) goto B24;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        ScreenManager.PushUIScreen(/* … */);
        return;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;

    B29:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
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
        TailCall(Sekai.ScreenLayerCharacterSelectBase.OnExited);
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B13:
        if (x0 != 0) goto B6;
        goto B10;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B15:
        UnresolvedCall();
        if (x0 == 0) goto B10;

    B6:
        OutGameController.PlayBgm(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        ScreenManager.ShowBackground(/* … */);
        TailCall(Sekai.ScreenLayerCharacterSelectBase.OnInitComponent);

    B10:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    protected override void OnSelectedTab(UIPartsLeftTabListCellBase.ViewData tab)
    {
        if ((w8 & (1UL << 0)) == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B17:
        if (x19 == 0) goto B23;

    B18:
        // cmp w11, w9
        if (ArmCondition.HS) goto B24;
        // cmp w11, w9
        if (ArmCondition.LO) goto B25;

    B20:
        // cmp x9, x8
        goto B26;

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B22:
        UnresolvedCall();
        if (x19 != 0) goto B18;

    B23:
        goto B26;

    B24:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B20;

    B25:

    B26:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailJumpIndirect(x4);
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

}
