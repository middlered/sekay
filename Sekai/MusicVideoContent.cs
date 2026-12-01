// Sekai.MusicVideoContent
namespace Sekai;

class MusicVideoContent
{
    public MusicVideoContent()
    {
        TailCall(Sekai.BaseMusicSelectLayer..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B16;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B16;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B16;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    protected override void CreateTabDataList()
    {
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<UIPartsTabListUnitLogoCell.LogoViewData>(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UIPartsTabListUnitLogoCell.LogoViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UIPartsTabListUnitLogoCell.LogoViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UIPartsTabListUnitLogoCell.LogoViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UIPartsTabListUnitLogoCell.LogoViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UIPartsTabListUnitLogoCell.LogoViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UIPartsTabListUnitLogoCell.LogoViewData>(/* … */);
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<UIPartsTabListUnitLogoCell.LogoViewData>(/* … */);

    B6:
        UnresolvedCall();
        goto B8;

    B7:

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        // cmp w21, w8
        if (ArmCondition.GE) goto B16;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        MusicUtility.MyListIndexToCategoryType(/* … */);
        MusicUtility.GetMyList(/* … */);
        if (x0 == 0) goto B7;
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UIPartsTabListUnitLogoCell.LogoViewData>(/* … */);
        goto B6;

    B16:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        TailCall(Unresolved);

    B17:
        UnresolvedCall();
    }

    public void ExitStart()
    {
        return;
    }

    private static string GetTextKey(MusicVideoSortKey key)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #2
        // cmp w19, #1
        return Result();
    }

    public void Initialize()
    {
        if ((w8 & (1UL << 0)) == 0) goto B26;
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B25:
        if (x8 != 0) goto B6;
        goto B23;

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B27:
        UnresolvedCall();
        if (x8 == 0) goto B23;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B23;
        ScreenManager.AddScreen(/* … */);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B13;
        goto B18;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B18;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B23;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B23;
        ScreenLayerMusicSelectBackground.ChangeDifficulty(/* … */);

    B18:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B21:
        if (x20 == 0) goto B23;
        // cmp w21, #2
        // cmp w21, #1
        UIPartsSortFilterButton.set_TextKey(/* … */);
        MusicVideoContent.InitializeTab(/* … */);
        TailJumpIndirect(x2);

    B23:
        UnresolvedCall();
    }

    private void InitializeConfig()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B17;
        _ = ApplicationLocalSettings.DefaultMusicType;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        if (x21 == 0) goto B17;
        // cmp w23, #2
        // cmp w23, #1
        UIPartsSortFilterButton.set_TextKey(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B16;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B10:
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B12:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B17;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B17;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    private void InitializeTab()
    {
        // Generated implementations: 3, 84 bytes total.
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

    B2:
        if (x21 == 0) goto B28;
        if (w8 == 0) goto B58;

    B62:
        if (x1 != 0) goto B64;
        if (w9 != 0) goto B63;
        UnresolvedCall();

    B63:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B64:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B59;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B13;
        if (x8 == 0) goto B59;
        // cmp w9, w10
        if (ArmCondition.HS) goto B60;
        UnresolvedCall();
        goto B16;

    B13:
        if (x8 == 0) goto B59;
        if (w9 == 0) goto B60;
        UnresolvedCall();

    B16:
        if (x8 == 0) goto B59;
        // cmp w9, w10
        if (ArmCondition.HS) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B59;
        UnresolvedCall();
        if (x0 == 0) goto B59;
        UIPartsTabList.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Array.FindIndex<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B59;
        if (x21 == 0) goto B59;
        if (x0 == 0) goto B59;
        _ = UnityEngine.RectOffset.top;
        if (x8 == 0) goto B59;
        if (x0 == 0) goto B59;
        CallIndirect(x9);
        if (x8 == 0) goto B59;
        if (x0 == 0) goto B59;
        UI.ListView.SetContentPosition(/* … */);
        return;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<UIPartsTabListUnitLogoCell.LogoViewData>(/* … */);
        if (x21 == 0) goto B59;
        if (x22 == 0) goto B33;
        UnresolvedCall();
        if (x0 == 0) goto B61;

    B33:
        if (w8 == 0) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UIPartsTabListUnitLogoCell.LogoViewData>(/* … */);
        if (x22 == 0) goto B36;
        UnresolvedCall();
        if (x0 == 0) goto B61;

    B36:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UIPartsTabListUnitLogoCell.LogoViewData>(/* … */);
        if (x22 == 0) goto B39;
        UnresolvedCall();
        if (x0 == 0) goto B61;

    B39:
        // cmp w8, #2
        if (ArmCondition.LS) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UIPartsTabListUnitLogoCell.LogoViewData>(/* … */);
        if (x22 == 0) goto B42;
        UnresolvedCall();
        if (x0 == 0) goto B61;

    B42:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UIPartsTabListUnitLogoCell.LogoViewData>(/* … */);
        if (x22 == 0) goto B45;
        UnresolvedCall();
        if (x0 == 0) goto B61;

    B45:
        // cmp w8, #4
        if (ArmCondition.LS) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UIPartsTabListUnitLogoCell.LogoViewData>(/* … */);
        if (x22 == 0) goto B48;
        UnresolvedCall();
        if (x0 == 0) goto B61;

    B48:
        // cmp w8, #5
        if (ArmCondition.LS) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UIPartsTabListUnitLogoCell.LogoViewData>(/* … */);
        if (x22 == 0) goto B51;
        UnresolvedCall();
        if (x0 == 0) goto B61;

    B51:
        // cmp w8, #6
        if (ArmCondition.LS) goto B60;
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<UIPartsTabListUnitLogoCell.LogoViewData>(/* … */);
        if (x22 == 0) goto B54;
        UnresolvedCall();
        if (x0 == 0) goto B61;

    B54:
        // tst w8, #0xfffffff8
        if (ArmCondition.EQ) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<LastSelectedMusicConfig>(/* … */);
        if (x21 == 0) goto B59;
        if (x8 == 0) goto B59;
        if (w8 != 0) goto B62;

    B58:
        UnresolvedCall();
        goto B62;

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();

    B61:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnClickButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B6:
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B9;
        UnresolvedCall();
        return;

    B9:
        UnresolvedCall();
    }

    private void OnClickFilterButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B8;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(UnityEngine.Object.op_Equality);

    B8:
        UnresolvedCall();
    }

    private void OnClickSortButton()
    {
        return;
    }

    private void OnDecideCallBack(MusicItemData data)
    {
        if (x1 == 0) goto B7;
        if (x0 == 0) goto B4;

    B6:
        UnityEngine.Behaviour.set_enabled(/* … */);
        TailCall(Unresolved);

    B7:
        if (x0 != 0) goto B6;

    B4:
        UnresolvedCall();
    }

    protected void OnFilterOK()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B18;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;

    B6:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B19;
        MusicVideoFilterDialog.GetUnCheckedMVTypes(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();
        ApplicationLocalSettings.SaveToStorage(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;
        goto B18;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B12:
        if (w8 == 0) goto B17;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B14:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B19;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    protected override void Setup()
    {
        TailCall(Sekai.MusicVideoContent.InitializeConfig);
    }

    public void UnLoad(bool ret)
    {
        if ((w1 & (1UL << 0)) == 0) goto B7;
        return;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B6;
        TailCall(Sekai.OutGameController.PlayBgm);

    B6:
        UnresolvedCall();
    }

}
