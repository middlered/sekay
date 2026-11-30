// Sekai.UserMysekaiHousingCompetitionDataModel
namespace Sekai;

class UserMysekaiHousingCompetitionDataModel
{
    public UserMysekaiHousingCompetitionDataModel(int mysekaiHousingCompetitionId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        UserDataManager.GetMysekaiHousingCompetition(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public string get_Comment()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public bool get_IsValid()
    {
        // cmp x8, #0
        return Result();
    }

    public string get_Name()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public string get_SearchId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public string get_ThumbnailPath()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

}
