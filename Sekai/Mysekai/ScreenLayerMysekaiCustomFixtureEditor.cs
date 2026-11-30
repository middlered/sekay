// Sekai.Mysekai.ScreenLayerMysekaiCustomFixtureEditor
namespace Sekai.Mysekai;

class ScreenLayerMysekaiCustomFixtureEditor
{
    public ScreenLayerMysekaiCustomFixtureEditor()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private ScreenLayerMysekaiCustomFixtureEditor.CustomFixtureData CreateCustomFixtureData(MasterMysekaiFixture masterMysekaiFixture)
    {
        // Generated implementations: 1, 56 bytes total.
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

    B2:
        if (x19 == 0) goto B52;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B51;
        if (x8 == 0) goto B55;
        // cmp w8, w9
        if (ArmCondition.NE) goto B51;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        UserDataManager.GetUserMysekaiFixture(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B11;
        if (x0 != 0) goto B12;
        goto B55;

    B11:
        if (x0 == 0) goto B55;

    B12:
        Mysekai.FixtureSiteLayoutedManager.GetFixturePlaceableCount(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        MasterDataManager.GetMasterCustomFixtureList(/* … */);
        if (x0 == 0) goto B55;
        // cmp w8, #1
        if (ArmCondition.LT) goto B51;
        goto B17;

    B16:
        // cmp x27, x8
        if (ArmCondition.GE) goto B51;

    B17:
        if (x8 == 0) goto B55;
        // cmp w8, #0x1c
        if (ArmCondition.LE) goto B25;
        // cmp w8, #0x20
        if (ArmCondition.EQ) goto B35;
        // cmp w8, #0x2c
        if (ArmCondition.EQ) goto B38;
        // cmp w8, #0x2f
        if (ArmCondition.NE) goto B51;
        if (x28 == 0) goto B55;
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        goto B46;

    B25:
        // cmp w8, #0x10
        if (ArmCondition.EQ) goto B41;
        // cmp w8, #0x18
        if (ArmCondition.EQ) goto B44;
        // cmp w8, #0x1c
        if (ArmCondition.NE) goto B51;
        if (x28 == 0) goto B55;
        if (w8 != 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        _ = MasterDataManager.CustomProfileResourcesTable;
        if (x0 == 0) goto B55;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B55;
        _ = CustomProfile.MasterResource.CustomProfileResourceCollectionType;
        // cmp w24, w0
        if (ArmCondition.NE) goto B16;
        goto B46;

    B35:
        if (x28 == 0) goto B55;
        // cmp w8, #4
        if (ArmCondition.NE) goto B16;
        goto B46;

    B38:
        if (x28 == 0) goto B55;
        // cmp w8, #5
        if (ArmCondition.NE) goto B16;
        goto B46;

    B41:
        if (x28 == 0) goto B55;
        // cmp w8, #3
        if (ArmCondition.NE) goto B16;
        goto B46;

    B44:
        if (x28 == 0) goto B55;
        // cmp w8, #2
        if (ArmCondition.NE) goto B16;

    B46:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B55;
        Mysekai.Site.SiteManager.GetCurrentSiteId(/* … */);
        if (x20 == 0) goto B55;
        Mysekai.MysekaiMissionRequireData.IsMissionPutFixture(/* … */);
        // cmp w22, #0
        if (x21 == 0) goto B53;
        goto B54;

    B51:

    B52:
        return Result();

    B53:

    B54:
        UnresolvedCall();
        CallConstructor<Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        goto B52;

    B55:
        UnresolvedCall();
    }

    private IEnumerable<ScreenLayerMysekaiCustomFixtureEditor.CustomFixtureData> CreateCustomFixtureDataList()
    {
        // Generated implementations: 3, 224 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B58;
        MasterDataManager.GetMasterFixtures(/* … */);
        if (w8 == 0) goto B7;
        if (x22 == 0) goto B8;

    B5:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B11;
        goto B58;

    B7:
        UnresolvedCall();
        if (x22 != 0) goto B5;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B58;

    B11:
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        if (x0 == 0) goto B69;
        goto B20;

    B19:
        if (x21 == 0) goto B69;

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
        if ((w0 & (1UL << 0)) == 0) goto B37;
        if (x21 == 0) goto B70;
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
        Mysekai.ScreenLayerMysekaiCustomFixtureEditor.CreateCustomFixtureData(/* … */);
        if (x1 == 0) goto B19;
        if (x19 == 0) goto B71;
        UnresolvedCall();
        goto B19;

    B37:
        if (x22 == 0) goto B45;

    B38:
        if (x9 == 0) goto B42;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B40;

    B42:
        UnresolvedCall();
        goto B44;

    B43:

    B44:
        CallIndirect(x8);

    B45:
        if (x21 != 0) goto B73;
        // cmp w23, #5
        if (ArmCondition.EQ) goto B48;
        if (w23 != 0) goto B54;

    B48:
        if (w8 == 0) goto B55;
        // cmp w8, #1
        if (ArmCondition.NE) goto B54;
        if (w8 == 0) goto B59;
        if (x20 == 0) goto B60;

    B52:
        if (x19 == 0) goto B58;

    B53:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);

    B54:
        return Result();

    B55:
        if (w8 == 0) goto B64;
        if (x20 == 0) goto B65;

    B57:
        if (x19 != 0) goto B53;

    B58:
        UnresolvedCall();

    B59:
        UnresolvedCall();
        if (x20 != 0) goto B52;

    B60:
        if (w9 != 0) goto B62;
        UnresolvedCall();

    B62:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B53;
        goto B58;

    B64:
        UnresolvedCall();
        if (x20 != 0) goto B57;

    B65:
        if (w9 != 0) goto B67;
        UnresolvedCall();

    B67:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B53;
        goto B58;

    B69:
        UnresolvedCall();
        goto B72;

    B70:
        UnresolvedCall();
        goto B72;

    B71:
        UnresolvedCall();

    B72:

    B73:
        UnresolvedCall();
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;

    B79:
        // cmp w1, #1
        if (ArmCondition.NE) goto B83;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B38;
        goto B45;

    B83:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool IsAllowedToSetup()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        // cmp w8, #0
        return Result();

    B3:
        UnresolvedCall();
    }

    private UniTask LoadAssetBundleAsync()
    {
        // Async MoveNext: 1156 bytes, 57 blocks, 19 conditional branches.
        // Async call: Sekai.AssetBundleNames.GetMysekaiCategoryIconName x1
        // Async call: Sekai.AssetBundleUtility.LoadOrDownloadAsset_Old<object> x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: System.ArgumentNullException..ctor x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.UI.RawImage.set_texture x1
        // Generated implementations: 2, 1168 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        // cmp x9, x8
        // cmp x9, x8
        goto B5;

    B4:

    B5:
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer.OnBoot);
    }

    private void OnChangeSortOrderBy(SortOrderBy sortOrder)
    {
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiCustomFixtureEditor.RefreshCustomFixtureDataList);
    }

