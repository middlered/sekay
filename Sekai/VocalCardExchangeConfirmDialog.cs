// Sekai.VocalCardExchangeConfirmDialog
namespace Sekai;

class VocalCardExchangeConfirmDialog
{
    public VocalCardExchangeConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private UniTask ExecuteExchange()
    {
        // Async MoveNext: 1584 bytes, 104 blocks, 41 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: Sekai.Service.MaterialExchangeDataService..ctor x1
        // Async call: Sekai.Service.MaterialExchangeDataService.Exchange x1
        // Async call: Sekai.VocalCardExchangeConfirmDialog.OnExchangeSucceed x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x1
        // Generated implementations: 2, 1596 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnChangedCell(int index)
    {
        if (x8 == 0) goto B4;
        // cmp w9, w1
        if (ArmCondition.LS) goto B5;
        UnresolvedCall();
        if (x8 == 0) goto B4;
        TailCall(Sekai.VocalCardExchangeConfirmDialog.UpdatePositiveButton);

    B4:
        UnresolvedCall();

    B5:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        // Async MoveNext: 968 bytes, 53 blocks, 23 conditional branches.
        // Generated implementations: 2, 980 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnExchangeSucceed()
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterResourceBox(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B9;
        if (x19 == 0) goto B9;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TailCall(Sekai.UIUtility.ShowRewardDialog);

    B9:
        UnresolvedCall();
    }

    private void OnLoadFailedSinglePriceHaveIcon(string iconName)
    {
        if (x0 == 0) goto B3;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomImage.SetActive);

    B3:
        UnresolvedCall();
    }

    private void OnLoadFailedSinglePriceNeedIcon(string iconName)
    {
        if (x0 == 0) goto B3;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomImage.SetActive);

    B3:
        UnresolvedCall();
    }

    private void SetDialogSize(bool isMultiCost)
    {
        if (x0 == 0) goto B2;
        // cmp w1, #0
        TailCall(Sekai.DialogSetting.SetSize);

    B2:
        UnresolvedCall();
    }

    public void Setup(MasterMaterialExchange master, Action onExchangeSucceed)
    {
        // Generated implementations: 3, 108 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B83;
        if (x0 == 0) goto B83;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B79;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B79;
        UnresolvedCall();
        if (x8 == 0) goto B83;
        if (x8 == 0) goto B83;
        if (x0 == 0) goto B83;
        // cmp w25, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B83;
        // cmp w25, #2
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B83;
        if (w9 == 0) goto B82;
        if (x8 == 0) goto B83;
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x21 == 0) goto B83;
        CallIndirect(x9);
        if (x8 == 0) goto B83;
        if (w9 == 0) goto B82;
        if (x8 == 0) goto B83;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x0 == 0) goto B83;
        _ = UnityEngine.GameObject.transform;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B83;
        UIPartsThumbnail.Stretch(/* … */);
        // cmp w25, #2
        if (ArmCondition.LT) goto B50;
        if (x8 == 0) goto B83;
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        if (x21 != 0) goto B27;
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B27:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B83;
        if (x0 == 0) goto B61;
        goto B48;

    B30:
        WordingManager.Get(/* … */);
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        System.String.Format(/* … */);
        UIPartsShopExchangeConfirmCell.SetUp(/* … */);
        UIPartsShopExchangeConfirmCell.SetIconAtlasLoader(/* … */);
        if (x8 != 0) goto B48;
        goto B83;

    B32:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B83;
        // cmp x23, x9
        if (ArmCondition.HS) goto B82;
        // cmp x23, x8
        if (ArmCondition.GE) goto B45;
        if (x21 == 0) goto B83;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B83;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp x23, x8
        if (ArmCondition.HS) goto B82;
        if (x26 == 0) goto B83;
        if (x22 == 0) goto B83;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B83;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        MasterMaterialModel.GetIconName(/* … */);
        if (x24 == 0) goto B43;

    B43:
        if (w8 != 0) goto B30;
        UnresolvedCall();
        goto B30;

    B45:
        if (x21 == 0) goto B83;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B83;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B83;

    B48:
        // cmp x23, x8
        if (ArmCondition.LT) goto B32;
        goto B62;

    B50:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B83;
        if (x0 == 0) goto B83;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B83;
        if (x21 == 0) goto B83;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B83;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B83;
        if (x0 == 0) goto B83;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B83;
        MasterMaterialModel.GetIconName(/* … */);
        VocalCardExchangeConfirmDialog.SetupSinglePriceIcons(/* … */);
        if (x21 == 0) goto B67;
        if (x8 != 0) goto B68;
        goto B83;

    B61:
        // cmp w8, #1
        if (ArmCondition.GE) goto B80;

    B62:
        if (x0 == 0) goto B83;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B83;
        UnresolvedCall();
        if (x0 == 0) goto B83;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        if (x20 == 0) goto B83;
        CallIndirect(x8);
        goto B76;

    B67:
        if (x8 == 0) goto B83;

    B68:
        if (x0 == 0) goto B83;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B83;
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B83;
        CallIndirect(x9);
        if (w8 != 0) goto B73;
        UnresolvedCall();

    B73:
        ColorUtility.GetExchangeTextColor(/* … */);
        if (x21 == 0) goto B83;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B83;
        CallIndirect(x9);
        // cmp w8, w9
        VocalCardExchangeConfirmDialog.UpdatePositiveButton(/* … */);

    B76:
        if (x0 == 0) goto B83;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B83;
        // cmp w25, #1
        DialogSetting.SetSize(/* … */);

    B79:
        return;

    B80:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B83;
        if (w8 != 0) goto B83;

    B82:
        UnresolvedCall();

    B83:
        UnresolvedCall();
    }

    private void SetupSinglePriceIcons(string iconName)
    {
        // Generated implementations: 4, 264 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B12;
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B12;
        UI.CustomImage.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B12;
        UI.UIAtlasImageLoader.Load(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B12;
        TailCall(Sekai.UI.UIAtlasImageLoader.Load);

    B12:
        UnresolvedCall();
    }

    public void UpdatePositiveButton(bool canExchange)
    {
        if (x0 == 0) goto B7;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (w19 == 0) goto B5;
        if (x0 == 0) goto B7;
        TailCall(Sekai.UI.CustomButton.HideCover);

    B5:
        if (x0 == 0) goto B7;
        TailCall(Sekai.UI.CustomButton.ShowCover);

    B7:
        UnresolvedCall();
    }

}
