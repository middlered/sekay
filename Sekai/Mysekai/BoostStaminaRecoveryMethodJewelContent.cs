// Sekai.Mysekai.BoostStaminaRecoveryMethodJewelContent
namespace Sekai.Mysekai;

class BoostStaminaRecoveryMethodJewelContent
{
    public BoostStaminaRecoveryMethodJewelContent()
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

    private void OnClickSpecifiedCommercialTransactionLawArticle12()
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
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        return;

    B8:
        UnresolvedCall();
    }

    private void OnEndEditField(string text)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Int32.TryParse(/* … */);
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B12;
        _ = UI.UIPartsSelectCost.SliderMinValue;
        if (x0 == 0) goto B12;
        _ = UI.UIPartsSelectCost.SliderMaxValue;
        // cmp w21, w0
        // cmp w21, w20
        if (x0 == 0) goto B12;
        _ = UI.UIPartsSelectCost.SliderMinValue;
        if (x0 == 0) goto B12;
        _ = UI.UIPartsSelectCost.SliderMaxValue;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsSelectCost.ViewData>(/* … */);
        if (x0 == 0) goto B12;
        UI.UIPartsSelectCost.Setup(/* … */);
        goto B11;

    B9:
        if (x0 == 0) goto B12;
        _ = UI.UIPartsSelectCost.SliderValue;

    B11:
        Mysekai.BoostStaminaRecoveryMethodJewelContent.UpdateView(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    public void Setup(MasterJewelBehavior master)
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

    B2:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        _ = UserDataManager.CurrentTotalJewel;
        if (w0 == 0) goto B7;
        if (x20 == 0) goto B29;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B8;
        goto B29;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;

    B8:
        MasterDataManager.GetMasterMysekaiStaminas(/* … */);
        if (w8 == 0) goto B11;
        if (x21 != 0) goto B15;
        goto B12;

    B11:
        UnresolvedCall();
        if (x21 != 0) goto B15;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B19;
        goto B29;

    B18:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;

    B19:
        if (x8 == 0) goto B29;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        MasterDataManager.GetMasterMysekaiStaminaRecovery(/* … */);
        if (x0 == 0) goto B29;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        // fcmp s0, s1
        // cmp w24, w8
        // cmp w8, #1
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsSelectCost.ViewData>(/* … */);
        if (x0 == 0) goto B29;
        UI.UIPartsSelectCost.Setup(/* … */);
        if (x0 == 0) goto B29;
        UI.UIPartsSelectCost.SetSliderPositionOneValueMax(/* … */);
        Mysekai.BoostStaminaRecoveryMethodJewelContent.UpdateView(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        return;

    B29:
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

    private void UpdateView(int slideValue)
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B50;
        if (x8 == 0) goto B50;
        if (x8 == 0) goto B50;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B50;
        if (x8 == 0) goto B50;
        if (x8 == 0) goto B50;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B50;
        if (x8 == 0) goto B50;
        if (x9 == 0) goto B50;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B50;
        MasterDataManager.GetMasterMysekaiStaminaRecovery(/* … */);
        if (x8 == 0) goto B50;
        if (x0 == 0) goto B50;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B50;
        MasterDataManager.GetMasterMysekaiStaminas(/* … */);
        if (w8 == 0) goto B18;
        if (x23 != 0) goto B22;
        goto B19;

    B18:
        UnresolvedCall();
        if (x23 != 0) goto B22;

    B19:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B22:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B25;
        if (x0 != 0) goto B26;
        goto B50;

    B25:
        if (x0 == 0) goto B50;

    B26:
        // cmp w21, w25
        // ccmp w25, w20, #4, lt
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w20, w25
        // cmp w20, #1
        if (x0 == 0) goto B50;
        UIPartsNumberChanger.SetUp(/* … */);
        if (x8 == 0) goto B50;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x23 == 0) goto B50;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x23 == 0) goto B50;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B50;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B50;
        UnityEngine.GameObject.SetActive(/* … */);
        System.Int32.ToString(/* … */);
        if (x23 == 0) goto B50;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B50;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B50;
        // cmp w22, w25
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B50;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B50;
        // cmp w20, #0
        // ccmp w21, w25, #8, lt
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B50;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B50;
        MasterDataManager.GetMasterMysekaiStaminaRecovery(/* … */);
        if (x0 == 0) goto B50;
        if (w8 == 0) goto B48;
        if (w8 == 0) goto B49;

    B44:
        // fcmp s0, s1
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x0 == 0) goto B50;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B47;
        CallIndirect(x9);

    B47:
        Mysekai.BoostStaminaRecoveryMethodJewelContent.UpdateBoostStaminaViewAfterConversion(/* … */);
        return;

    B48:
        UnresolvedCall();
        if (w8 != 0) goto B44;

    B49:
        UnresolvedCall();
        goto B44;

    B50:
        UnresolvedCall();
    }

    public int get_UseCrystalCount()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.UIPartsSelectCost.get_SliderValue);

    B2:
        UnresolvedCall();
    }

}
