// Sekai.Mysekai.MysekaiRecoverBoostStaminaDialog
namespace Sekai.Mysekai;

class MysekaiRecoverBoostStaminaDialog
{
    public MysekaiRecoverBoostStaminaDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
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

    private UniTask OnClickItemRecoverOK(List<UserMysekaiStaminaRecoveryConsumeResource> userMysekaiStaminaRecoveryConsumeResources)
    {
        // Async MoveNext: 1268 bytes, 73 blocks, 28 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Api.PostUserMysekaiBoostStaminaRecoveryApi..ctor x1
        // Async call: Sekai.ApiData.UserMysekaiStaminaRequest..ctor x1
        // Async call: Sekai.Mysekai.MysekaiRecoverBoostStaminaDialog.UpdateStaminaView x1
        // Async call: Sekai.Mysekai.RecoverStamina..ctor x1
        // Async call: Sekai.Mysekai.RecoverStamina.Execute x1
        // Async call: System.Enum.ToString x1
        // Generated implementations: 2, 1280 bytes total.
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

    private UniTask OnClickJewelRecoverOK()
    {
        // Async MoveNext: 1568 bytes, 90 blocks, 33 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Api.PostUserMysekaiBoostStaminaRecoveryApi..ctor x1
        // Async call: Sekai.ApiData.UserMysekaiStaminaRecoveryConsumeResource..ctor x1
        // Async call: Sekai.ApiData.UserMysekaiStaminaRequest..ctor x1
        // Async call: Sekai.Mysekai.MysekaiRecoverBoostStaminaDialog.UpdateStaminaView x1
        // Async call: Sekai.Mysekai.RecoverStamina..ctor x1
        // Async call: Sekai.Mysekai.RecoverStamina.Execute x1
        // Async call: Sekai.UI.UIPartsSelectCost.get_SliderValue x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Enum.ToString x1
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>..ctor x1
        // Generated implementations: 2, 1580 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask OnClickLiveBonusConvertBoostStaminaOK()
    {
        // Async MoveNext: 1512 bytes, 90 blocks, 33 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Api.PostUserMysekaiBoostStaminaRecoveryApi..ctor x1
        // Async call: Sekai.ApiData.UserMysekaiStaminaRecoveryConsumeResource..ctor x1
        // Async call: Sekai.ApiData.UserMysekaiStaminaRequest..ctor x1
        // Async call: Sekai.Mysekai.MysekaiRecoverBoostStaminaDialog.UpdateStaminaView x1
        // Async call: Sekai.Mysekai.RecoverStamina..ctor x1
        // Async call: Sekai.Mysekai.RecoverStamina.Execute x1
        // Async call: Sekai.UI.UIPartsSelectCost.get_SliderValue x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Enum.ToString x1
        // Generated implementations: 2, 1524 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnClickOk()
    {
        // Generated implementations: 5, 780 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B62;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B62;
        MasterDataManager.GetMasterMysekaiStaminaRecovery(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B62;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        if (w0 == 0) goto B24;
        if (x8 == 0) goto B62;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B31;
        if (w8 != 0) goto B61;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B62;
        UnresolvedCall();
        if (x0 == 0) goto B62;
        Mysekai.BoostStaminaRecoveryMethodItemContent.GetSelectingItemSendDataList(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B62;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        if ((w9 & (1UL << 0)) != 0) goto B77;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B77:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B63;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;
        UnresolvedCall();
        CallConstructor<ApiData.UserMysekaiStaminaRecoveryConsumeResource>(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x23 == 0) goto B65;
        if (x0 == 0) goto B64;
        UnresolvedCall();
        goto B13;

    B24:
        if (w8 != 0) goto B78;
        UnresolvedCall();

    B78:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B62;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B62;
        if (x0 == 0) goto B62;
        _ = UI.UIPartsSelectCost.SliderValue;
        if (x8 == 0) goto B62;
        CallConstructor<Mysekai.StaminaData>(/* … */);
        if (x20 != 0) goto B85;
        goto B62;

    B31:
        if (x8 == 0) goto B62;
        if (x0 == 0) goto B62;
        _ = UI.UIPartsSelectCost.SliderValue;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B62;
        MasterDataManager.GetMasterJewelBehavior(/* … */);
        if (x0 == 0) goto B62;
        if (x8 == 0) goto B62;
        if (w8 != 0) goto B81;
        UnresolvedCall();

    B81:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B62;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        goto B83;

    B40:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B41:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B62;
        MasterDataManager.GetMasterMysekaiStaminas(/* … */);
        if (w8 == 0) goto B45;
        if (x22 != 0) goto B49;
        goto B46;

    B45:
        UnresolvedCall();
        if (x22 != 0) goto B49;

    B46:
        if (w9 != 0) goto B48;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B49:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B62;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B62;
        if (x8 == 0) goto B62;
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        System.Math.Min(/* … */);
        if (w8 != 0) goto B82;
        UnresolvedCall();

    B82:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B62;
        ScreenManager.Show2ButtonDialog<object>(/* … */);

    B83:
        CallConstructor<Mysekai.StaminaData>(/* … */);
        if (x19 == 0) goto B62;

    B85:
        Mysekai.BoostStaminaRecoverConfirmDialog.Initialize(/* … */);

    B61:
        return;

    B62:
        UnresolvedCall();

    B63:
        UnresolvedCall();
        goto B66;

    B64:
        UnresolvedCall();
        goto B66;

    B65:
        UnresolvedCall();

    B66:
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;

    B73:
        // cmp w1, #1
        if (ArmCondition.NE) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B41;
        UnresolvedCall();

    B76:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnLiveBoostUseContentTabChangeTab(int tabIndex)
    {
        Mysekai.MysekaiRecoverBoostStaminaDialog.SetEnabledPositiveButton(/* … */);
        // cmp w20, #1
        if (ArmCondition.EQ) goto B7;
        if (w20 != 0) goto B13;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.GameObject.SetActive);

    B12:
        UnresolvedCall();

    B13:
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
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterMysekaiStaminas(/* … */);
        if (w8 == 0) goto B6;
        if (x22 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x22 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B14;
        goto B24;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;

    B14:
        if (x8 == 0) goto B24;
        // cmp w8, w21
        if (w19 == 0) goto B17;

    B16:
        goto B19;

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        // cmp w8, #0
        if (ArmCondition.LE) goto B16;

    B19:
        if (x21 == 0) goto B24;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        // cmp w19, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B24;
        // cmp w19, #0
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B24:
        UnresolvedCall();
    }

    private static void OpenBoostRecoveryDialog()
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
        TailCall(Sekai.Mysekai.MysekaiRecoverBoostStaminaDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private void SetEnabledPositiveButton(MysekaiRecoverBoostStaminaDialog.recoverContentSelectTabType tabType)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #1
        if (ArmCondition.EQ) goto B9;
        if (w20 != 0) goto B23;
        if (x0 == 0) goto B22;
        Mysekai.BoostStaminaRecoveryMethodItemContent.GetSelectingItemSendDataList(/* … */);
        if (x0 == 0) goto B14;
        if (w9 == 0) goto B26;
        if (x20 != 0) goto B30;
        goto B27;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterJewelBehavior(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        _ = UserDataManager.CurrentTotalJewel;
        if (x20 == 0) goto B22;
        if (x19 == 0) goto B22;
        // cmp w0, w8
        goto B21;

    B14:
        goto B20;

    B26:
        UnresolvedCall();
        if (x20 != 0) goto B30;

    B27:
        if (w10 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B30:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);

    B20:
        if (x19 == 0) goto B22;

    B21:
        TailCall(UnityEngine.Behaviour.set_enabled);

    B22:
        UnresolvedCall();

    B23:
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
        Mysekai.BoostStaminaRecoveryMethodItemContent.Setup(/* … */);
        if (x0 == 0) goto B15;
        Mysekai.BoostStaminaRecoveryMethodJewelContent.Setup(/* … */);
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
        TailCall(Sekai.Mysekai.ConvertLiveBonusToBoostStaminaView.Initialize);

    B5:
        UnresolvedCall();
    }

    public void Setup(Action onRecoverFinish)
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();
        Mysekai.MysekaiRecoverBoostStaminaDialog.SetUpBoostRecoveryContents(/* … */);
        if (x0 == 0) goto B14;
        Mysekai.ConvertLiveBonusToBoostStaminaView.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B10;
        // cmp x9, x1
        if (ArmCondition.NE) goto B15;
        // cmp x9, x1
        if (ArmCondition.NE) goto B15;
        UnresolvedCall();
        if (x0 != 0) goto B11;
        goto B14;

    B10:
        UnresolvedCall();
        if (x0 == 0) goto B14;

    B11:
        UI.UIPartsTabGroup.Setup(/* … */);
        Mysekai.MysekaiRecoverBoostStaminaDialog.OnLiveBoostUseContentTabChangeTab(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B14;
        TailCall(Sekai.UI.CustomIndexToggleGroup.set_SelectedIndex);

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    private void UpdateStaminaView()
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B41;

    B40:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B10;

    B4:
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
        if (w8 != 0) goto B40;

    B41:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B10;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B38;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        if (x8 == 0) goto B38;
        CallConstructor<Mysekai.StaminaData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        MasterDataManager.GetMasterMysekaiStaminas(/* … */);
        if (w9 == 0) goto B45;
        if (x1 == 0) goto B46;

    B44:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B21;
        goto B38;

    B45:
        UnresolvedCall();
        if (x1 != 0) goto B44;

    B46:
        if (w10 != 0) goto B48;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B38;

    B21:
        Mysekai.HarvestUtility.GetStaminaGageRate(/* … */);
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        Mysekai.HarvestPlayerHeadUpDisplay.RefreshStamina(/* … */);
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        Mysekai.HarvestPlayerHeadUpDisplay.UpdateStaminaGateRate(/* … */);
        // cmp w10, #1
        if (ArmCondition.LT) goto B28;
        // cmp w9, #0
        if (x8 != 0) goto B29;
        goto B38;

    B28:
        // cmp w9, #0
        if (x8 == 0) goto B38;

    B29:
        if (x0 == 0) goto B38;
        Mysekai.HarvestPlayerHeadUpDisplay.UpdateStaminaDecreaseGage(/* … */);
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B38;
        Mysekai.Site.SiteManager.GetCurrentSite(/* … */);
        if (x0 == 0) goto B35;
        // cmp w11, w10
        if (ArmCondition.LO) goto B35;
        // cmp x9, x8
        if (ArmCondition.NE) goto B35;
        Mysekai.HarvestSiteController.RefreshUI(/* … */);

    B35:
        if (x8 == 0) goto B49;
        CallIndirect(x9);

    B49:
        return;

    B38:
        UnresolvedCall();
    }

}
