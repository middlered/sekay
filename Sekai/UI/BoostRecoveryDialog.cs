// Sekai.UI.BoostRecoveryDialog
namespace Sekai.UI;

class BoostRecoveryDialog
{
    public BoostRecoveryDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private void AdRewardButtonSetup()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        AdRewardManager.GetDailyCount(/* … */);
        if (w0 == 0) goto B7;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;
        goto B46;

    B7:
        if (x0 == 0) goto B49;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B49;
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B46;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        // cmp w21, w8
        if (ArmCondition.LE) goto B20;
        // cmn w20, #1
        if (ArmCondition.EQ) goto B23;
        if (x0 == 0) goto B49;
        UIPartsBalloon.set_Enable(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B49;
        UIPartsBalloon.set_MessageText(/* … */);
        if (x0 != 0) goto B25;
        goto B49;

    B20:
        if (x0 == 0) goto B49;
        UIPartsBalloon.set_Enable(/* … */);
        if (x0 == 0) goto B49;
        goto B26;

    B23:
        if (x0 == 0) goto B49;
        UIPartsBalloon.set_Enable(/* … */);
        if (x0 == 0) goto B49;

    B25:

    B26:
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B49;
        _ = UnityEngine.Behaviour.enabled;
        if (w0 == 0) goto B46;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B49;
        ScreenManager.GetCurrentUIScreenType(/* … */);
        // cmp w0, #0x2a
        if (ArmCondition.LE) goto B35;
        // cmp w0, #0xfa
        if (ArmCondition.EQ) goto B37;
        // cmp w0, #0x79
        if (ArmCondition.EQ) goto B37;
        goto B39;

    B35:
        if (ArmCondition.HI) goto B39;
        // tst x8, x9
        if (ArmCondition.EQ) goto B39;

    B37:
        if (x0 == 0) goto B49;
        goto B45;

    B39:
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B49;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B49;
        if (x8 == 0) goto B49;

    B45:
        UnityEngine.Behaviour.set_enabled(/* … */);

    B46:
        if (x0 == 0) goto B49;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B49;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B49:
        UnresolvedCall();
    }

    public static void CancelBoostRecoveryDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetActiveDialog<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (x19 == 0) goto B12;
        TailJumpIndirect(x2);

