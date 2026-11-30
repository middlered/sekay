// Sekai.Mysekai.MysekaiHousingCompetition.LotteryResultTabData
namespace Sekai.Mysekai.MysekaiHousingCompetition;

class LotteryResultTabData
{
    static LotteryResultTabData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #3
        if (ArmCondition.HI) goto B16;
        TailJumpIndirect(x10);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        return Result();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        return Result();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        return Result();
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #3
        if (ArmCondition.HI) goto B13;
        TailJumpIndirect(x10);
        if (w8 != 0) goto B8;
        goto B7;
        if (w8 != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        TailCall(Sekai.WordingManager.Get);
        if (w8 != 0) goto B8;
        goto B7;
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w9 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        goto B9;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:

    B9:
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
