// Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.PageHeaderViewData
namespace Sekai.Mysekai.MysekaiHousingCompetition.BackNumber;

class PageHeaderViewData
{
    static PageHeaderViewData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        TailCall(Unresolved);
    }

    public PageHeaderViewData(AssetBundleLoader assetBundleLoader)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public Texture2D LoadIconTexture()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x19 == 0) goto B6;

    B3:
        UnresolvedCall();
        TailJumpIndirect(x3);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x19 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void SetTitle(string value)
    {
        TailCall(Unresolved);
    }

    public string get_Title()
    {
        return Result();
    }

    private void set_Title(string value)
    {
        TailCall(Unresolved);
    }

}
