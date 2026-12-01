// Sekai.ScreenLayerLiveCostumeCharacterSelect
namespace Sekai;

class ScreenLayerLiveCostumeCharacterSelect
{
    public ScreenLayerLiveCostumeCharacterSelect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerCharacterSelectBase..ctor);
    }

    protected override void CreateScreen(UIPartsLeftTabListCellBase.ViewData tab, Action<CharacterSelectCellBase> onClickCell)
    {
        TailCall(Sekai.ScreenLayerCharacterSelectBase.CreateScreen);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();

    B11:
        ScreenLayerCharacterSelectBase.OnBoot(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        APIManager.IsExecutingSerialAPI(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B7:
        ScreenLayer.ScreenBootDone(/* … */);
        TailCall(Sekai.TutorialUtility.ShowTutorialSlideByType);

    B8:
        UnresolvedCall();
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
        UnresolvedCall();
        if (x21 == 0) goto B15;
        if (w8 == 0) goto B11;
        CostumeUtility.IsChangeableUnit(/* … */);
        if (w0 == 0) goto B12;

    B5:
        TutorialUtility.ShowTutorialSlideByType(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        LiveCostumeUnitSelectDialog.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
        CostumeUtility.IsChangeableUnit(/* … */);
        if (w0 != 0) goto B5;

    B12:
        if (x1 == 0) goto B15;
        if (x8 == 0) goto B15;
        TailCall(Sekai.ScreenLayerLiveCostumeCharacterSelect.TransitionCostumeSelect);

    B15:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        TailCall(Sekai.ScreenLayerCharacterSelectBase.OnExitStart);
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
        TailCall(Sekai.ScreenLayerCharacterSelectBase.OnInitComponent);
    }

    protected override void OnScreenStart()
    {
        TailCall(Sekai.ScreenLayerCharacterSelectBase.OnScreenStart);
    }

    private void OnSelectUnit(MasterGameCharacter masterGameCharacter, UnitType unitType)
    {
        TailCall(Sekai.ScreenLayerLiveCostumeCharacterSelect.TransitionCostumeSelect);
    }

    protected override void OnSelectedTab(UIPartsLeftTabListCellBase.ViewData tab)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerCharacterSelectBase.OnSelectedTab(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailJumpIndirect(x4);
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void TransitionCostumeSelect(CharacterSelectCellBase targetCell, UnitType unitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B5;

    B4:
        CharacterSelectCellBase.EndAnimation(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B34:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B24;
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        CharacterSelectCellBase.EndAnimationForSelect(/* … */);
        goto B5;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        if (x21 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (x9 == 0) goto B25;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B25;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B25;
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B25;
        ScreenManager.GetLayerComponent<object>(/* … */);
        return;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;

    B30:
        // cmp w1, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B15;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private IEnumerator WaitForAPI()
    {
        // Generated implementations: 6, 304 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

}
