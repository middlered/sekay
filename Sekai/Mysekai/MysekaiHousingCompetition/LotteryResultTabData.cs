// Sekai.Mysekai.MysekaiHousingCompetition.LotteryResultTabData
namespace Sekai.Mysekai.MysekaiHousingCompetition;

class LotteryResultTabData
{
    static LotteryResultTabData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public LotteryResultTabData(MysekaiHousingCompetitionTabType tabType, bool isSelected)
    {
        CallConstructor<System.Object>(/* … */);
        Mysekai.MysekaiHousingCompetition.LotteryResultTabData.GetIconFileName(/* … */);
        UnresolvedCall();

    B1:
        Mysekai.MysekaiHousingCompetition.LotteryResultTabData.GetTitleName(/* … */);
        UnresolvedCall();
        return Result();
        // cmp w1, #1
        if (ArmCondition.NE) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        goto B15;
        UnresolvedCall();
        goto B16;
        // cmp w1, #1
        if (ArmCondition.NE) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B1;

    B14:
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Dispose()
    {
        return;
    }

    private string GetIconFileName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        // cmp w8, #1
        if (ArmCondition.GT) goto B20;
        if (w8 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        return Result();

    B20:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B13;
        // cmp w8, #3
        if (ArmCondition.NE) goto B16;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        return Result();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        return Result();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        return Result();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private string GetTitleName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        // cmp w8, #1
        if (ArmCondition.GT) goto B19;
        if (w8 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        if (w8 != 0) goto B8;
        goto B7;

    B19:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B9;
        // cmp w8, #3
        if (ArmCondition.NE) goto B13;
        if (w8 != 0) goto B8;
        goto B7;

    B6:
        if (w8 != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        TailCall(Sekai.WordingManager.Get);

    B9:
        if (w8 != 0) goto B8;
        goto B7;

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RefreshSelected(bool isSelected)
    {
        return;
    }

    public Color get_BaseImageColor()
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        // cmp w19, #0
        return Result();
    }

    public Color get_IconImageColor()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        return Result();
    }

    public bool get_IsSelected()
    {
        return Result();
    }

    public Color get_TitleTextImageColor()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        return Result();
    }

    private void set_IsSelected(bool value)
    {
        return;
    }

}
