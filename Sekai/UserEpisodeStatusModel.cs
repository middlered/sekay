// Sekai.UserEpisodeStatusModel
namespace Sekai;

class UserEpisodeStatusModel
{
    public UserEpisodeStatusModel(UserEpisodeStatus userEpisodeStatus)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B4;
        _ = UserEpisodeStatus.StoryType;
        if (x0 == 0) goto B3;
        _ = UserEpisodeStatus.Status;

    B3:
        return Result();

    B4:
        return Result();
    }

    public UserEpisodeStatusModel(int episodeId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        UserDataManager.GetSpecialEpisodeStatus(/* … */);
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        _ = UserEpisodeStatus.StoryType;
        if (x0 == 0) goto B6;
        _ = UserEpisodeStatus.Status;

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public int get_EpisodeId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public bool get_IsNotSkipped()
    {
        if (x8 == 0) goto B2;
        // cmp w8, #0
        return Result();

    B2:
        return Result();
    }

    public EpisodeStatus get_Status()
    {
        return Result();
    }

    public StoryType get_StoryType()
    {
        return Result();
    }

}
