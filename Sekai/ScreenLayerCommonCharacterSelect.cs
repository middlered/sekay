// Sekai.ScreenLayerCommonCharacterSelect
namespace Sekai;

class ScreenLayerCommonCharacterSelect
{
    public ScreenLayerCommonCharacterSelect()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        ScreenLayerCharacterSelectBase.OnBoot(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        ScreenLayerCommonCharacterSelectPresenter.Setup(/* … */);
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B10:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        ScreenLayerCharacterSelectBase.OnExited(/* … */);
        if (x8 == 0) goto B3;
        if (x19 == 0) goto B3;
        UnresolvedCall();
        TailCall(Unresolved);

    B3:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        // Generated implementations: 1, 64 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        ScreenLayerCharacterSelectBase.OnInitComponent(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    protected override void OnSelectedTab(UIPartsLeftTabListCellBase.ViewData tab)
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B5:
        if (x19 == 0) goto B11;

    B6:
        // cmp w11, w9
        if (ArmCondition.HS) goto B12;
        // cmp w11, w9
        if (ArmCondition.LO) goto B13;

    B8:
        // cmp x9, x8
        goto B14;

    B9:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B10:
        UnresolvedCall();
        if (x19 != 0) goto B6;

    B11:
        goto B14;

    B12:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B8;

    B13:

    B14:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailJumpIndirect(x4);
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void Show(CharacterSelectCellBase sSizeCellPrefab, CharacterSelectCellBase mSizeCellPrefab, string descriptionMessage, Action<MasterGameCharacter> onSelectCharacter, Action onClickScreenBackButton)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<ScreenLayer.BootArgBase>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;
        TailCall(Sekai.ScreenManager.AddScreen);

    B6:
        UnresolvedCall();
    }

}
