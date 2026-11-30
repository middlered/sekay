// Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.BackNumberTopCellData
namespace Sekai.Mysekai.MysekaiHousingCompetition.BackNumber;

class BackNumberTopCellData
{
    public BackNumberTopCellData(AssetBundleLoader assetBundleLoader, int id, string theme, int startYear, int startMonth, string thumbnailPath, MysekaiHousingCompetitionBackNumberStatus status, bool shouldShowNewArrival, long newArrivalAt)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.TimestampToDateTime(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.DateTime.ToString(/* … */);
        if (x21 == 0) goto B13;
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B15;

    B9:
        if (w8 == 0) goto B14;
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        WordingManager.GetFormat(/* … */);
        UnresolvedCall();
        return Result();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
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

}
