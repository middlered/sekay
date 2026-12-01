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
        // Async MoveNext: 1528 bytes, 101 blocks, 38 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: Sekai.Service.MaterialExchangeDataService..ctor x1
        // Async call: Sekai.Service.MaterialExchangeDataService.Exchange x1
        // Async call: Sekai.VocalCardExchangeConfirmDialog.OnExchangeSucceed x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x1
        // Generated implementations: 2, 1540 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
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
        // Async MoveNext: 808 bytes, 48 blocks, 19 conditional branches.
        // Async call: Sekai.VocalCardExchangeConfirmDialog.ExecuteExchange x1
        // Generated implementations: 2, 820 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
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
        if (x0 == 0) goto B5;
        // cmp w1, #0
        TailCall(Sekai.DialogSetting.SetSize);

    B5:
        UnresolvedCall();
    }

    public void Setup(MasterMaterialExchange master, Action onExchangeSucceed)
    {
        // Generated implementations: 3, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B84;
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

    B84:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B94;
        if (x0 == 0) goto B94;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B79;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B79;
        UnresolvedCall();
        if (x8 == 0) goto B94;
        if (x8 == 0) goto B94;
        if (x0 == 0) goto B94;
        // cmp w24, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B94;
        // cmp w24, #2
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B94;
        if (w9 == 0) goto B82;
        if (x8 == 0) goto B94;
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x20 == 0) goto B94;
        CallIndirect(x9);
        if (x8 == 0) goto B94;
        if (w9 == 0) goto B82;
        if (x8 == 0) goto B94;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x0 == 0) goto B94;
        _ = UnityEngine.GameObject.transform;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B94;
        UIPartsThumbnail.Stretch(/* … */);
        // cmp w24, #2
        if (ArmCondition.LT) goto B95;
        if (x8 == 0) goto B94;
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
        if (x8 == 0) goto B94;
        if (x0 == 0) goto B61;
        goto B91;

    B90:
        WordingManager.Get(/* … */);
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        System.String.Format(/* … */);
        UIPartsShopExchangeConfirmCell.SetUp(/* … */);
        UIPartsShopExchangeConfirmCell.SetIconAtlasLoader(/* … */);
        if (x8 == 0) goto B94;

    B91:
        // cmp x23, x8
        if (ArmCondition.GE) goto B62;
        UnresolvedCall();
        CallConstructor<VocalCardExchangeConfirmDialog.<>c__DisplayClass17_0>(/* … */);
        if (x8 == 0) goto B94;
        // cmp x23, x9
        if (ArmCondition.HS) goto B82;
        // cmp x23, x8
        if (ArmCondition.GE) goto B45;
        if (x21 == 0) goto B94;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B94;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp x23, x8
        if (ArmCondition.HS) goto B82;
        if (x26 == 0) goto B94;
        if (x22 == 0) goto B94;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B94;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        MasterMaterialModel.GetIconName(/* … */);
        if (x24 == 0) goto B43;

    B43:
        if (w8 != 0) goto B90;
        UnresolvedCall();
        goto B90;

    B45:
        if (x21 == 0) goto B94;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B94;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B91;

    B94:
        UnresolvedCall();

    B95:
        UnresolvedCall();
        CallConstructor<VocalCardExchangeConfirmDialog.<>c__DisplayClass17_1>(/* … */);
        if (x8 == 0) goto B94;
        if (x0 == 0) goto B94;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B94;
        if (x20 == 0) goto B94;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B94;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B94;
        if (x0 == 0) goto B94;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B94;
        MasterMaterialModel.GetIconName(/* … */);
        VocalCardExchangeConfirmDialog.SetupSinglePriceIcons(/* … */);
        if (x20 == 0) goto B67;
        if (x8 != 0) goto B68;
        goto B94;

    B61:
        // cmp w8, #1
        if (ArmCondition.GE) goto B99;

    B62:
        if (x0 == 0) goto B94;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B94;
        UnresolvedCall();
        if (x0 == 0) goto B94;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        if (x20 == 0) goto B94;
        CallIndirect(x8);
        goto B76;

    B67:
        if (x8 == 0) goto B94;

    B68:
        if (x0 == 0) goto B94;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B94;
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B94;
        CallIndirect(x9);
        if (w8 != 0) goto B73;
        UnresolvedCall();

    B73:
        ColorUtility.GetExchangeTextColor(/* … */);
        if (x21 == 0) goto B94;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B94;
        CallIndirect(x9);
        // cmp w8, w9
        VocalCardExchangeConfirmDialog.UpdatePositiveButton(/* … */);

    B76:
        if (x0 == 0) goto B94;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B94;
        // cmp w24, #1
        DialogSetting.SetSize(/* … */);

    B79:
        return;

    B99:
        UnresolvedCall();
        CallConstructor<VocalCardExchangeConfirmDialog.<>c__DisplayClass17_0>(/* … */);
        if (x8 == 0) goto B94;
        if (w8 != 0) goto B94;

    B82:
        UnresolvedCall();
    }

    private void SetupSinglePriceIcons(string iconName)
    {
        // Generated implementations: 4, 184 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<VocalCardExchangeConfirmDialog.<>c__DisplayClass18_0>(/* … */);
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
