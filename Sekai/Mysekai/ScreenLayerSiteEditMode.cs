// Sekai.Mysekai.ScreenLayerSiteEditMode
namespace Sekai.Mysekai;

class ScreenLayerSiteEditMode
{
    public ScreenLayerSiteEditMode()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void ApplyFixtureFilter()
    {
        Mysekai.MysekaiFixtureFilteredData.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B5;
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (x0 == 0) goto B5;
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    private bool CheckPutLimit(int fixtureId, int colorId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.SiteEditModeUtility.CanPutFixtureInCurrentSite(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B10;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    private bool CheckReplaceFixture(int prevFixtureId, int nextFixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterFixture(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterFixture(/* … */);
        // cmp x20, #0
        // ccmp x0, #0, #4, ne
        if (ArmCondition.NE) goto B6;
        return Result();

    B6:
        Mysekai.SiteEditModeUtility.CanReplaceFixture(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return Result();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B14;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        return Result();

    B14:
        UnresolvedCall();
    }

    private void CleanUpFixture()
    {
        if (x0 == 0) goto B2;
        Mysekai.SiteLayoutEditor.CleanUpLayout(/* … */);

    B2:
        if (x0 == 0) goto B6;
        _ = Mysekai.ExpansionContentListSelector.ContentListType;
        if (x20 == 0) goto B6;
        Mysekai.ContentList.SiteEditFixtureLayoutCountInfo.Refresh(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.ContentList.ContentListSelector.UpdateCellDataListAll);

    B6:
        UnresolvedCall();
    }

    private void CloseCustomFixtureEditor()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;

    B6:
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.RemoveScreen(/* … */);

    B11:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.GameObject.SetActive);

    B13:
        UnresolvedCall();
    }

    public void Dispose()
    {
        return;
    }

    public void DrawMultiSelectArea(GridPosition start, GridPosition end, bool animation)
    {
        // Generated implementations: 2, 112 bytes total.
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        // cmp w10, w11
        // cmp w8, w9
        CallConstructor<Mysekai.GridPosition>(/* … */);
        CallConstructor<Mysekai.GridPosition>(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToFieldPosition(/* … */);
        Mysekai.FieldPosition.ToVector3(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToFieldPosition(/* … */);
        Mysekai.FieldPosition.ToVector3(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B26;
        ScreenManager.GetUICamera(/* … */);
        if (x22 == 0) goto B26;
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(/* … */);
        if (x0 == 0) goto B26;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B26;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        UnresolvedCall();

    B18:
        if (w20 == 0) goto B22;
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        DG.Tweening.DOTween.To(/* … */);
        UnresolvedCall();
        DG.Tweening.TweenExtensions.Play<object>(/* … */);
        goto B25;

    B22:
        if (x0 == 0) goto B26;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B26;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);

    B25:
        return;

    B26:
        UnresolvedCall();
    }

    private ContentListType[] GetContentListType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B26;
        // cmp w10, #3
        if (ArmCondition.HS) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B26;
        if (w8 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B27;
        return Result();

    B8:
        if (w9 != 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LS) goto B27;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B27;
        return Result();

    B13:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B26;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B16:
        if (w8 == 0) goto B24;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
    }

    private ValueTuple<int, int> GetSelectedCellData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B127;
        _ = Mysekai.ContentList.ContentListSelector.SelectTagGroupType;
        // cmp w0, #2
        if (ArmCondition.GT) goto B93;
        // cmp w8, #2
        if (ArmCondition.HS) goto B104;
        if (x0 == 0) goto B127;
        _ = Mysekai.EditTargetIcon.FixtureId;
        if (x0 == 0) goto B127;
        _ = Mysekai.EditTargetIcon.TextureId;
        goto B79;

    B93:
        // cmp w0, #0x13
        if (ArmCondition.EQ) goto B29;
        // cmp w0, #4
        if (ArmCondition.EQ) goto B105;
        // cmp w0, #3
        if (ArmCondition.NE) goto B28;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B127;
        Mysekai.Site.SiteManager.GetCurrentSite(/* … */);
        if (x0 == 0) goto B44;
        if (x9 == 0) goto B102;

    B100:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B114;
        if (ArmCondition.NE) goto B100;

    B102:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B42;
        goto B44;

    B104:
        if (w0 != 0) goto B28;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B127;
        Mysekai.FixtureManager.GetHomeFixture(/* … */);
        if (x0 == 0) goto B37;
        _ = Mysekai.FixtureController.FixtureId;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B38;
        goto B127;

    B29:
        if (x8 == 0) goto B127;
        if ((w9 & (1UL << 0)) != 0) goto B113;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B34;
        goto B35;

    B28:
        goto B36;

    B105:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B127;
        Mysekai.Site.SiteManager.GetCurrentSite(/* … */);
        if (x0 == 0) goto B61;
        if (x9 == 0) goto B111;

    B109:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B118;
        if (ArmCondition.NE) goto B109;

    B111:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B59;
        goto B61;

    B113:
        if ((w9 & (1UL << 0)) != 0) goto B35;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();

    B36:
        goto B79;

    B37:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B127;

    B38:
        Mysekai.FixtureManager.GetHomeFixture(/* … */);
        if (x0 == 0) goto B40;
        _ = Mysekai.FixtureController.ColorId;

    B40:
        goto B79;

    B114:
        CallIndirect(x9);
        if (x0 == 0) goto B44;

    B42:
        _ = Mysekai.MysekaiSiteModel.SurfaceAppearanceFloorData;
        if (x0 == 0) goto B44;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B45;

    B44:

    B45:
        if ((w9 & (1UL << 0)) != 0) goto B115;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B49;
        goto B50;

    B115:
        if ((w9 & (1UL << 0)) != 0) goto B50;

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        UnresolvedCall();
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B127;
        Mysekai.Site.SiteManager.GetCurrentSite(/* … */);
        // cmp x0, #0
        if (x0 == 0) goto B75;
        if (x9 == 0) goto B117;

    B54:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B124;
        if (ArmCondition.NE) goto B54;

    B117:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B81;
        goto B87;

    B118:
        CallIndirect(x9);
        if (x0 == 0) goto B61;

    B59:
        _ = Mysekai.MysekaiSiteModel.SurfaceAppearanceWallData;
        if (x0 == 0) goto B61;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B62;

    B61:

    B62:
        if ((w9 & (1UL << 0)) != 0) goto B119;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B66;
        goto B67;

    B119:
        if ((w9 & (1UL << 0)) != 0) goto B67;

    B66:
        UnresolvedCall();

    B67:
        UnresolvedCall();
        UnresolvedCall();
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B127;
        Mysekai.Site.SiteManager.GetCurrentSite(/* … */);
        // cmp x0, #0
        if (x0 == 0) goto B75;
        if (x9 == 0) goto B121;

    B71:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B125;
        if (ArmCondition.NE) goto B71;

    B121:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B84;
        goto B87;

    B75:
        if ((w9 & (1UL << 0)) == 0) goto B126;

    B122:
        if ((w9 & (1UL << 0)) != 0) goto B78;
        goto B90;

    B124:
        CallIndirect(x9);
        if (x0 == 0) goto B87;

    B81:
        _ = Mysekai.MysekaiSiteModel.SurfaceAppearanceFloorData;
        if (x0 != 0) goto B85;
        goto B87;

    B125:
        CallIndirect(x9);
        if (x0 == 0) goto B87;

    B84:
        _ = Mysekai.MysekaiSiteModel.SurfaceAppearanceWallData;
        if (x0 == 0) goto B87;

    B85:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if ((w9 & (1UL << 0)) == 0) goto B126;
        goto B122;

    B87:
        if ((w9 & (1UL << 0)) != 0) goto B122;

    B126:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B78;

    B90:
        UnresolvedCall();

    B78:
        UnresolvedCall();
        UnresolvedCall();

    B79:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B127:
        UnresolvedCall();
    }

    public void HideLongTouchGauge()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.LongTouchGauge.Hide);

    B5:
        UnresolvedCall();
    }

    public void InitializeMultiSelectArea()
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B5:
        UnresolvedCall();
    }

    private void InitializeSelectContent()
    {
        // Generated implementations: 1, 440 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        Mysekai.ScreenLayerSiteEditMode.GetSelectedCellData(/* … */);
        if (x0 == 0) goto B13;
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B14;
        CallIndirect(x9);

    B10:
        return;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        goto B27;

    B13:
        UnresolvedCall();
        goto B27;

    B14:
        UnresolvedCall();
        goto B27;
        goto B21;
        goto B21;
        goto B21;
        goto B21;
        goto B21;
        goto B21;

    B21:
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        TailCall(CP.LogUtility.LogException);

    B26:
        UnresolvedCall();
        UnresolvedCall();

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask MoveToPresetProcessAsync()
    {
        // Async MoveNext: 1044 bytes, 54 blocks, 19 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.EventDispatcher.Publish x1
        // Async call: Sekai.Mysekai.LayoutEditEventData..ctor x1
        // Async call: Sekai.Mysekai.RequestSaveLayoutEventData..ctor x1
        // Async call: Sekai.Mysekai.SiteLayoutEditor.SaveLayoutAsync x1
        // Async call: Sekai.ScreenManager.CloseDialogs x1
        // Async call: Sekai.ScreenManager.PushUIScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Generated implementations: 2, 1056 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void MoveToPresetWithValidation(bool shouldValidateCutsceneArea = true)
    {
        // Generated implementations: 2, 180 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        Mysekai.SiteLayoutEditor.CheckSaveLayout(/* … */);
        // cmp w0, #3
        if (ArmCondition.EQ) goto B9;
        if (w0 != 0) goto B11;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B13;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B9:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B13;
        TailCall(Sekai.Mysekai.SiteLayoutEditor.ShowCutsceneAreaConfirmDialog);

    B11:
        if (x0 == 0) goto B13;
        TailCall(Sekai.Mysekai.SiteLayoutEditor.ShowErrorGoToHomeDialog);

    B13:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArgBase)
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

    B2:
        Mysekai.MysekaiFixtureFilteredData.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;
        Mysekai.LongTouchGauge.Setup(/* … */);
        if (x0 == 0) goto B11;
        Mysekai.LongTouchGauge.Hide(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B11;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B11;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B11;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B11;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B11;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B11;
        Mysekai.EventDispatcher.Register(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B11:
        UnresolvedCall();
    }

    private void OnChangedFixtureFilterSetting(MysekaiEventDataBase eventDataBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B5;

    B4:
        return;

    B5:
        TailCall(Sekai.Mysekai.ScreenLayerSiteEditMode.ApplyFixtureFilter);
    }

    private void OnClickCancelButton()
    {
        if (x0 == 0) goto B2;
        Mysekai.SiteLayoutEditor.OnClickCancelButton(/* … */);

    B2:
        if (x0 == 0) goto B5;
        _ = Mysekai.ExpansionContentListSelector.ContentListType;
        if (x19 == 0) goto B5;
        TailCall(Sekai.Mysekai.ContentList.SiteEditFixtureLayoutCountInfo.Refresh);

    B5:
        UnresolvedCall();
    }

    private void OnClickDecideButton()
    {
        // Generated implementations: 1, 184 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 == 0) goto B6;

    B2:
        if (x21 == 0) goto B7;

    B3:
        if (x20 != 0) goto B10;
        goto B17;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B17;

    B10:
        Mysekai.MysekaiMultiplayPlayerController.ShowDisableSiteEditModeDialogIfNeeded(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        return;

    B12:
        if (x0 == 0) goto B14;
        Mysekai.SiteLayoutEditor.OnClickDecideButton(/* … */);

    B14:
        if (x0 == 0) goto B17;
        _ = Mysekai.ExpansionContentListSelector.ContentListType;
        if (x19 == 0) goto B17;
        TailCall(Sekai.Mysekai.ContentList.SiteEditFixtureLayoutCountInfo.Refresh);

    B17:
        UnresolvedCall();
    }

    private void OnClickFixtureSelectCell(FixtureSelectorEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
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
        // Generated implementations: 1, 28 bytes total.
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

    B2:
        if (x0 == 0) goto B33;
        Mysekai.SiteLayoutEditor.Finish(/* … */);

    B33:
        Mysekai.MysekaiFixtureFilteredData.SaveToStorage(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        // cmp w8, #1
        if (ArmCondition.NE) goto B36;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        if (w8 == 0) goto B13;
        if (x21 == 0) goto B14;

    B11:
        if (x20 != 0) goto B17;
        goto B32;

    B13:
        UnresolvedCall();
        if (x21 != 0) goto B11;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B32;

    B17:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);

    B36:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B32;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B32;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B32;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B32;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B32;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B32;
        Mysekai.EventDispatcher.Remove(/* … */);
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B32;
        UnresolvedCall();
        Mysekai.ScreenLayerSiteEditMode.ShowAllFixture(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B32;
        if (x20 == 0) goto B32;
        Mysekai.FixtureManager.HideAllTransparentBlock(/* … */);
        if (x0 == 0) goto B32;
        Mysekai.ContentList.ContentListSelector.Dispose(/* … */);
        if (x0 == 0) goto B32;
        Mysekai.EditTargetIcon.Hide(/* … */);
        TailCall(Sekai.Mysekai.ScreenLayerSiteEditMode.TutorialNavigationSetup);

    B32:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        // Generated implementations: 1, 184 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        if (x0 == 0) goto B31;
        Mysekai.PlayerAvatarPresenter.ChangeState(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        Mysekai.GameStateManager.ChangeState(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        Mysekai.MysekaiMultiplayPlayerController.HidePlayerInfo(/* … */);

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B31;
        if (x9 == 0) goto B35;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B35:
        UnresolvedCall();
        goto B36;

    B18:

    B36:
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B31;
        if (x20 == 0) goto B31;
        Mysekai.FixtureManager.ShowTransparentBlock(/* … */);
        Mysekai.ScreenLayerSiteEditMode.SetupFixtureSelector(/* … */);
        Mysekai.ScreenLayerSiteEditMode.SetupMissionTargetForUpperTab(/* … */);
        Mysekai.ScreenLayerSiteEditMode.SetupHeadUpDisplay(/* … */);
        Mysekai.ScreenLayerSiteEditMode.SwitchViewEditMode(/* … */);
        Mysekai.ScreenLayerSiteEditMode.SwitchListInnerBottomInfo(/* … */);
        Mysekai.ScreenLayerSiteEditMode.SetupShowFixtureToggle(/* … */);
        Mysekai.ScreenLayerSiteEditMode.SetupSwitchGroundEditModeToggle(/* … */);
        if (x0 == 0) goto B31;
        _ = Mysekai.ExpansionContentListSelector.ContentListType;
        if (x20 == 0) goto B31;
        Mysekai.ContentList.SiteEditFixtureLayoutCountInfo.Refresh(/* … */);
        Mysekai.SiteEnvironmentUtility.GetFixedHomesitePhenomenaId(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        Mysekai.ScreenLayerSiteEditMode.UpdateSiteEnvironmentInfo(/* … */);
        Mysekai.ScreenLayerSiteEditMode.InitializeSelectContent(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 == 0) goto B27;
        if (x20 == 0) goto B28;

    B25:
        if (x19 == 0) goto B31;

    B26:
        Mysekai.MysekaiMultiplayPlayerController.ShowDisableSiteEditModeDialogIfNeeded(/* … */);
        Mysekai.ScreenLayerSiteEditMode.TutorialNavigationSetup(/* … */);
        return;

    B27:
        UnresolvedCall();
        if (x20 != 0) goto B25;

    B28:
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B26;

    B31:
        UnresolvedCall();
    }

    private void OnMoveToPreset()
    {
        // Generated implementations: 1, 184 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 == 0) goto B7;

    B2:
        if (x21 == 0) goto B8;

    B3:
        if (x20 == 0) goto B11;

    B4:
        Mysekai.MysekaiMultiplayPlayerController.ShowDisableSiteEditModeDialogIfNeeded(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        return;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B3;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x20 != 0) goto B4;

    B11:
        UnresolvedCall();

    B12:
        TailCall(Sekai.Mysekai.ScreenLayerSiteEditMode.MoveToPresetWithValidation);
    }

    private void OnReceiveChangeSiteEditStateEvent(MysekaiEventDataBase eventDataBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        if (x0 == 0) goto B15;
        // cmp w8, #4
        Mysekai.SiteEdit.SiteEditView.SetEnableChangeLookButton(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B11;
        // cmp w8, #2
        if (ArmCondition.NE) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        TailCall(Sekai.Mysekai.MysekaiFenceDrawManager.Show);

    B11:
        if (x8 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        TailCall(Sekai.Mysekai.MysekaiFenceDrawManager.Hide);

    B15:
        UnresolvedCall();
    }

    private void OnReceiveChangeSiteEnvironmentEvent(MysekaiEventDataBase database)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        TailCall(Sekai.Mysekai.ScreenLayerSiteEditMode.UpdateSiteEnvironmentInfo);
    }

    private void OnReceiveEditActionSelectorEventData(MysekaiEventDataBase eventDataBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B16;

    B5:
        return;

    B16:
        // cmp w8, #1
        if (ArmCondition.GT) goto B19;
        if (w8 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if (x0 == 0) goto B14;
        TailCall(Sekai.Mysekai.ExpansionContentListSelector.HideSelector);

    B19:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B10;
        // cmp w8, #3
        if (ArmCondition.NE) goto B15;
        if (x0 == 0) goto B14;
        TailCall(Sekai.Mysekai.ExpansionContentListSelector.ShowMaxSelector);

    B10:
        if (x0 == 0) goto B14;
        TailCall(Sekai.Mysekai.ExpansionContentListSelector.ShowSelector);

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnReceiveFixtureSelectorEvent(ContentListBase contentListBase, object obj, int selectIndex)
    {
        // Generated implementations: 1, 184 bytes total.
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

    B2:
        if (x0 == 0) goto B36;
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B34;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B34;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 == 0) goto B11;
        if (x22 == 0) goto B12;

    B9:
        if (x21 != 0) goto B15;
        goto B36;

    B11:
        UnresolvedCall();
        if (x22 != 0) goto B9;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B36;

    B15:
        Mysekai.MysekaiMultiplayPlayerController.ShowDisableSiteEditModeDialogIfNeeded(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B34;
        if (x19 == 0) goto B34;
        // cmp w11, w10
        if (ArmCondition.LO) goto B33;
        // cmp x10, x9
        if (ArmCondition.NE) goto B33;
        if (x8 == 0) goto B36;
        // cmp w10, #2
        if (ArmCondition.LO) goto B32;
        if (w9 != 0) goto B31;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        Mysekai.MysekaiFixtureUtility.IsHomeFixture(/* … */);
        if (w0 == 0) goto B30;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        Mysekai.FixtureManager.GetHomeFixture(/* … */);
        if (x0 == 0) goto B36;
        _ = Mysekai.FixtureController.FixtureId;
        if (x8 == 0) goto B36;
        Mysekai.ScreenLayerSiteEditMode.CheckReplaceFixture(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        goto B34;

    B30:
        if (x8 == 0) goto B36;

    B31:
        Mysekai.ScreenLayerSiteEditMode.CheckPutLimit(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B34;

    B32:
        UnresolvedCall();
        CallConstructor<Mysekai.FixtureSelectorEventData>(/* … */);
        Mysekai.ScreenLayerSiteEditMode.OnClickFixtureSelectCell(/* … */);
        Mysekai.ScreenLayerSiteEditMode.SetupGroundEditTargetIcon(/* … */);

    B33:
        // cmp x8, x9
        if (ArmCondition.EQ) goto B35;

    B34:
        return;

    B35:
        TailCall(Sekai.Mysekai.ScreenLayerSiteEditMode.OpenMysekaiCustomFixtureEditor);

    B36:
        UnresolvedCall();
    }

    private void OnReceiveSaveLayout()
    {
        if (x8 == 0) goto B6;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B4;
        if (x0 == 0) goto B6;
        Mysekai.SiteLayoutEditor.ShowAllFixture(/* … */);

    B4:
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.SiteLayoutEditor.SaveLayoutWithValidation);

    B6:
        UnresolvedCall();
    }

    private void OnReceiveUpdateSequentialFixtureMarker(MysekaiEventDataBase eventDataBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        if (w9 == 0) goto B10;
        if (w8 == 0) goto B13;
        if (x0 == 0) goto B21;
        goto B25;

    B10:
        if (w8 == 0) goto B17;
        if (x0 == 0) goto B21;
        goto B27;

    B13:
        if (x0 == 0) goto B21;

    B25:
        CallIndirect(x9);
        if (x0 != 0) goto B20;
        goto B21;

    B17:
        if (x0 == 0) goto B21;

    B27:
        CallIndirect(x9);
        if (x0 == 0) goto B21;

    B20:
        TailJumpIndirect(x2);

    B21:
        UnresolvedCall();
    }

    private void OnRemoveFixture()
    {
        // Generated implementations: 1, 184 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 == 0) goto B6;

    B2:
        if (x21 == 0) goto B7;

    B3:
        if (x20 != 0) goto B10;
        goto B17;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B17;

    B10:
        Mysekai.MysekaiMultiplayPlayerController.ShowDisableSiteEditModeDialogIfNeeded(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        return;

    B12:
        if (x0 == 0) goto B14;
        Mysekai.SiteLayoutEditor.RemoveFixture(/* … */);

    B14:
        if (x0 == 0) goto B17;
        _ = Mysekai.ExpansionContentListSelector.ContentListType;
        if (x19 == 0) goto B17;
        TailCall(Sekai.Mysekai.ContentList.SiteEditFixtureLayoutCountInfo.Refresh);

    B17:
        UnresolvedCall();
    }

    private void OnRemoveFixtureAll()
    {
        // Generated implementations: 1, 184 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 == 0) goto B6;

    B2:
        if (x21 == 0) goto B7;

    B3:
        if (x20 != 0) goto B10;
        goto B16;

    B5:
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B16;

    B10:
        Mysekai.MysekaiMultiplayPlayerController.ShowDisableSiteEditModeDialogIfNeeded(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B16;
        ScreenManager.Show2ButtonDialog<object>(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B4:
        UnresolvedCall();
    }

    private void OnSearch()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Mysekai.MysekaiFixtureTagUtility.ShowMysekaiFixtureSearchDialog);
    }

    private void OnSelectContentType(int index)
    {
        // Generated implementations: 1, 140 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        if (w8 == 0) goto B7;
        if (x21 == 0) goto B8;

    B5:
        if (x20 != 0) goto B19;
        goto B18;

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B5;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B18;

    B19:
        CallIndirect(x9);
        Mysekai.ScreenLayerSiteEditMode.SetupGroundEditTargetIcon(/* … */);
        Mysekai.ScreenLayerSiteEditMode.SwitchViewEditMode(/* … */);
        Mysekai.ScreenLayerSiteEditMode.SwitchListInnerBottomInfo(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if ((w8 & (1UL << 0)) == 0) goto B15;
        return;

    B15:
        if (x0 == 0) goto B18;
        UIPartsToggleBase.ToggleOn(/* … */);
        if (x0 == 0) goto B18;
        TailCall(Sekai.UIPartsToggleBase.ToggleOff);

    B18:
        UnresolvedCall();
    }

    private void OnSelectGenre(FixtureContentListGenreData genreData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B66;
        if (x20 == 0) goto B66;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);
        if (x0 == 0) goto B58;
        goto B13;

    B12:
        if (x21 == 0) goto B58;

    B13:
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B45;
        if (x21 == 0) goto B60;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B59;
        MasterDataManager.GetMysekaiFixtureMainGenre(/* … */);
        if (x0 == 0) goto B12;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B93;
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.ChangeSiteEditStateEventData>(/* … */);
        if (x21 == 0) goto B62;
        Mysekai.EventDispatcher.Publish(/* … */);
        Mysekai.ScreenLayerSiteEditMode.SetupGroundEditTargetIcon(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B92;
        UnresolvedCall();

    B92:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        if (x0 == 0) goto B64;
        UIPartsToggleBase.ToggleOff(/* … */);
        goto B12;

    B93:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.ChangeSiteEditStateEventData>(/* … */);
        if (x21 == 0) goto B61;
        Mysekai.EventDispatcher.Publish(/* … */);
        Mysekai.ScreenLayerSiteEditMode.SetupGroundEditTargetIcon(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B96;
        UnresolvedCall();

    B96:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        if (x0 == 0) goto B63;
        UIPartsToggleBase.ToggleOff(/* … */);
        goto B12;

    B45:
        if (x21 == 0) goto B53;

    B46:
        if (x9 == 0) goto B50;

    B48:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B51;
        if (ArmCondition.NE) goto B48;

    B50:
        UnresolvedCall();
        goto B52;

    B51:

    B52:
        CallIndirect(x8);

    B53:
        if (x20 != 0) goto B67;
        // cmp w22, #6
        if (ArmCondition.EQ) goto B56;
        if (w22 != 0) goto B57;

    B56:
        Mysekai.ScreenLayerSiteEditMode.SwitchViewEditMode(/* … */);
        Mysekai.ScreenLayerSiteEditMode.InitializeSelectContent(/* … */);

    B57:
        return;

    B58:
        UnresolvedCall();
        goto B65;

    B59:
        UnresolvedCall();
        goto B65;

    B60:
        UnresolvedCall();
        goto B65;

    B61:
        UnresolvedCall();
        goto B65;

    B62:
        UnresolvedCall();
        goto B65;

    B63:
        UnresolvedCall();
        goto B65;

    B64:
        UnresolvedCall();

    B65:

    B66:
        UnresolvedCall();

    B67:
        UnresolvedCall();
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;

    B97:
        // cmp w1, #1
        if (ArmCondition.NE) goto B99;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B46;
        goto B53;

    B99:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnSelectedCustomFixture(FixtureSelectorEventData eventData)
    {
        Mysekai.ScreenLayerSiteEditMode.CloseCustomFixtureEditor(/* … */);
        if (x19 == 0) goto B4;
        _ = Mysekai.FixtureSelectorEventData.FixtureId;
        Mysekai.ScreenLayerSiteEditMode.CheckPutLimit(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B3;
        return;

    B3:
        TailCall(Sekai.Mysekai.ScreenLayerSiteEditMode.OnClickFixtureSelectCell);

    B4:
        UnresolvedCall();
    }

    private void OnSwitchEditModeToggleOff()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.ChangeSubEditTypeEventData>(/* … */);
        if (x21 == 0) goto B4;
        Mysekai.EventDispatcher.Publish(/* … */);
        Mysekai.ScreenLayerSiteEditMode.SetupGroundEditTargetIcon(/* … */);
        TailCall(Sekai.Mysekai.ScreenLayerSiteEditMode.InitializeSelectContent);

    B4:
        UnresolvedCall();
    }

    private void OnSwitchEditModeToggleOn()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.ChangeSubEditTypeEventData>(/* … */);
        if (x21 == 0) goto B4;
        Mysekai.EventDispatcher.Publish(/* … */);
        Mysekai.ScreenLayerSiteEditMode.SetupGroundEditTargetIcon(/* … */);
        TailCall(Sekai.Mysekai.ScreenLayerSiteEditMode.InitializeSelectContent);

    B4:
        UnresolvedCall();
    }

    private void OnUpdateFixtureCount(MysekaiEventDataBase data)
    {
        TailCall(Sekai.Mysekai.ScreenLayerSiteEditMode.SetupMissionTargetForUpperTab);
    }

    public override void OnWillExit()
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

    B2:
        if (x0 == 0) goto B33;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B5;
        UIPartsToggleBase.ToggleOn(/* … */);

    B5:
        ScreenLayer.ScreenWillExitDone(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        if (x0 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B39:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B32;
        Mysekai.FixtureController.Dispose(/* … */);
        goto B8;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        UnresolvedCall();

    B19:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        Mysekai.FixtureManager.ClearCachedFixtureData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        Mysekai.GameStateManager.ChangeState(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        if (x0 == 0) goto B33;
        Mysekai.PlayerAvatarPresenter.ChangeState(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B33;
        if (x9 == 0) goto B42;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B27;

    B42:
        UnresolvedCall();
        goto B43;

    B30:

    B43:
        CallIndirect(x9);
        return;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        goto B35;
        goto B35;

    B35:
        // cmp w1, #1
        if (ArmCondition.NE) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OpenMysekaiCustomFixtureEditor(CustomFixtureOrnamentData customFixtureOrnamentData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiCustomFixtureEditorBootData>(/* … */);
        TailCall(Sekai.Mysekai.ScreenLayerSiteEditMode.OpenMysekaiCustomFixtureEditor);
    }

    private void OpenMysekaiCustomFixtureEditor(MysekaiCustomFixtureEditorBootData bootData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;

    B6:
        ScreenManager.IsActiveScreen(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.AddScreen(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.GameObject.SetActive);

    B13:
        UnresolvedCall();
    }

    private void RefreshLayoutedCountView()
    {
        if (x0 == 0) goto B3;
        _ = Mysekai.ExpansionContentListSelector.ContentListType;
        if (x19 == 0) goto B3;
        TailCall(Sekai.Mysekai.ContentList.SiteEditFixtureLayoutCountInfo.Refresh);

    B3:
        UnresolvedCall();
    }

    public void RefreshWithPlanning(ContentListType contentListType, int fixtureId, int colorId, int planningCount)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.ContentList.SiteEditFixtureLayoutCountInfo.RefreshWithPlanning);

    B5:
        UnresolvedCall();
    }

    private UniTask SelectFixtureProcessAsync(FixtureSelectorEventData eventData)
    {
        // Async MoveNext: 1624 bytes, 105 blocks, 45 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.Mysekai.ContentList.SiteEditFixtureLayoutCountInfo.Refresh x1
        // Async call: Sekai.Mysekai.ExpansionContentListSelector.get_ContentListType x1
        // Async call: Sekai.Mysekai.SiteLayoutEditor.OnClickFixtureSelectCell x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Generated implementations: 2, 1636 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SetSiteLayoutEditor(SiteLayoutEditor siteLayoutEditor)
    {
        TailCall(Unresolved);
    }

    private void SetupFixtureSelector()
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.ScreenLayerSiteEditMode.GetContentListType(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B9;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B9;
        CallIndirect(x9);
        if (x0 == 0) goto B9;
        Mysekai.ContentList.ContentListSelector.SetTabClickSe(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B9;
        TailCall(Sekai.Mysekai.SiteEdit.SiteEditView.Setup);

    B9:
        UnresolvedCall();
    }

    private void SetupGroundEditTargetIcon(UIPartsFixtureThumbnail.FixtureThumbnailData thumbnailData)
    {
        // Generated implementations: 1, 188 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B15;
        _ = Mysekai.ExpansionContentListSelector.ContentListType;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B8;
        if (x0 == 0) goto B15;
        _ = Mysekai.ExpansionContentListSelector.ContentListType;
        // cmp w0, #1
        if (ArmCondition.NE) goto B13;

    B8:
        if (x0 == 0) goto B15;
        Mysekai.EditTargetIcon.Show(/* … */);
        if (x0 == 0) goto B15;
        Mysekai.EditTargetIcon.ChangeTargetIcon(/* … */);
        if (x0 == 0) goto B15;
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B15;
        TailJumpIndirect(x4);

    B13:
        if (x0 == 0) goto B15;
        TailCall(Sekai.Mysekai.EditTargetIcon.Hide);

    B15:
        UnresolvedCall();
    }

    private void SetupHeadUpDisplay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B8;
        Mysekai.FixtureEditHeadUpDisplay.Initialize(/* … */);
        if (x0 == 0) goto B8;
        Mysekai.PlacedCountHeadUpDisplay.Initialize(/* … */);
        if (x0 == 0) goto B8;
        Mysekai.SequentialFixtureMarker.Initialize(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.SequentialFixtureMarker.Initialize);

    B8:
        UnresolvedCall();
    }

    private void SetupMissionTargetForUpperTab()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B21;
        Mysekai.Site.SiteManager.GetCurrentSiteId(/* … */);
        if (x22 == 0) goto B21;
        goto B7;

    B23:
        Mysekai.MysekaiMissionRequireData.IsPutGround(/* … */);

    B5:
        Mysekai.ExpansionContentListSelector.SetMissionTarget(/* … */);

    B6:
        if (x22 == 0) goto B21;

    B7:
        if (x8 == 0) goto B21;
        // cmp x21, x9
        if (ArmCondition.GE) goto B20;
        // cmp w8, #2
        if (ArmCondition.GT) goto B30;
        if (w8 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        if (x0 != 0) goto B23;
        goto B21;

    B30:
        // cmp w8, #3
        if (ArmCondition.EQ) goto B11;
        // cmp w8, #4
        if (ArmCondition.NE) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        if (x0 == 0) goto B21;
        Mysekai.MysekaiMissionRequireData.IsPutWall(/* … */);
        goto B5;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        if (x0 == 0) goto B21;
        Mysekai.MysekaiMissionRequireData.IsPutFloor(/* … */);
        goto B5;

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    public PlacedCountHeadUpDisplay SetupPlacedCountHeadUpDisplay()
    {
        if (x0 == 0) goto B2;
        CallIndirect(x9);
        return Result();

    B2:
        UnresolvedCall();
    }

    private void SetupShowFixtureToggle()
    {
        // Generated implementations: 2, 304 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B27:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;

    B5:
        if (x0 == 0) goto B24;
        TailCall(Sekai.UIPartsToggleBase.ToggleDisable);

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B29:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B5;

    B7:
        if (x0 == 0) goto B24;
        UIPartsToggleBase.ToggleOn(/* … */);
        if (w8 == 0) goto B12;
        if (x21 == 0) goto B13;

    B10:
        if (x20 != 0) goto B16;
        goto B24;

    B12:
        UnresolvedCall();
        if (x21 != 0) goto B10;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B24;

    B16:
        UnresolvedCall();
        if (w8 == 0) goto B20;
        if (x20 == 0) goto B21;

    B18:
        if (x19 == 0) goto B24;

    B19:
        TailCall(Unresolved);

    B20:
        UnresolvedCall();
        if (x20 != 0) goto B18;

    B21:
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B19;

    B24:
        UnresolvedCall();
    }

    private void SetupSwitchGroundEditModeToggle()
    {
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B14:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;

    B5:
        if (x0 == 0) goto B11;
        TailCall(Sekai.UIPartsToggleBase.ToggleDisable);

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B16:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B5;

    B7:
        if (x0 == 0) goto B11;
        UIPartsToggleBase.ToggleOff(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B11;
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
    }

    private bool ShouldShowGroundEditTargetIcon(UIPartsFixtureThumbnail.FixtureThumbnailData thumbnailData)
    {
        if (x1 == 0) goto B4;
        if (x0 == 0) goto B7;
        _ = Mysekai.ExpansionContentListSelector.ContentListType;
        // cmp w0, #2
        if (ArmCondition.NE) goto B5;
        return Result();

    B4:
        return Result();

    B5:
        if (x0 == 0) goto B7;
        _ = Mysekai.ExpansionContentListSelector.ContentListType;
        // cmp w0, #1
        return Result();

    B7:
        UnresolvedCall();
    }

    private bool ShouldShowToggle()
    {
        if (x0 == 0) goto B5;
        _ = Mysekai.ExpansionContentListSelector.ContentListType;
        // cmp w0, #2
        if (ArmCondition.NE) goto B3;
        return Result();

    B3:
        if (x0 == 0) goto B5;
        _ = Mysekai.ExpansionContentListSelector.ContentListType;
        // cmp w0, #1
        return Result();

    B5:
        UnresolvedCall();
    }

    private void ShowAllFixture()
    {
        // Generated implementations: 1, 72 bytes total.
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        Mysekai.FixtureManager.GetAllFixture(/* … */);
        if (w8 == 0) goto B70;
        if (x1 == 0) goto B71;

    B66:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B15;

    B67:
        if (x9 == 0) goto B68;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B73;
        if (ArmCondition.NE) goto B8;

    B68:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B18;
        goto B49;

    B70:
        UnresolvedCall();
        if (x1 != 0) goto B66;

    B71:
        if (w9 != 0) goto B72;
        UnresolvedCall();

    B72:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B67;

    B15:
        UnresolvedCall();

    B73:
        CallIndirect(x9);
        if (x0 == 0) goto B49;

    B18:
        goto B20;

    B19:
        if (x19 == 0) goto B49;

    B20:
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        if (x19 == 0) goto B51;
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x8);
        if (x0 == 0) goto B50;
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        Mysekai.MysekaiFixtureUtility.IsTransparentBlock(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        Mysekai.FixtureController.SetRendererActive(/* … */);
        goto B19;

    B39:
        if (x20 == 0) goto B47;

    B40:
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        goto B46;

    B45:

    B46:
        CallIndirect(x8);

    B47:
        if (x19 != 0) goto B53;
        return;

    B49:
        UnresolvedCall();
        goto B52;

    B50:
        UnresolvedCall();
        goto B52;

    B51:
        UnresolvedCall();

    B52:

    B53:
        UnresolvedCall();
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;

    B74:
        // cmp w1, #1
        if (ArmCondition.NE) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B40;
        goto B47;

    B76:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ShowLongTouchGauge(Vector2 touchPos)
    {
        if (x0 == 0) goto B3;
        Mysekai.LongTouchGauge.Show(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.LongTouchGauge.UpdatePosition);

    B3:
        UnresolvedCall();
    }

    private void SwitchListInnerBottomInfo()
    {
        if (x0 == 0) goto B5;
        _ = Mysekai.ExpansionContentListSelector.ContentListType;
        if (x20 == 0) goto B5;
        Mysekai.ContentList.SiteEditFixtureLayoutCountInfo.Refresh(/* … */);
        if (x0 == 0) goto B5;
        _ = Mysekai.ExpansionContentListSelector.ContentListType;
        // cmp w8, #0x13
        if (x0 == 0) goto B5;
        // cmp w8, #0x13
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void SwitchRectangleSprite(bool isShow)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomImage.SetActive);

    B5:
        UnresolvedCall();
    }

    private void SwitchViewEditMode()
    {
        if (x0 == 0) goto B11;
        _ = Mysekai.ExpansionContentListSelector.ContentListType;
        // cmp w0, #2
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B7;

    B4:
        if (x0 == 0) goto B11;
        _ = Mysekai.ExpansionContentListSelector.ContentListType;
        if (x0 == 0) goto B11;
        // cmp w20, #1
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w20, #1
        if (ArmCondition.NE) goto B9;

    B7:
        if (x0 == 0) goto B11;
        TailCall(Sekai.Mysekai.ContentList.SiteEditFixtureLayoutCountInfo.ChangeJointEditModeView);

    B9:
        if (x0 == 0) goto B11;
        TailCall(Sekai.Mysekai.ContentList.SiteEditFixtureLayoutCountInfo.ChangeNormalEditModeView);

    B11:
        UnresolvedCall();
    }

    private void TutorialNavigationSetup(bool isVisible)
    {
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B17:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        goto B11;

    B18:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B19:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B11:
        return;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B13:
        if (x20 == 0) goto B15;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHUD.VisibleTutorialNavigation);

    B15:
        UnresolvedCall();
    }

    public void UpdatePlanningQuantity(int quantity)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.EditTargetIcon.UpdatePlanningQuantity);

    B5:
        UnresolvedCall();
    }

    private void UpdateSiteEnvironmentInfo(Nullable<int> phenomenaId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B26:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        if (w20 != 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B24;

    B22:
        CallIndirect(x9);

    B23:
        return;

    B18:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B24;
        MasterDataManager.GetMysekaiPhenomena(/* … */);
        if (x0 == 0) goto B23;
        if (x0 == 0) goto B24;
        goto B22;

    B24:
        UnresolvedCall();
    }

    public CustomButton get_DecideButton()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public CustomButton get_SaveButton()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

}
