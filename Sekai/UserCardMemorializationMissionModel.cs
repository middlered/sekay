// Sekai.UserCardMemorializationMissionModel
namespace Sekai;

class UserCardMemorializationMissionModel
{
    public UserCardMemorializationMissionModel(UserCardMemorializationMission userData)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public UserCardMemorializationMissionModel(int memorializationMissionId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        UserDataManager.GetUserCardMemorializationMission(/* … */);
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public int get_MemorializationMissionId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public int get_Progress()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

}
