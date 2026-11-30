// Sekai.LiveBoostRecover.LiveBoostConsumptionNumberSettingContent
namespace Sekai.LiveBoostRecover;

class LiveBoostConsumptionNumberSettingContent
{
    public LiveBoostConsumptionNumberSettingContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Initialize()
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
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B17;
        _ = ApplicationLocalSettings.EventBoostConsumeCount;
        LiveBoostRecover.LiveBoostConsumptionNumberSettingContent.UpdateComsumptionNum(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsSelectCost.ViewData>(/* … */);
        if (x0 == 0) goto B17;
        UI.UIPartsSelectCost.Setup(/* … */);
        _ = EventUtility.CheckPlayableInSession;
        if ((w0 & (1UL << 0)) == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B17;
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B8:
        if (w8 == 0) goto B18;
        UnresolvedCall();
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        WordingManager.GetFormat(/* … */);
        goto B15;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        WordingManager.Get(/* … */);

    B15:
        if (x19 == 0) goto B17;
        CallIndirect(x9);
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SettingBoostCount()
    {
        // cmp w8, w9
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.ApplicationLocalSettings.SaveToStorage);

    B4:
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
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterBoost(/* … */);
        if (x0 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B15;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B17;

    B7:
        if (w8 == 0) goto B16;
        UnresolvedCall();
        if (x21 == 0) goto B15;
        UI.CustomTextMesh.SetWordingText(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B15;
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B17;

    B12:
        if (w8 == 0) goto B16;
        UnresolvedCall();
        if (x19 == 0) goto B15;
        UI.CustomTextMesh.SetWordingText(/* … */);
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B26;
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B20:
        if (w8 == 0) goto B28;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;
        goto B23;
    }

}
