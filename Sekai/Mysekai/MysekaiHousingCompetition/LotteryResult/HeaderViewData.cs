// Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.HeaderViewData
namespace Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult;

class HeaderViewData
{
    public HeaderViewData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void Refresh(string theme, string submitPeriod, string reviewPeriod)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public string get_ReviewPeriod()
    {
        return Result();
    }

    public bool get_ShouldShowPeriod()
    {
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        return Result();
    }

    public bool get_ShouldShowTheme()
    {
        System.String.IsNullOrEmpty(/* … */);
        return Result();
    }

    public string get_SubmitPeriod()
    {
        return Result();
    }

    public string get_Theme()
    {
        return Result();
    }

    private void set_ReviewPeriod(string value)
    {
        TailCall(Unresolved);
    }

    private void set_SubmitPeriod(string value)
    {
        TailCall(Unresolved);
    }

    private void set_Theme(string value)
    {
        TailCall(Unresolved);
    }

}
