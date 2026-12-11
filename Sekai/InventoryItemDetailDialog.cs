// Sekai.InventoryItemDetailDialog
namespace Sekai;

class InventoryItemDetailDialog
{
    public InventoryItemDetailDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    protected override void OnCloseExternal()
    {
        Common2ButtonDialog.OnCloseExternal(/* … */);
        TailJumpIndirect(x2);
    }

    private void OnFinishGetSerialCode(APICore<UserSerialCodeItemProcessRequest, UserSerialCodeItemProcessResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        if (x8 == 0) goto B14;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B14;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.GUIUtility.set_systemCopyBuffer(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B14;
        TailCall(Sekai.SerialCodeCopyCompleteSubWindowDialog.Setup);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private UniTask OpenInventoryPamphletDetail(string assetBundleName)
    {
        // Async MoveNext: 2156 bytes, 117 blocks, 46 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.GetAwaiter<__Il2CppFullySharedGenericType> x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.AssetManager.DownloadAssetBundle x1
        // Async call: Sekai.DialogBase.add_OnOpen x1
        // Async call: Sekai.Menu.InventoryPamphletDetailDialog.Initialize x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.InstantiateDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: System.Action..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 5, 2328 bytes total.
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

    public void Setup(InventoryItemDataBase.Setting data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.NE) goto B29;
        goto B30;

    B29:

    B30:
        if (x20 == 0) goto B26;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x8 == 0) goto B26;
        UIPartsIcon.Setup(/* … */);
        if (x0 == 0) goto B26;
        UIPartsIcon.SetQuantity(/* … */);
        if (x0 == 0) goto B26;
        System.String.Replace(/* … */);
        if (x0 == 0) goto B26;
        System.String.Replace(/* … */);
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B26;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B33;
        if (x0 == 0) goto B26;
        _ = MasterMaterialModel.FlavorText2;
        goto B34;

    B33:

    B34:
        if (x21 == 0) goto B26;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        // cmp w8, #0
        UnityEngine.RectOffset.set_bottom(/* … */);
        if (x0 == 0) goto B26;
        // cmp w8, #0
        UnityEngine.UI.HorizontalOrVerticalLayoutGroup.set_spacing(/* … */);
        InventoryItemDetailDialog.SetupUsableItem(/* … */);
        InventoryItemDetailDialog.SetupPositiveButton(/* … */);
        return;

    B26:
        UnresolvedCall();
    }

    public void SetupAreaItem(int id)
    {
        // Generated implementations: 1, 36 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterAreaItem(/* … */);
        if (x0 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindAll(/* … */);
        if (x0 == 0) goto B25;
        if (w8 == 0) goto B42;
        AreaItemUtility.CombineAreaItemSentence(/* … */);
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        if (x24 == 0) goto B25;
        UIPartsIcon.Setup(/* … */);
        if (x0 == 0) goto B25;
        UI.CustomTextMesh.SetText(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B25;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B25;
        if (x0 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B27;

    B22:
        if (w8 == 0) goto B26;
        UnresolvedCall();
        if (x20 == 0) goto B25;
        UI.CustomTextMesh.SetWordingText(/* … */);
        InventoryItemDetailDialog.SetupPositiveButton(/* … */);
        goto B49;

    B42:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B25;
        if (x0 == 0) goto B45;
        UnresolvedCall();
        if (x0 == 0) goto B27;

    B45:
        if (w8 == 0) goto B26;
        UnresolvedCall();
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        CP.LogUtility.LogError(/* … */);
        CallIndirect(x9);

    B49:
        return;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupPositiveButton(InventoryItemDataBase.Setting data)
    {
        // Generated implementations: 2, 748 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        if (x1 == 0) goto B11;
        // cmp w8, #0x26
        if (ArmCondition.EQ) goto B13;
        // cmp w8, #0x24
        if (ArmCondition.EQ) goto B14;
        // cmp w8, #0x1e
        if (ArmCondition.NE) goto B27;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B26;
        UI.CustomTextMesh.SetWordingText(/* … */);
        UnresolvedCall();
        goto B18;

    B11:
        if (x0 == 0) goto B26;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B14:
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B26;
        UI.CustomTextMesh.SetWordingText(/* … */);
        UnresolvedCall();

    B18:
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B13:
        TailCall(Sekai.InventoryItemDetailDialog.SetupVirtualLiveTransitionItem);

    B27:
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        TailCall(UnityEngine.GameObject.SetActive);

    B23:
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        TailCall(UnityEngine.GameObject.SetActive);

    B26:
        UnresolvedCall();
    }

    private void SetupUsableItem(bool isUsableItem, int max)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w21 == 0) goto B10;
        if (x0 == 0) goto B11;
        DialogSetting.SetSize(/* … */);
        if (x0 == 0) goto B11;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B11;
        UI.UIPartsSelectCost.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsSelectCost.ViewData>(/* … */);
        if (x21 == 0) goto B11;
        UI.UIPartsSelectCost.Setup(/* … */);
        if (x0 == 0) goto B11;
        _ = UI.UIPartsSelectCost.SliderValue;
        if (x0 == 0) goto B11;
        // cmp w8, #0
        TailCall(UnityEngine.Behaviour.set_enabled);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void SetupVirtualLiveTransitionItem(InventoryItemDataBase.Setting setting)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<InventoryItemDetailDialog.<>c__DisplayClass23_0>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        UI.CustomTextMesh.SetWordingText(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B7:
        UnresolvedCall();
    }

    public void StreamingLiveItemSetup(InventoryItemDataBase.Setting data)
    {
        TailCall(Sekai.InventoryItemDetailDialog.Setup);
    }

    private void TransitionVirtualLive(InventoryItemDataBase.Setting setting)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterVirtualLiveTransitionItem(/* … */);
        if (x0 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterVirtualLive(/* … */);
        if (x0 == 0) goto B11;
        if (w9 == 0) goto B15;
        TailCall(Sekai.VirtualLiveUtility.GoToVirtualLiveScene);

    B11:
        return;

    B15:
        UnresolvedCall();
        TailCall(Sekai.VirtualLiveUtility.GoToVirtualLiveScene);

    B9:
        UnresolvedCall();
    }

    private void UpdateView(int slideValue)
    {
        if (x0 == 0) goto B5;
        // cmp w1, #0
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    public int get_SelectedCost()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.UIPartsSelectCost.get_SliderValue);

    B5:
        UnresolvedCall();
    }

}
