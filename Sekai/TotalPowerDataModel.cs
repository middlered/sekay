// Sekai.TotalPowerDataModel
namespace Sekai;

class TotalPowerDataModel
{
    public TotalPowerDataModel(int eventId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        // cmp w20, #1
        if (ArmCondition.LT) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterEventTotalPowerLimit(/* … */);
        TailCall(Unresolved);

    B5:
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    public DeckTotalPowerView.ViewData CreateTotalPowerViewData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w20, #0
        // cmp x8, #0
        System.Int32.ToString(/* … */);
        UnresolvedCall();
        CallConstructor<DeckTotalPowerView.ViewData>(/* … */);
        return Result();
    }

    public static bool IsTotalPowerLimitEnabled(MasterEvent masterEvent, long currentTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.TimeUtility.IsWithinTime);

    B6:
        return Result();
    }

    public void UpdateDeckData(DeckView.DeckData deckData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        DeckView.DeckData.UpdateMembersDeckInfo(/* … */);
        DeckView.DeckData.UpdateData(/* … */);
        DeckView.DeckData.GetTotalPower(/* … */);
        DeckView.DeckData.GetAreaItemPower(/* … */);
        DeckView.DeckData.GetCharacterRankBonusPower(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        HonorUtility.GetTotalPowerBuff(/* … */);
        DeckView.DeckData.GetGateBonusPower(/* … */);
        DeckView.DeckData.GetFixtureBonusPower(/* … */);
        goto B7;

    B6:

    B7:
        TailCall(Sekai.TotalPowerDataModel.UpdateTotalPower);
    }

    public void UpdateTotalPower(int totalPowerWithoutLimit)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Math.Max(/* … */);
        if (x8 == 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.Math.Min(/* … */);
        // cmp w0, w8
        return;

    B8:
        return;
    }

    public bool get_IsExistsLimitMaster()
    {
        // cmp x8, #0
        return Result();
    }

    public bool get_IsTotalPowerLimited()
    {
        return Result();
    }

    public int get_TotalPower()
    {
        if (x8 == 0) goto B2;
        // cmp w8, #0
        return Result();

    B2:
        return Result();
    }

    public int get_TotalPowerWithoutLimit()
    {
        return Result();
    }

    public int get_UpperTotalPowerLimit()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    private void set_TotalPowerWithoutLimit(int value)
    {
        return;
    }

}
