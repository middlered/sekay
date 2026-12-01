// Sekai.Mysekai.BoostStaminaRecoverConfirmDialog
namespace Sekai.Mysekai;

class BoostStaminaRecoverConfirmDialog
{
    public BoostStaminaRecoverConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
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

    public void Initialize(StaminaData staminaData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        if (x8 == 0) goto B19;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        // fcmp s0, s1
        UnresolvedCall();
        if (x23 == 0) goto B19;
        if (x0 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B21;

    B13:
        if (w8 == 0) goto B20;
        UnresolvedCall();
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        WordingManager.GetFormat(/* … */);
        if (x22 == 0) goto B19;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B19;
        UIPartsNumberChanger.SetUp(/* … */);
        Mysekai.BoostStaminaRecoverConfirmDialog.UpdateStaminaView(/* … */);
        Mysekai.BoostStaminaRecoverConfirmDialog.UpdateStaminaView(/* … */);
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateStaminaView(MysekaiStaminaView normalView, MysekaiStaminaView boostView, CustomTextMesh warningMessage, int boostStaminaValue)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.HarvestUtility.GetStaminaData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.HarvestUtility.GetBoostStaminaStockCount(/* … */);
        CallConstructor<Mysekai.StaminaData>(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        CallConstructor<Mysekai.StaminaData>(/* … */);
        if (x21 == 0) goto B18;
        Mysekai.MysekaiStaminaView.UpdateStaminaView(/* … */);
        if (x20 == 0) goto B18;
        Mysekai.MysekaiStaminaView.UpdateStaminaView(/* … */);
        Mysekai.HarvestUtility.GetStaminaGageRate(/* … */);
        Mysekai.HarvestUtility.GetStaminaGageRate(/* … */);
        CallConstructor<Mysekai.StaminaData>(/* … */);
        Mysekai.MysekaiStaminaView.UpdateStaminaGageRate(/* … */);
        Mysekai.MysekaiStaminaView.UpdateStaminaGageRate(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterMysekaiStaminas(/* … */);
        if (w9 == 0) goto B22;
        if (x1 == 0) goto B23;

    B21:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B16;

    B15:

    B16:
        if (x19 == 0) goto B18;
        // cmp w8, w27
        UI.CustomTextMesh.SetActive(/* … */);
        return;

    B22:
        UnresolvedCall();
        if (x1 != 0) goto B21;

    B23:
        if (w10 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B15;
        goto B16;

    B18:
        UnresolvedCall();
    }

}
