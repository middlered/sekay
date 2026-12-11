// Sekai.GachaHeaderExtension
namespace Sekai;

class GachaHeaderExtension
{
    public GachaHeaderExtension()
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
        // Async MoveNext: 1500 bytes, 93 blocks, 32 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.GachaHeaderExtension.UpdateCeilItem x1
        // Async call: Sekai.GachaHeaderExtension.UpdateCeilItemCurrencyButton x1
        // Async call: Sekai.Service.GachaItemExchangeDataService.Exchange x1
        // Async call: Sekai.UIUtility.ShowRewardDialog x1
        // Async call: Sekai.UserGachaCeilExchangeRequest..ctor x1
        // Async call: Sekai.UserGachaCeilItemExchangeRequest..ctor x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1512 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void ExecuteGachaBonusItemDoubleGaugeUpAnimation(int spinCount)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.GachaBonusItemReceivableDoubleGauge.SetupAnimation);

    B3:
        UnresolvedCall();
    }

    public void ExecuteGachaBonusItemSingleGaugeUpAnimation(int spinCount)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.GachaBonusItemReceivableSingleGauge.SetupAnimation);

    B3:
        UnresolvedCall();
    }

    public void ExecuteGachaBonusItemSingleShortGaugeUpAnimation(int spinCount)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.GachaBonusItemReceivableSingleGauge.SetupAnimation);

    B3:
        UnresolvedCall();
    }

    public void ExecuteGachaBonusUpAnimation(int spinCount)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.GachaBonusGauge.SetupAnimation);

    B3:
        UnresolvedCall();
    }

    private void HideCurrency()
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        return;

    B4:
        if (x0 == 0) goto B8;
        TweenBase.ClearCallback(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        TweenBase.SetCallback(/* … */);
        if (x0 == 0) goto B8;
        TailJumpIndirect(x3);

    B8:
        UnresolvedCall();
    }

    public void HideGachaBonus()
    {
        // Async MoveNext: 1044 bytes, 66 blocks, 26 conditional branches.
        // Async call: Cysharp.Threading.Tasks.Triggers.AsyncTriggerExtensions.AwakeAsync x1
        // Async call: Sekai.TweenBase.ClearCallback x1
        // Async call: Sekai.TweenBase.SetCallback x1
        // Async call: UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1088 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public UniTask HideGachaBonusItemDoubleGaugeAsync()
    {
        // Async MoveNext: 1172 bytes, 75 blocks, 31 conditional branches.
        // Async call: Cysharp.Threading.Tasks.Triggers.AsyncTriggerExtensions.AwakeAsync x1
        // Async call: Sekai.TweenBase.ClearCallback x1
        // Async call: Sekai.TweenBase.SetCallback x1
        // Async call: UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1216 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask HideGachaBonusItemSingleGaugeAsync()
    {
        // Async MoveNext: 1172 bytes, 75 blocks, 31 conditional branches.
        // Async call: Cysharp.Threading.Tasks.Triggers.AsyncTriggerExtensions.AwakeAsync x1
        // Async call: Sekai.TweenBase.ClearCallback x1
        // Async call: Sekai.TweenBase.SetCallback x1
        // Async call: UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1216 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask HideGachaBonusItemSingleShortGaugeAsync()
    {
        // Async MoveNext: 1172 bytes, 75 blocks, 31 conditional branches.
        // Async call: Cysharp.Threading.Tasks.Triggers.AsyncTriggerExtensions.AwakeAsync x1
        // Async call: Sekai.TweenBase.ClearCallback x1
        // Async call: Sekai.TweenBase.SetCallback x1
        // Async call: UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1216 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void HideGachaCeilItem()
    {
        // Async MoveNext: 1044 bytes, 66 blocks, 26 conditional branches.
        // Async call: Cysharp.Threading.Tasks.Triggers.AsyncTriggerExtensions.AwakeAsync x1
        // Async call: Sekai.TweenBase.ClearCallback x1
        // Async call: Sekai.TweenBase.SetCallback x1
        // Async call: UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1088 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void HideTicket()
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        return;

    B4:
        if (x0 == 0) goto B8;
        TweenBase.ClearCallback(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        TweenBase.SetCallback(/* … */);
        if (x0 == 0) goto B8;
        TailJumpIndirect(x3);

    B8:
        UnresolvedCall();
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

    public void OnClickCurrencyUp()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.PushUIScreen);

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

    public void OnClickExchange()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x8 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x8 == 0) goto B9;

    B6:
        UnresolvedCall();
        if (x20 == 0) goto B9;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.PushUIScreen(/* … */);
        return;

    B9:
        UnresolvedCall();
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
        UserDataManager.remove_OnUpdateGachaCeilItem(/* … */);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    public void OnUpdateCeilItem(UserGachaCeilItem[] update)
    {
        TailCall(Sekai.GachaHeaderExtension.UpdateCeilItem);
    }

    public void Setup(int gachaId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterGacha(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterGachaCeilItem(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MasterGachaModel>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        GachaHeaderExtension.SetupMaterial(/* … */);
        GachaHeaderExtension.SetupGachaCeilItem(/* … */);
        GachaHeaderExtension.SetupGachBonus(/* … */);
        GachaHeaderExtension.SetupGachaBonusItemDoubleGauge(/* … */);
        GachaHeaderExtension.SetupGachaBonusItemSingleGauge(/* … */);
        GachaHeaderExtension.SetupGachaBonusItemSingleShortGauge(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        _ = TMPro.TMP_Text.transform;
        if (x0 == 0) goto B10;
        // cmp x9, x8
        if (x0 != 0) goto B11;
        goto B23;

    B10:
        if (x0 == 0) goto B23;

    B11:
        MasterGachaCeilItem.IsEnableHeaderExchangeButton(/* … */);
        if (w0 == 0) goto B23;
        if (x20 == 0) goto B20;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        TailCall(UnityEngine.GameObject.SetActive);

    B23:
        if (x20 == 0) goto B20;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        TailCall(UnityEngine.GameObject.SetActive);

    B20:
        UnresolvedCall();
    }

    private void SetupGachBonus()
    {
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        _ = MasterGacha.ExistsGachaBonus;
        if (w0 == 0) goto B7;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        GachaBonusGauge.Setup(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        goto B12;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    private void SetupGachaBonusItemDoubleGauge()
    {
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        MasterGachaModel.GetGachaBonusLastPoint(/* … */);
        // fcmp s0, s1
        if (ArmCondition.LE) goto B7;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        GachaBonusItemReceivableDoubleGauge.Setup(/* … */);

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    private void SetupGachaBonusItemSingleGauge()
    {
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        MasterGachaModel.GetGachaBonusLastPoint(/* … */);
        // fcmp s0, s1
        if (ArmCondition.HI) goto B7;
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        // cmp w8, #3
        if (ArmCondition.GE) goto B10;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B10:
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        GachaBonusItemReceivableSingleGauge.Setup(/* … */);
        if (x0 == 0) goto B17;
        TweenBase.ClearCallback(/* … */);
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        goto B20;

    B17:
        UnresolvedCall();
    }

    private void SetupGachaBonusItemSingleShortGauge()
    {
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        MasterGachaModel.GetGachaBonusLastPoint(/* … */);
        // fcmp s0, s1
        if (ArmCondition.HI) goto B7;
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        // cmp w8, #2
        if (ArmCondition.LE) goto B10;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B10:
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        GachaBonusItemReceivableSingleGauge.Setup(/* … */);
        if (x0 == 0) goto B17;
        TweenBase.ClearCallback(/* … */);
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        goto B20;

    B17:
        UnresolvedCall();
    }

    private void SetupGachaCeilItem()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        AssetBundleNames.GetGachaItemThumbnailName(/* … */);
        if (x8 == 0) goto B17;
        if (x20 == 0) goto B17;
        UI.UITextureLoader.Load(/* … */);
        if (x8 == 0) goto B17;
        GachaUtility.GetMasterGachaCeilExchangeByCeilItemId(/* … */);
        UnresolvedCall();
        GachaHeaderExtension.UpdateCeilItemCurrencyButton(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    private void SetupMaterial()
    {
        if (x0 == 0) goto B23;
        _ = MasterGacha.IsTicketOnlyGacha;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if (w0 == 0) goto B12;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        goto B15;

    B6:
        if (w0 == 0) goto B17;
        GachaHeaderExtension.HideCurrency(/* … */);
        if (w8 == 0) goto B16;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        TweenBase.ClearCallback(/* … */);
        if (x0 == 0) goto B23;
        TailJumpIndirect(x3);

    B12:
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;

    B15:
        UnityEngine.GameObject.SetActive(/* … */);

    B16:
        return;

    B17:
        if (w8 == 0) goto B22;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        TweenBase.ClearCallback(/* … */);
        if (x0 == 0) goto B23;
        CallIndirect(x9);

    B22:
        TailCall(Sekai.GachaHeaderExtension.HideTicket);

    B23:
        UnresolvedCall();
    }

    private void ShowCurrency()
    {
        if (w8 == 0) goto B5;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        TweenBase.ClearCallback(/* … */);
        if (x0 == 0) goto B6;
        TailJumpIndirect(x3);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void ShowGachaBonus()
    {
        // Async MoveNext: 964 bytes, 66 blocks, 26 conditional branches.
        // Async call: Cysharp.Threading.Tasks.Triggers.AsyncTriggerExtensions.AwakeAsync x1
        // Async call: Sekai.TweenBase.ClearCallback x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 976 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public UniTask ShowGachaBonusItemDoubleGaugeAsync()
    {
        // Async MoveNext: 1092 bytes, 75 blocks, 31 conditional branches.
        // Async call: Cysharp.Threading.Tasks.Triggers.AsyncTriggerExtensions.AwakeAsync x1
        // Async call: Sekai.TweenBase.ClearCallback x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask ShowGachaBonusItemSingleGaugeAsync()
    {
        // Async MoveNext: 1092 bytes, 75 blocks, 31 conditional branches.
        // Async call: Cysharp.Threading.Tasks.Triggers.AsyncTriggerExtensions.AwakeAsync x1
        // Async call: Sekai.TweenBase.ClearCallback x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask ShowGachaBonusItemSingleShortGaugeAsync()
    {
        // Async MoveNext: 1092 bytes, 75 blocks, 31 conditional branches.
        // Async call: Cysharp.Threading.Tasks.Triggers.AsyncTriggerExtensions.AwakeAsync x1
        // Async call: Sekai.TweenBase.ClearCallback x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ShowGachaCeilItem()
    {
        // Async MoveNext: 1092 bytes, 75 blocks, 31 conditional branches.
        // Async call: Cysharp.Threading.Tasks.Triggers.AsyncTriggerExtensions.AwakeAsync x1
        // Async call: Sekai.TweenBase.ClearCallback x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ShowTicket()
    {
        if (w8 == 0) goto B5;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        TweenBase.ClearCallback(/* … */);
        if (x0 == 0) goto B6;
        TailJumpIndirect(x3);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void StopGachaBonusAnimation()
    {
        if (x0 == 0) goto B10;
        TailCall(Sekai.GachaBonusGauge.StopAnimation);

    B10:
        UnresolvedCall();
    }

    public void StopGachaBonusItemDoubleGaugeAnimation()
    {
        if (x0 == 0) goto B10;
        TailCall(Sekai.GachaBonusItemReceivableDoubleGauge.StopAnimation);

    B10:
        UnresolvedCall();
    }

    public void StopGachaBonusItemSingleGaugeAnimation()
    {
        if (x0 == 0) goto B16;
        if (x8 == 0) goto B15;
        // cmp w9, #1
        if (ArmCondition.NE) goto B15;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B15:
        TailCall(Unresolved);

    B16:
        UnresolvedCall();
    }

    public void StopGachaBonusItemSingleShortGaugeAnimation()
    {
        if (x0 == 0) goto B16;
        if (x8 == 0) goto B15;
        // cmp w9, #1
        if (ArmCondition.NE) goto B15;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B15:
        TailCall(Unresolved);

    B16:
        UnresolvedCall();
    }

    private void UpdateCeilItem()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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

    private void UpdateCurrencyDetail()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        _ = ChargedCurrency.Total;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B11;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B11;
        CallIndirect(x9);
        return;

    B11:
        UnresolvedCall();
    }

    public override void UpdateInfo()
    {
        HeaderExtensionBase.UpdateInfo(/* … */);
        GachaHeaderExtension.UpdateCurrencyDetail(/* … */);
        GachaHeaderExtension.UpdateCeilItem(/* … */);
        TailCall(Sekai.GachaHeaderExtension.UpdateTicket);
    }

    private void UpdateTicket()
    {
        // Generated implementations: 2, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B23;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B7;
        if (x21 == 0) goto B8;

    B5:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B11;

    B6:
        return;

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B5;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B6;

    B11:
        if (x8 == 0) goto B23;
        if (w8 == 0) goto B15;
        if (x21 != 0) goto B19;
        goto B16;

    B15:
        UnresolvedCall();
        if (x21 != 0) goto B19;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B19:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B23;
        _ = MasterGachaBehavior.CostResourceType;
        GachaUtility.GetHaveGachaResourceQuantity(/* … */);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B23;
        CallIndirect(x9);
        _ = MasterGachaBehavior.CostResourceType;
        if (x19 == 0) goto B23;
        UI.ResourceIconLoader.Load(/* … */);
        return;

    B23:
        UnresolvedCall();
    }

    public override HeaderCategory get_HeaderCategory()
    {
        return Result();
    }

}
