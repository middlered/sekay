// Sekai.Mysekai.Inventory.InventoryPreview
namespace Sekai.Mysekai.Inventory;

class InventoryPreview
{
    public InventoryPreview()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private UIPartsHashTagViewModel[] GenerateTagViewModels(MasterMysekaiFixture master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.MysekaiFixtureFilteredData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.Mysekai.MysekaiFixtureTagUtility.CreateHashTagViewModels);

    B4:
        UnresolvedCall();
    }

    private ResourceBoxDetail GetResourceBoxDetail(UserResource resource)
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B25;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterMysekaiRecycleResource(/* … */);
        if (x0 == 0) goto B30;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B28;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B28;
        if (x8 == 0) goto B25;
        if (w9 == 0) goto B26;
        if (x0 == 0) goto B28;
        return Result();

    B28:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B37;
        if ((w8 & (1UL << 0)) == 0) goto B38;

    B15:
        if (w8 == 0) goto B39;

    B16:
        if ((w8 & (1UL << 0)) == 0) goto B40;

    B17:
        if (w8 == 0) goto B41;

    B29:
        goto B36;

    B30:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B42;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B32:
        if (w8 == 0) goto B20;

    B33:
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B34:
        if (w8 == 0) goto B22;

    B35:

    B36:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B38:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B40:
        UnresolvedCall();
        if (w8 != 0) goto B29;

    B41:
        UnresolvedCall();
        goto B29;

    B42:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B33;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B34;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B35;

    B22:
        UnresolvedCall();
        goto B35;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
    }

    private void ItemPreviewTextureLoadOnSuccess(AssetManager.BundleElement onSuccess)
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    private void OnClickOKMysekaiInventoryScrapFixtureDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Mysekai.MysekaiInventoryUtility.SendDisassembleApi(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);
    }

    private void OnSelectedTag(UIPartsHashTagViewModel tagViewModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.MysekaiFixtureFilteredData.LoadFromStorage(/* … */);
        if (x19 == 0) goto B6;
        if (x0 == 0) goto B6;
        Mysekai.MysekaiFixtureFilteredData.SetData(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.FixtureFilterSettingChangedEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B6:
        UnresolvedCall();
    }

    public UniTask OpenDisassembleDialog()
    {
        // Async MoveNext: 1744 bytes, 105 blocks, 47 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.Mysekai.Inventory.InventoryPreview.OpenFixtureDisassembleDialog x1
        // Async call: Sekai.Mysekai.Inventory.InventoryPreview.OpenOtherDisassembleDialog x1
        // Generated implementations: 2, 1756 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask OpenFixtureDisassembleDialog()
    {
        // Async MoveNext: 1628 bytes, 87 blocks, 34 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiInventoryUtility.GetViewData x1
        // Async call: Sekai.MysekaiInventoryScrapFixtureDialog.Setup x1
        // Async call: Sekai.ScreenManager.Show2ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.UIPartsSelectNumberItemCell.ViewData..ctor x1
        // Async call: Sekai.UserResource..ctor x1
        // Async call: Sekai.WordingManager.Get x1
        // Async call: System.Action..ctor x2
        // Async call: UnityEngine.UI.Selectable.set_interactable x1
        // Generated implementations: 2, 1640 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask OpenOtherDisassembleDialog()
    {
        // Async MoveNext: 1936 bytes, 100 blocks, 37 conditional branches.
        // Async call: Sekai.Mysekai.Inventory.InventoryPreview.GetResourceBoxDetail x1
        // Async call: Sekai.Mysekai.MysekaiInventoryUtility.GetViewData x1
        // Async call: Sekai.MysekaiInventoryScrapFixtureDialog.Setup x1
        // Async call: Sekai.ScreenManager.Show2ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.UIPartsSelectNumberItemCell.ViewData..ctor x1
        // Async call: Sekai.UserResource..ctor x1
        // Async call: Sekai.UserResource.get_ResourceType x1
        // Async call: Sekai.WordingManager.Get x6
        // Async call: System.Action..ctor x2
        // Async call: UnityEngine.UI.Selectable.set_interactable x1
        // Generated implementations: 2, 1948 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void RefreshDescriptionView()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterFixture(/* … */);
        Mysekai.Inventory.InventoryPreview.GenerateTagViewModels(/* … */);
        if (x19 == 0) goto B11;
        Mysekai.Inventory.DescriptionView.SetSlideData(/* … */);
        if (x0 == 0) goto B11;
        TailCall(Sekai.UI.PageChanger.Refresh);

    B11:
        UnresolvedCall();
    }

    private void RefreshNameText(string nameString)
    {
        if (x0 == 0) goto B8;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B8;
        UI.CustomTextMesh.ForceRebuildLayout(/* … */);
        if (x0 == 0) goto B8;
        UI.UIPartsMarquee.SetActive(/* … */);
        if (x20 == 0) goto B8;
        UI.UIPartsMarquee.NeedsMarqueeMoveWidth(/* … */);
        UI.UIPartsMarquee.set_EnableMarquee(/* … */);
        if (x0 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        TailCall(Sekai.UI.UIPartsMarquee.Init);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void Release()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        Mysekai.MysekaiBlueprint3DPreview.Dispose(/* … */);
        if (x0 == 0) goto B5;
        UI.UITextureLoader.Unload(/* … */);
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    private void SetEnableRecycleButton()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B5:
        UnresolvedCall();
    }

    private UniTask SetFixture()
    {
        // Async MoveNext: 3584 bytes, 253 blocks, 96 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.MasterDataManager.GetMasterFixture x1
        // Async call: Sekai.MasterDataManager.GetMysekaiBlueprint x1
        // Async call: Sekai.Mysekai.Inventory.DescriptionView.Setup x1
        // Async call: Sekai.Mysekai.Inventory.InventoryPreview.GenerateTagViewModels x1
        // Async call: Sekai.Mysekai.Inventory.InventoryPreview.RefreshNameText x1
        // Async call: Sekai.Mysekai.Inventory.InventoryPreview.SetPlant x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.SetupAsync x2
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.SetupCanvasAsync x1
        // Async call: Sekai.Mysekai.MysekaiFixtureUtility.GetGridSizeText x1
        // Async call: Sekai.Mysekai.SystemFixtureIcon.Setup x1
        // Async call: Sekai.UI.UITextureLoader.Unload x1
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: TMPro.TMP_Text.get_transform x1
        // Async call: UnityEngine.Component.get_gameObject x3
        // Async call: UnityEngine.GameObject.SetActive x6
        // Async call: UnityEngine.Transform.get_parent x1
        // Generated implementations: 2, 3596 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetItem()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x21 == 0) goto B25;
        // cmp w11, w10
        if (ArmCondition.LO) goto B25;
        // cmp x9, x8
        if (ArmCondition.NE) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMysekaiItem(/* … */);
        if (x0 == 0) goto B10;
        Mysekai.Inventory.InventoryPreview.RefreshNameText(/* … */);
        if (x0 != 0) goto B11;
        goto B24;

    B10:
        Mysekai.Inventory.InventoryPreview.RefreshNameText(/* … */);
        if (x0 == 0) goto B24;

    B11:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B24;
        Mysekai.SystemFixtureIcon.SetActive(/* … */);
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B24;
        if (x0 == 0) goto B24;
        Mysekai.Inventory.DescriptionView.Setup(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        AssetBundleNames.GetMysekaiItemPreview(/* … */);
        if (x0 == 0) goto B24;
        UI.UITextureLoader.Unload(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B24;
        TailCall(Sekai.UI.UITextureLoader.Load);

    B24:
        UnresolvedCall();

    B25:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
    }

    private void SetMaterial()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x21 == 0) goto B25;
        // cmp w11, w10
        if (ArmCondition.LO) goto B25;
        // cmp x9, x8
        if (ArmCondition.NE) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterMysekaiMaterial(/* … */);
        if (x0 == 0) goto B10;
        Mysekai.Inventory.InventoryPreview.RefreshNameText(/* … */);
        if (x0 != 0) goto B11;
        goto B24;

    B10:
        Mysekai.Inventory.InventoryPreview.RefreshNameText(/* … */);
        if (x0 == 0) goto B24;

    B11:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B24;
        Mysekai.SystemFixtureIcon.SetActive(/* … */);
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B24;
        if (x0 == 0) goto B24;
        Mysekai.Inventory.DescriptionView.Setup(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        AssetBundleNames.GetMysekaiMaterialPreview(/* … */);
        if (x0 == 0) goto B24;
        UI.UITextureLoader.Unload(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B24;
        TailCall(Sekai.UI.UITextureLoader.Load);

    B24:
        UnresolvedCall();

    B25:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
    }

    private void SetPlant()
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

    B2:
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x21 == 0) goto B34;
        // cmp w11, w10
        if (ArmCondition.LO) goto B34;
        // cmp x9, x8
        if (ArmCondition.NE) goto B34;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B11;
        Mysekai.Inventory.InventoryPreview.RefreshNameText(/* … */);
        if (x0 != 0) goto B12;
        goto B33;

    B11:
        Mysekai.Inventory.InventoryPreview.RefreshNameText(/* … */);
        if (x0 == 0) goto B33;

    B12:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B33;
        Mysekai.SystemFixtureIcon.SetActive(/* … */);
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        Mysekai.MysekaiFixtureUtility.GetGridSizeText(/* … */);
        if (x21 == 0) goto B33;
        CallIndirect(x9);
        if (x0 == 0) goto B33;
        _ = TMPro.TMP_Text.transform;
        if (x0 == 0) goto B33;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        CallIndirect(x9);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);
        Mysekai.Inventory.InventoryPreview.GenerateTagViewModels(/* … */);
        if (x21 == 0) goto B33;
        Mysekai.Inventory.DescriptionView.SetSlideData(/* … */);
        Mysekai.Inventory.DescriptionView.Init(/* … */);
        if (x20 == 0) goto B33;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        AssetBundleNames.GetMysekaiFixturePlantPreviewImage(/* … */);
        if (x0 == 0) goto B33;
        UI.UITextureLoader.Unload(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B33;
        UI.UITextureLoader.Load(/* … */);
        return;

    B33:
        UnresolvedCall();

    B34:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
    }

    public void SetRecycleButtonAction(Action ChangeValueRecycle)
    {
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    public void SetRecycleButtonEnable(bool state)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        if (x0 == 0) goto B8;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B8:
        UnresolvedCall();
    }

    private bool SetRecycleButtonEnabledInTutorial()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        // cmp w20, #1
        if (ArmCondition.NE) goto B11;
        if (x0 == 0) goto B6;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B11:
        return Result();

    B6:
        UnresolvedCall();
    }

    public void SetRecycleButtonState(bool state)
    {
        if (x8 == 0) goto B2;
        // cmp w8, #8
        if (ArmCondition.NE) goto B5;

    B2:
        if (x0 == 0) goto B8;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        if (x0 == 0) goto B8;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        UnresolvedCall();
    }

    private UniTask SetTool()
    {
        // Async MoveNext: 1604 bytes, 116 blocks, 43 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.MasterDataManager.GetMysekaiBlueprint x1
        // Async call: Sekai.MasterDataManager.GetMysekaiTool x1
        // Async call: Sekai.Mysekai.Inventory.DescriptionView.Setup x1
        // Async call: Sekai.Mysekai.Inventory.InventoryPreview.RefreshNameText x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.SetupAsync x1
        // Async call: Sekai.Mysekai.SystemFixtureIcon.SetActive x1
        // Async call: Sekai.UI.UITextureLoader.Unload x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x5
        // Generated implementations: 2, 1616 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void Setup(object obj)
    {
        UnresolvedCall();
        TailCall(Sekai.Mysekai.Inventory.InventoryPreview.Setup);
    }

    public void Setup()
    {
        if (x8 == 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B4:
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B8;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        UnresolvedCall();
    }

    public void Setup(object obj, ContentListType contentListType, Action<SuiteUser> onDisassemble)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B9;
        goto B7;

    B12:

    B7:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.Mysekai.Inventory.InventoryPreview.Setup);

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    private UniTask SetupPreviewAsync()
    {
        // Async MoveNext: 1576 bytes, 104 blocks, 45 conditional branches.
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.Mysekai.Inventory.InventoryPreview.SetFixture x1
        // Async call: Sekai.Mysekai.Inventory.InventoryPreview.SetItem x1
        // Async call: Sekai.Mysekai.Inventory.InventoryPreview.SetMaterial x1
        // Async call: Sekai.Mysekai.Inventory.InventoryPreview.SetTool x1
        // Generated implementations: 2, 1588 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void ShowEmpty()
    {
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 1.
}
