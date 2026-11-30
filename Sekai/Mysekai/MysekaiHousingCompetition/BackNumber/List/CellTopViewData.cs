// Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.List.CellTopViewData
namespace Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.List;

class CellTopViewData
{
    public CellTopViewData(string theme, Color themeColor, string year, string month, string thumbnailPath)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public T LoadResource<T>(string name)
    {
        if (x8 == 0) goto B3;
        if (x20 == 0) goto B4;

    B2:
        UnresolvedCall();
        TailJumpIndirect(x3);

    B3:
        UnresolvedCall();
        if (x20 != 0) goto B2;

    B4:
        return Result();
    }

    public void SetAssetBundleLoader(AssetBundleLoader assetBundleLoader)
    {
        TailCall(Unresolved);
    }

}
