// Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.BackNumberViewData
namespace Sekai.Mysekai.MysekaiHousingCompetition.BackNumber;

class BackNumberViewData
{
    public BackNumberViewData(BackNumberTopViewData topViewData, BackNumberListViewData listViewData, BackNumberDisplayType displayType, AssetBundleLoader assetBundleLoader)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public T LoadResource<T>(string name)
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        UnresolvedCall();
        TailJumpIndirect(x3);

    B4:
        UnresolvedCall();
    }

    public void SetDisplayType(BackNumberDisplayType displayType)
    {
        return;
    }

    public BackNumberDisplayType get_DisplayType()
    {
        return Result();
    }

    private void set_DisplayType(BackNumberDisplayType value)
    {
        return;
    }

}