    private void OnClose()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        return;
    }

    private void OnCreateCell(ListViewItem item, int listIndex)
    {
        // Generated implementations: 1, 80 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();
        if (x22 == 0) goto B10;
        // cmp w10, w8
        if (ArmCondition.LO) goto B16;
        // cmp x10, x1
        if (ArmCondition.NE) goto B16;
        // cmp w11, w8
        if (ArmCondition.LO) goto B16;
        // cmp x8, x1
        if (ArmCondition.NE) goto B16;
        UnresolvedCall();
        if (x8 != 0) goto B11;
        goto B15;

    B10:
        UnresolvedCall();
        if (x8 == 0) goto B15;

    B11:
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B15;
        UI.FixtureSelectCell.Setup(/* … */);
        return;

    B15:
        UnresolvedCall();

    B16:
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
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.Inventory.CustomFixtureEditorPreview.Release);

    B2:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    protected override void OnScreenStart()
    {
        return;
    }

    private void OnSelectCell(ScreenLayerMysekaiCustomFixtureEditor.CustomFixtureData cellData, int index)
    {
        UnresolvedCall();
        Mysekai.ScreenLayerMysekaiCustomFixtureEditor.RefreshPreview(/* … */);
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiCustomFixtureEditor.UpdateSelectContent);
    }

    private void OnSelectFixture(FixtureSelectorEventData eventData)
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        TailJumpIndirect(x3);

    B3:
        return;
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.HideBackground(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B8:
        UnresolvedCall();
    }

    private void RefreshCustomFixtureDataList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        Mysekai.ScreenLayerMysekaiCustomFixtureEditor.CreateCustomFixtureDataList(/* … */);
        if (x20 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        UI.ListView.CreateViewItem(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B12;
        UI.CustomTextMesh.SetActive(/* … */);
        Mysekai.ScreenLayerMysekaiCustomFixtureEditor.UpdateSelectContent(/* … */);
        Mysekai.ScreenLayerMysekaiCustomFixtureEditor.RefreshPreview(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    private void RefreshPreview()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CancellationTokenSourceExtensions.SafeCreate(/* … */);
        if (x8 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        Mysekai.ScreenLayerMysekaiCustomFixtureEditor.SetDisplayLabelText(/* … */);
        if (x8 == 0) goto B25;
        // cmp w9, #0x20
        if (ArmCondition.LE) goto B12;
        // cmp w9, #0x2c
        if (ArmCondition.EQ) goto B17;
        // cmp w9, #0x2f
        if (ArmCondition.NE) goto B16;
        goto B19;

    B10:
        if (x0 == 0) goto B25;
        TailCall(Sekai.Mysekai.Inventory.CustomFixtureEditorPreview.SetupEmpty);

    B12:
        // cmp w9, #0x10
        if (ArmCondition.EQ) goto B18;
        // cmp w9, #0x20
        if (ArmCondition.NE) goto B16;
        UnresolvedCall();
        if (x8 == 0) goto B25;
        goto B20;

    B16:
        goto B19;

    B17:
        goto B19;

    B18:

    B19:

    B20:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x24 == 0) goto B25;
        // cmp w19, #0
        Mysekai.Inventory.CustomFixtureEditorPreview.Setup(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B25:
        UnresolvedCall();
    }

    private void SetDisplayLabelText(MasterMysekaiCustomFixture masterCustomFixture)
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
        if (x20 == 0) goto B5;
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B17;

    B5:
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B7:
        if (w8 == 0) goto B15;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(CP.LogUtility.LogError);

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B15:
        UnresolvedCall();
        goto B8;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        // cmp w20, #6
        WordingManager.Get(/* … */);
        if (x0 == 0) goto B21;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B21:
        UnresolvedCall();
    }

    private UniTask Setup()
    {
        // Async MoveNext: 1520 bytes, 78 blocks, 33 conditional branches.
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiCustomFixtureEditor.RefreshCustomFixtureDataList x1
        // Async call: Sekai.ScreenManager.ShowBackground x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: Sekai.UIPartsSortOrder.Setup x1
        // Async call: System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x2
        // Generated implementations: 3, 1568 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void UpdateSelectContent(int selectIndex)
    {
        // Generated implementations: 1, 168 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B5;
        TailCall(Sekai.UI.ListView.OnExcuteAllCell);

    B5:
        UnresolvedCall();
    }

}
