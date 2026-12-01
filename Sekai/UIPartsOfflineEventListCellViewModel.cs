// Sekai.UIPartsOfflineEventListCellViewModel
namespace Sekai;

class UIPartsOfflineEventListCellViewModel
{
    public UIPartsOfflineEventListCellViewModel(UserOfflineEvent userOfflineEvent, int listDataIndex, DateTime targetDateTime)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private string GetBeforeEntryText()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        UserOfflineEvent.GetEntryStartAt(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.DateTime.ToString(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B12;
        if (x20 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B14;

    B8:
        if (w8 == 0) goto B13;
        UnresolvedCall();
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        WordingManager.GetFormat(/* … */);
        return Result();

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
    }

    private string GetCanEntryContinuousBuyText()
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (x8 == 0) goto B10;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B3:
        if (w8 == 0) goto B12;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TailCall(Sekai.WordingManager.GetFormat);

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B12:
        UnresolvedCall();
        goto B4;
    }

    public string GetDescriptionText()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        _ = UserOfflineEvent.OfflineEventEntryStatus;
        // cmp w0, #1
        if (ArmCondition.GT) goto B14;
        if (w0 == 0) goto B5;
        // cmp w0, #1
        if (ArmCondition.NE) goto B10;
        TailCall(Sekai.UIPartsOfflineEventListCellViewModel.GetNotApplicableText);

    B6:
        return Result();

    B14:
        // cmp w0, #2
        if (ArmCondition.EQ) goto B7;
        // cmp w0, #3
        if (ArmCondition.NE) goto B10;
        TailCall(Sekai.UIPartsOfflineEventListCellViewModel.GetCanEntryContinuousBuyText);

    B5:
        TailCall(Sekai.UIPartsOfflineEventListCellViewModel.GetEntryText);

    B7:
        TailCall(Sekai.UIPartsOfflineEventListCellViewModel.GetBeforeEntryText);

    B10:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public string GetEntryEvaluationPeriodMessage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        UserOfflineEvent.GetEntryEvaluationStartAt(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.DateTime.ToString(/* … */);
        if (x0 == 0) goto B16;
        UserOfflineEvent.GetEntryEvaluationEndAt(/* … */);
        System.DateTime.ToString(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B16;
        if (x21 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B18;

    B9:
        if (w8 == 0) goto B17;
        UnresolvedCall();
        if (x20 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B18;

    B12:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B17;
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        WordingManager.GetFormat(/* … */);
        return Result();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
    }

    private string GetEntryText()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        UserOfflineEvent.GetEntryStartAt(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.DateTime.ToString(/* … */);
        if (x0 == 0) goto B16;
        UserOfflineEvent.GetEntryEndAt(/* … */);
        System.DateTime.ToString(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B16;
        if (x21 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B18;

    B9:
        if (w8 == 0) goto B17;
        UnresolvedCall();
        if (x20 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B18;

    B12:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B17;
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        WordingManager.GetFormat(/* … */);
        return Result();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
    }

    public string GetEventName()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private string GetNotApplicableText()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x8 == 0) goto B10;
        UnresolvedCall();
        if (x19 == 0) goto B10;
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B12;

    B6:
        if (w8 == 0) goto B11;
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.GetFormat(/* … */);
        return Result();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
    }

    public string GetRequiredMonthMessage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B10;
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B12;

    B6:
        if (w8 == 0) goto B11;
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.GetFormat(/* … */);
        return Result();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
    }

    private int GetUserContinuousMonths()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        _ = UserDataManager.UserColorfulPassV2;
        if (x0 == 0) goto B5;

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public bool IsAvailableEntryEvent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (w8 == 0) goto B7;
        TimeUtility.IsWithinCurrentTime(/* … */);
        if (w0 != 0) goto B8;

    B5:
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
        TimeUtility.IsWithinCurrentTime(/* … */);
        if (w0 == 0) goto B5;

    B8:
        if (x0 == 0) goto B10;
        _ = UserOfflineEvent.OfflineEventEntryStatus;
        // cmp w0, #0
        return Result();

    B10:
        UnresolvedCall();
    }

    public int get_ListDataIndex()
    {
        return Result();
    }

    public DateTime get_TargetDateTime()
    {
        return Result();
    }

    public UserOfflineEvent get_UserOfflineEvent()
    {
        return Result();
    }

}