    B12:
        UnresolvedCall();
    }

    public override void Close()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B3;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        if (x20 == 0) goto B3;
        ApplicationLocalSettings.SaveToStorage(/* … */);
        TailCall(Sekai.DialogBase.Close);

    B3:
        UnresolvedCall();
    }

    private void DisplayAd()
    {
        // Generated implementations: 1, 308 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.AdRewardManager.DisplayAd);

    B4:
        UnresolvedCall();
    }

    private void OnClickAdReward()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterAdReward(/* … */);
        if (x0 == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        // cmp w20, w8
        if (ArmCondition.GE) goto B17;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B24;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B11:
        if (w8 == 0) goto B20;

    B12:
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B13:
        if (x20 != 0) goto B22;
        goto B24;

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        TailCall(Sekai.AdRewardManager.DisplayExpired);

    B17:
        UI.BoostRecoveryDialog.DisplayAd(/* … */);
        goto B23;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B21:
        UnresolvedCall();
        if (x20 == 0) goto B24;

    B22:
        Common2ButtonDialog.SetWordingText(/* … */);

    B23:
        TailJumpIndirect(x2);

    B24:
        UnresolvedCall();
    }

    private void OnClickItemRecoverOK()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B27;
        LiveBoostRecover.BoostRecoveryMethodItemContent.GetSelectingItemSendDataList(/* … */);
        if (x0 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B40:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x27 == 0) goto B23;
        if (w8 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<UserBoostItemRequest.Cost>(/* … */);
        if (x21 == 0) goto B25;
        UnresolvedCall();
        if (x20 == 0) goto B24;
        UnresolvedCall();
        goto B6;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        UnresolvedCall();
        CallConstructor<UserBoostItemRequest>(/* … */);
        if (x20 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x21 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<PostUserBoostItemAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B27;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B22:
        return;

    B23:
        UnresolvedCall();
        goto B26;

    B24:
        UnresolvedCall();
        goto B26;

    B25:
        UnresolvedCall();

    B26:

    B27:
        UnresolvedCall();
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;

    B34:
        // cmp w1, #1
        if (ArmCondition.NE) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B18;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnClickJewelRecoverOK()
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
        if (x0 == 0) goto B7;
        _ = LiveBoostRecover.BoostRecoveryMethodJewelContent.UseCrystalCount;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterJewelBehavior(/* … */);
        if (x0 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<PostUserJewelBehaviorAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B7;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        TailCall(CP.API.APIUtility.SetErrorHandlingMessageChangeHandler);

    B7:
        UnresolvedCall();
    }

    private void OnClickOk()
    {
        // Generated implementations: 1, 152 bytes total.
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
        if (x0 == 0) goto B37;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        if (w0 == 0) goto B22;
        if (x8 == 0) goto B37;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B24;
        if (w8 != 0) goto B36;
        if (x0 == 0) goto B37;
        LiveBoostRecover.BoostRecoveryMethodItemContent.GetSelectingItemSendDataList(/* … */);
        if (x0 == 0) goto B16;
        if (w9 != 0) goto B56;
        UnresolvedCall();

    B56:
        if (x20 != 0) goto B60;
        if (w10 != 0) goto B59;
        UnresolvedCall();

    B59:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B60:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);

    B16:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        System.Math.Min(/* … */);
        EventBreakTimeUtility.IsSetEventBreakTimeMaster(/* … */);
        if (w0 == 0) goto B50;
        EventBreakTimeUtility.IsEventBreakPointOverMaxValueWithTimeDecrease(/* … */);
        if (w0 == 0) goto B50;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        goto B61;

    B22:
        if (x0 == 0) goto B37;
        TailCall(Sekai.LiveBoostRecover.LiveBoostConsumptionNumberSettingContent.SettingBoostCount);

    B24:
        if (x0 == 0) goto B37;
        _ = LiveBoostRecover.BoostRecoveryMethodJewelContent.UseCrystalCount;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        MasterDataManager.GetMasterJewelBehavior(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        if (x21 == 0) goto B37;
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        System.Math.Min(/* … */);
        EventBreakTimeUtility.IsSetEventBreakTimeMaster(/* … */);
        if (w0 == 0) goto B53;
        EventBreakTimeUtility.IsEventBreakPointOverMaxValueWithTimeDecrease(/* … */);
        if (w0 == 0) goto B53;
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        _ = ScreenManager.Instance;
        UnresolvedCall();

    B61:
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B37;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B37;
        TailCall(Sekai.UI.BreakRecommendedLiveBoostRecoverConfirmDialog.Initialize);

    B36:
        return;

    B50:
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        goto B62;

    B53:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        _ = ScreenManager.Instance;
        UnresolvedCall();

    B62:
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B37;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B37;
        TailCall(Sekai.LiveBoostRecoverConfirmDialog.Initialize);

    B37:
        UnresolvedCall();
    }

    private void OnCompleteRecoverBoost()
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        SoundManager.PlaySEOneShot(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    private void OnExecutedBoostItemAPICallBackResponse(APICore<UserBoostItemRequest, SuiteUserCommonResponse> param)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        if (x8 == 0) goto B11;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B10;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B11;
        ScreenLayerHeader.UpdateLiveBoost(/* … */);
        TailCall(Sekai.UI.BoostRecoveryDialog.OnCompleteRecoverBoost);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void OnExecutedJewelBehaviorAPICallBackResponce(APICore<EmptyRequest, SuiteUserCommonResponse> param)
    {
        // Async MoveNext: 1148 bytes, 73 blocks, 30 conditional branches.
        // Async call: CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType> x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Purchase.PurchaseManager.Refund x1
        // Async call: Sekai.ScreenLayerHeader.UpdateLiveBoost x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.UI.BoostRecoveryDialog.OnCompleteRecoverBoost x1
        // Generated implementations: 2, 1160 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnLiveBoostUseContentTabChangeTab(int tabIndex)
    {
        UI.BoostRecoveryDialog.SetEnabledPositiveButton(/* … */);
        // cmp w20, #1
        if (ArmCondition.EQ) goto B7;
        if (w20 != 0) goto B15;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.UI.BoostRecoveryDialog.AdRewardButtonSetup);

    B7:
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.GameObject.SetActive);

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnLiveBoostUseOrRecoverTabChangeTab(int tabIndex)
    {
        if (x0 == 0) goto B16;
        // cmp w1, #0
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        // cmp w20, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B16;
        // cmp w20, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (w20 != 0) goto B11;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B11;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.GameObject.SetActive);

    B11:
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B15;
        TailCall(Sekai.UI.BoostRecoveryDialog.AdRewardButtonSetup);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public static void OpenBoostRecoveryDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.BoostRecoveryDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private void SetEnabledPositiveButton(BoostRecoveryDialog.recoverContentSelectTabType tabType)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #1
        if (ArmCondition.EQ) goto B9;
        if (w20 != 0) goto B21;
        if (x0 == 0) goto B20;
        LiveBoostRecover.BoostRecoveryMethodItemContent.GetSelectingItemSendDataList(/* … */);
        if (x0 == 0) goto B12;
        if (w9 == 0) goto B24;
        if (x20 != 0) goto B28;
        goto B25;

    B9:
        if (x0 == 0) goto B20;
        _ = LiveBoostRecover.BoostRecoveryMethodJewelContent.UseCrystalCount;
        if (x19 == 0) goto B20;
        // cmp w0, #0
        goto B19;

    B12:
        goto B18;

    B24:
        UnresolvedCall();
        if (x20 != 0) goto B28;

    B25:
        if (w10 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B28:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);

    B18:
        if (x19 == 0) goto B20;

    B19:
        TailCall(UnityEngine.Behaviour.set_enabled);

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetUpBoostRecoveryContents()
    {
        // Generated implementations: 2, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterJewelBehavior(/* … */);
        if (x0 == 0) goto B15;
        LiveBoostRecover.BoostRecoveryMethodItemContent.Setup(/* … */);
        if (x0 == 0) goto B15;
        LiveBoostRecover.BoostRecoveryMethodJewelContent.Setup(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B14;
        // cmp x9, x1
        if (ArmCondition.NE) goto B13;
        // cmp x9, x1
        if (ArmCondition.NE) goto B13;
        UnresolvedCall();
        if (x20 == 0) goto B15;

    B10:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B16;
        // cmp x9, x1
        if (ArmCondition.NE) goto B13;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B17;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B15:
        UnresolvedCall();

    B16:

    B17:
        TailCall(Unresolved);
    }

    private void SetUpLiveBoostConsumptionNumberSettingContent()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.LiveBoostRecover.LiveBoostConsumptionNumberSettingContent.Initialize);

    B5:
        UnresolvedCall();
    }

    public void Setup()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        UI.BoostRecoveryDialog.SetUpBoostRecoveryContents(/* … */);
        if (x0 == 0) goto B21;
        LiveBoostRecover.LiveBoostConsumptionNumberSettingContent.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B27;
        // cmp x9, x1
        if (ArmCondition.NE) goto B22;
        // cmp x9, x1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        if (x20 != 0) goto B28;
        goto B21;

    B27:
        UnresolvedCall();
        if (x20 == 0) goto B21;

    B28:
        UI.UIPartsTabGroup.SetCellViewData(/* … */);
        UI.UIPartsTabGroup.SetCellCallback(/* … */);
        UI.UIPartsTabGroup.SetupCell(/* … */);
        UI.BoostRecoveryDialog.OnLiveBoostUseContentTabChangeTab(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B21;
        if (x0 == 0) goto B21;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        if (x8 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B21;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (w8 == 0) goto B18;
        TailCall(Sekai.UI.BoostRecoveryDialog.AdRewardButtonSetup);

    B18:
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        TailCall(UnityEngine.GameObject.SetActive);

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

}
