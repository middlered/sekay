// Sekai.Mysekai.BoostStaminaRecoveryMethodItemContent
namespace Sekai.Mysekai;

class BoostStaminaRecoveryMethodItemContent
{
    public BoostStaminaRecoveryMethodItemContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private ValueTuple<StaminaData, int> ConvertLiveBonusToBoostStamina(StaminaData staminaData, int afterBoostStaminaValue)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.HarvestUtility.GetBoostStaminaStockCount(/* … */);
        CallConstructor<Mysekai.StaminaData>(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

    protected virtual void CreateData()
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
        if (x20 != 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B23;

    B4:
        UnresolvedCall();
        if (w0 == 0) goto B7;
        // cmp w2, #1
        if (ArmCondition.LT) goto B8;
        System.Array.Clear(/* … */);
        goto B8;

    B7:

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        if (x21 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;
        goto B13;

    B24:
        UnresolvedCall();

    B12:
        // cmp w28, w8
        if (ArmCondition.GE) goto B22;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B23;
        if (x0 == 0) goto B23;
        MasterDataManager.GetMasterBoostItem(/* … */);
        if (x0 == 0) goto B12;
        if (w8 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        MasterDataManager.GetMasterMysekaiStaminaRecovery(/* … */);
        if (x0 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<UI.LiveBoostRecoverListCell.ViewData>(/* … */);
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x21 == 0) goto B23;
        UnresolvedCall();
        if (x0 != 0) goto B24;

    B23:
        UnresolvedCall();

    B22:
        return;
    }

    private int GetSelectedItemValue()
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        TailCall(System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>);
    }

    public List<SendData> GetSelectingItemSendDataList()
    {
        // Generated implementations: 1, 124 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x20 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    private void OnChangeSelectedItem()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.BoostStaminaRecoveryMethodItemContent.GetSelectedItemValue(/* … */);
        // cmp w9, w10
        // ccmp w10, w8, #4, lt
        if (x0 == 0) goto B53;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B53;
        UnityEngine.Behaviour.set_enabled(/* … */);
        // cmp w8, w9
        // cmp w8, #0
        if (x0 == 0) goto B53;
        UIPartsNumberChanger.SetUp(/* … */);
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B53;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B53;
        if (x21 == 0) goto B53;
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        goto B66;

    B13:

    B66:
        CallIndirect(x8);

    B15:
        if (x21 == 0) goto B48;
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        goto B22;

    B21:

    B22:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        if (x21 == 0) goto B50;
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B30;

    B29:

    B30:
        CallIndirect(x8);
        if (x0 == 0) goto B51;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B49;
        UI.LiveBoostRecoverListCell.SetSlider(/* … */);
        goto B15;

    B33:
        if (x21 == 0) goto B41;

    B34:
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        goto B40;

    B39:

    B40:
        CallIndirect(x8);

    B41:
        if (x20 != 0) goto B54;
        // cmp w23, #6
        if (ArmCondition.EQ) goto B44;
        if (w23 != 0) goto B47;

    B44:
        if (x8 == 0) goto B46;
        CallIndirect(x9);

    B46:
        Mysekai.BoostStaminaRecoveryMethodItemContent.UpdateBoostStaminaViewAfterConversion(/* … */);

    B47:
        return;

    B48:
        UnresolvedCall();
        goto B52;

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

    B54:
        UnresolvedCall();
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;

    B67:
        // cmp w1, #1
        if (ArmCondition.NE) goto B69;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B34;
        goto B41;

    B69:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private int OnGetItemSelectNumMax(LiveBoostRecoverListCell.ViewData data)
    {
        // Generated implementations: 2, 76 bytes total.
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
        if (x22 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B7;
        if (x22 == 0) goto B8;

    B5:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B18;
        goto B17;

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
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B17;

    B18:
        if ((w8 & (1UL << 0)) == 0) goto B20;
        if (w8 == 0) goto B16;

    B13:
        if (x8 == 0) goto B17;

    B14:
        // fcmp s1, s0
        // cmp w9, w10
        // cmp w9, w8
        return Result();

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B16:
        UnresolvedCall();
        if (x8 != 0) goto B14;

    B17:
        UnresolvedCall();
    }

    public void Setup()
    {
        // Generated implementations: 2, 432 bytes total.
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
        if (x0 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        UIPartsNumberChanger.SetUp(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterMysekaiStaminas(/* … */);
        if (w9 == 0) goto B31;
        if (x1 == 0) goto B32;

    B30:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B15;

    B14:

    B15:
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B27;
        UI.CustomTextMesh.SetText(/* … */);
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B27;
        UI.CustomTextMesh.SetText(/* … */);
        CallIndirect(x9);
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B27;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B27;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        FixedSizeReuseScroller.Refresh(/* … */);
        Mysekai.BoostStaminaRecoveryMethodItemContent.OnChangeSelectedItem(/* … */);
        if (x0 == 0) goto B27;
        UnityEngine.Behaviour.set_enabled(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B27;
        UnityEngine.Behaviour.set_enabled(/* … */);
        return;

    B31:
        UnresolvedCall();
        if (x1 != 0) goto B30;

    B32:
        if (w10 != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B14;
        goto B15;

    B27:
        UnresolvedCall();
    }

    private void UpdateBoostStaminaViewAfterConversion(int afterBoostStaminaValue)
    {
        Mysekai.HarvestUtility.GetStaminaData(/* … */);
        CallConstructor<Mysekai.StaminaData>(/* … */);
        if (x24 == 0) goto B7;
        Mysekai.MysekaiStaminaView.UpdateStaminaView(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        Mysekai.HarvestUtility.GetBoostStaminaStockCount(/* … */);
        CallConstructor<Mysekai.StaminaData>(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B7;
        Mysekai.MysekaiStaminaView.UpdateStaminaView(/* … */);
        Mysekai.HarvestUtility.GetStaminaGageRate(/* … */);
        CallConstructor<Mysekai.StaminaData>(/* … */);
        if (x24 == 0) goto B7;
        Mysekai.MysekaiStaminaView.UpdateStaminaGageRate(/* … */);
        Mysekai.HarvestUtility.GetStaminaGageRate(/* … */);
        if (x0 == 0) goto B7;
        Mysekai.MysekaiStaminaView.UpdateStaminaGageRate(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

}
