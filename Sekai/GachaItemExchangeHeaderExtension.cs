// Sekai.GachaItemExchangeHeaderExtension
namespace Sekai;

class GachaItemExchangeHeaderExtension
{
    public GachaItemExchangeHeaderExtension()
    {
        TailCall(Sekai.HeaderExtensionBase..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B4;
        UserDataManager.add_OnUpdateGachaCeilItem(/* … */);
        UnresolvedCall();
        CallConstructor<Service.GachaItemExchangeDataService>(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    private void ExecuteExchange()
    {
        // Async MoveNext: 1608 bytes, 103 blocks, 35 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.ExchangeShopUtility.UpdateGachaCielCount x1
        // Async call: Sekai.GachaItemExchangeHeaderExtension.UpdateCeilItem x1
        // Async call: Sekai.GachaItemExchangeHeaderExtension.UpdateCeilItemCurrencyButton x1
        // Async call: Sekai.Service.GachaItemExchangeDataService.Exchange x1
        // Async call: Sekai.UIUtility.ShowRewardDialog x1
        // Async call: Sekai.UserDataManager.GetGachaCeilItem x1
        // Async call: Sekai.UserGachaCeilExchangeRequest..ctor x1
        // Async call: Sekai.UserGachaCeilItemExchangeRequest..ctor x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1620 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void OnClickCeilItemCurrencyUp()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B7;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        TailCall(Sekai.GachaCeilTicketExchangeConfirmDialog.Setup);

    B7:
        UnresolvedCall();
    }

    private void OnClickDialogOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        TailCall(Sekai.UserDataManager.remove_OnUpdateGachaCeilItem);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void OnUpdateCeilItem(UserGachaCeilItem[] update)
    {
        TailCall(Sekai.GachaItemExchangeHeaderExtension.UpdateCeilItem);
    }

    public void Setup(MasterGachaCeilItem masterGachaCeilItem)
    {
        GachaItemExchangeHeaderExtension.SetupGachaCeilItem(/* … */);
        TailJumpIndirect(x2);
    }

    private void SetupGachaCeilItem(MasterGachaCeilItem masterGachaCeilItem)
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
        if (x9 == 0) goto B15;
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B45;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        AssetBundleNames.GetGachaItemThumbnailName(/* … */);
        if (x8 == 0) goto B45;
        if (x22 == 0) goto B45;
        UI.UITextureLoader.Load(/* … */);
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        CallIndirect(x9);
        if (x8 == 0) goto B45;
        GachaUtility.GetMasterGachaCeilExchangeByCeilItemId(/* … */);
        UnresolvedCall();
        GachaItemExchangeHeaderExtension.UpdateCeilItemCurrencyButton(/* … */);
        if (x0 != 0) goto B27;
        goto B45;

    B15:
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B45;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B45;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B41;
        if ((w8 & (1UL << 0)) == 0) goto B42;

    B21:
        if (w8 == 0) goto B43;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        CP.LogUtility.LogError(/* … */);
        if (x0 == 0) goto B45;

    B27:
        _ = TMPro.TMP_Text.transform;
        if (x0 == 0) goto B30;
        // cmp x9, x8
        if (x20 != 0) goto B31;
        goto B45;

    B30:
        if (x20 == 0) goto B45;

    B31:
        MasterGachaCeilItem.IsEnableHeaderExchangeButton(/* … */);
        if (w0 == 0) goto B36;
        if (x21 == 0) goto B45;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B45;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B45;
        goto B40;

    B36:
        if (x21 == 0) goto B45;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B45;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B45;

    B40:
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B42:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B43:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B45:
        UnresolvedCall();
    }

    private void UpdateCeilItem()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UserDataManager.GetGachaCeilItem(/* … */);
        if (x0 == 0) goto B7;

    B7:
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B10;
        // cmp x0, #0
        CallIndirect(x9);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void UpdateCeilItemCurrencyButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UserDataManager.GetGachaCeilExchange(/* … */);
        if (x0 == 0) goto B8;
        // cmp w8, #0
        if (x0 != 0) goto B9;
        goto B11;

    B8:
        if (x0 == 0) goto B11;

    B9:
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.GameObject.SetActive);

    B11:
        UnresolvedCall();
    }

    public override void UpdateInfo()
    {
        HeaderExtensionBase.UpdateInfo(/* … */);
        TailCall(Sekai.GachaItemExchangeHeaderExtension.UpdateCeilItem);
    }

    public override HeaderCategory get_HeaderCategory()
    {
        return Result();
    }

}
