// Sekai.Mysekai.ConvertLiveBonusToBoostStaminaView
namespace Sekai.Mysekai;

class ConvertLiveBonusToBoostStaminaView
{
    public ConvertLiveBonusToBoostStaminaView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private ValueTuple<StaminaData, int> ConvertLiveBonusToBoostStamina(StaminaData staminaData, int selectLiveBonusCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterMysekaiStaminaRecovery(/* … */);
        if (x0 == 0) goto B5;
        Mysekai.HarvestUtility.GetBoostStaminaStockCount(/* … */);
        CallConstructor<Mysekai.StaminaData>(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    private UIPartsSelectCost.ViewData GetSliderViewData()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        if (x8 == 0) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterMysekaiStaminaRecovery(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterMysekaiStaminas(/* … */);
        if (w9 == 0) goto B29;
        if (x1 == 0) goto B30;

    B28:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B16;

    B14:
        if (x20 != 0) goto B33;
        goto B25;

    B29:
        UnresolvedCall();
        if (x1 != 0) goto B28;

    B30:
        if (w10 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B14;

    B16:
        if (x20 == 0) goto B25;

    B33:
        if ((w8 & (1UL << 0)) == 0) goto B23;
        if (w8 == 0) goto B24;

    B19:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;

    B34:
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        // fcmp s0, s1
        System.Math.Min(/* … */);
        System.Math.Max(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsSelectCost.ViewData>(/* … */);
        return Result();

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B24:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B34;

    B25:
        UnresolvedCall();
    }

    public void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.ConvertLiveBonusToBoostStaminaView.GetSliderViewData(/* … */);
        if (x0 == 0) goto B8;
        UI.UIPartsSelectCost.Setup(/* … */);
        if (x0 == 0) goto B8;
        UI.UIPartsSelectCost.SetSliderPositionOneValueMax(/* … */);
        if (x20 == 0) goto B8;
        Mysekai.ConvertLiveBonusToBoostStaminaView.UpdateComsumptionNum(/* … */);
        Mysekai.ConvertLiveBonusToBoostStaminaView.UpdateBoostStaminaViewAfterConversion(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        if (x19 == 0) goto B8;
        // cmp w8, #1
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        UnresolvedCall();
    }

    private void UpdateBoostStaminaViewAfterConversion(int selectLiveBonusCount)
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
        Mysekai.HarvestUtility.GetStaminaData(/* … */);
        CallConstructor<Mysekai.StaminaData>(/* … */);
        if (x23 == 0) goto B26;
        Mysekai.MysekaiStaminaView.UpdateStaminaView(/* … */);
        Mysekai.ConvertLiveBonusToBoostStaminaView.ConvertLiveBonusToBoostStamina(/* … */);
        if (x0 == 0) goto B26;
        Mysekai.MysekaiStaminaView.UpdateStaminaView(/* … */);
        Mysekai.HarvestUtility.GetStaminaGageRate(/* … */);
        CallConstructor<Mysekai.StaminaData>(/* … */);
        if (x25 == 0) goto B26;
        Mysekai.MysekaiStaminaView.UpdateStaminaGageRate(/* … */);
        Mysekai.HarvestUtility.GetStaminaGageRate(/* … */);
        if (x0 == 0) goto B26;
        Mysekai.MysekaiStaminaView.UpdateStaminaGageRate(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterMysekaiStaminas(/* … */);
        if (w9 == 0) goto B30;
        if (x1 == 0) goto B31;

    B29:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B17;

    B15:
        if (x0 != 0) goto B18;
        goto B26;

    B30:
        UnresolvedCall();
        if (x1 != 0) goto B29;

    B31:
        if (w10 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B15;

    B17:
        if (x0 == 0) goto B26;

    B18:
        // cmp w21, w20
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B26;
        // cmp w21, w20
        UI.CustomTextMesh.SetActive(/* … */);
        // cmp w21, w20
        if (ArmCondition.GT) goto B25;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x20 == 0) goto B26;
        CallIndirect(x9);
        if (x0 == 0) goto B26;
        CallIndirect(x9);

    B25:
        return;

    B26:
        UnresolvedCall();
    }

    private void UpdateComsumptionNum(int value)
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
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterMysekaiStaminaRecovery(/* … */);
        if (x0 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B19;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B21;

    B7:
        if (w8 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B21;

    B10:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B20;
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        WordingManager.GetFormat(/* … */);
        if (x21 == 0) goto B19;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        System.Math.Max(/* … */);
        if (x0 == 0) goto B19;
        UIPartsCostBeforeAfterNumber.SetUp(/* … */);
        Mysekai.ConvertLiveBonusToBoostStaminaView.UpdateBoostStaminaViewAfterConversion(/* … */);
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
    }

    public int get_SelectItemCount()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.UIPartsSelectCost.get_SliderValue);

    B5:
        UnresolvedCall();
    }

}
