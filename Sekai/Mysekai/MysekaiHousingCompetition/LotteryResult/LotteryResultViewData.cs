// Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultViewData
namespace Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult;

class LotteryResultViewData
{
    public LotteryResultViewData(MysekaiHousingCompetitionTabType tabType)
    {
        // Generated implementations: 1, 120 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B17;
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiHousingCompetition.LotteryResult.HeaderViewData>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        System.Enum.GetValues(/* … */);
        System.Linq.Enumerable.Cast<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B9:
        if (w8 == 0) goto B15;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultViewData.Refresh(/* … */);
        return Result();

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B17:
        UnresolvedCall();
    }

    public void Refresh(string backgroundImageAssetbundleFileName, string theme, string submitPeriod, string reviewPeriod, string message, MysekaiHousingCompetitionTabType tabType, LotteryResultCellData[] lotteryResultCellDataList, bool shouldEnableSearchSubmitButton, bool shouldEnableForceLotteryButton)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x25 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B5;
        Mysekai.MysekaiHousingCompetition.LotteryResult.HeaderViewData.Refresh(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B5:
        UnresolvedCall();
    }

    public void RefreshForceLotteryButton(bool shouldEnable)
    {
        return;
    }

    public void RefreshHasSubmitted(bool value)
    {
        return;
    }

    public string get_BackgroundImageAssetbundleFileName()
    {
        return Result();
    }

    public bool get_HasSubmitted()
    {
        return Result();
    }

    public LotteryResultCellData[] get_LotteryResultCellDataList()
    {
        return Result();
    }

    public string get_Message()
    {
        return Result();
    }

    public bool get_ShouldEnableForceLotteryButton()
    {
        return Result();
    }

    public bool get_ShouldEnableSearchSubmitButton()
    {
        return Result();
    }

    public bool get_ShouldShowMessage()
    {
        System.String.IsNullOrEmpty(/* … */);
        return Result();
    }

    public MysekaiHousingCompetitionTabType get_TabType()
    {
        return Result();
    }

    private void set_BackgroundImageAssetbundleFileName(string value)
    {
        TailCall(Unresolved);
    }

    private void set_HasSubmitted(bool value)
    {
        return;
    }

    private void set_LotteryResultCellDataList(LotteryResultCellData[] value)
    {
        TailCall(Unresolved);
    }

    private void set_Message(string value)
    {
        TailCall(Unresolved);
    }

    private void set_ShouldEnableForceLotteryButton(bool value)
    {
        return;
    }

    private void set_ShouldEnableSearchSubmitButton(bool value)
    {
        return;
    }

    private void set_TabType(MysekaiHousingCompetitionTabType value)
    {
        return;
    }

}
