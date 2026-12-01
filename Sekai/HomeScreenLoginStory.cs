// Sekai.HomeScreenLoginStory
namespace Sekai;

class HomeScreenLoginStory
{
    public HomeScreenLoginStory(MasterSpecialStoryEpisode specialStoryEpisode, bool isReplayEpisode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<UserEpisodeStatusModel>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B5;
        ReleaseConditionUtility.IsClear(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    public static HomeScreenLoginStory[] CreateHomeScreenLoginStories(bool isReplayEpisode)
    {
        // Generated implementations: 6, 316 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B41;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        MasterDataManager.GetPublishingMasterSpecialStories(/* … */);
        if (x0 == 0) goto B40;
        if (w9 == 0) goto B44;
        if (x20 != 0) goto B48;
        goto B45;

    B44:
        UnresolvedCall();
        if (x20 != 0) goto B48;

    B45:
        if (w10 != 0) goto B47;
        UnresolvedCall();

    B47:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B48:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B15;
        if (x21 != 0) goto B19;
        goto B16;

    B15:
        UnresolvedCall();
        if (x21 != 0) goto B19;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B19:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B22;
        if (x21 != 0) goto B26;
        goto B23;

    B22:
        UnresolvedCall();
        if (x21 != 0) goto B26;

    B23:
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B26:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        if (x21 != 0) goto B32;
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B32:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        if (x20 != 0) goto B38;
        if (w9 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B38:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B40;
        return Result();

    B40:
        TailCall(Unresolved);

    B41:
        UnresolvedCall();
    }

    public bool get_IsAlreadyRead()
    {
        if (x8 == 0) goto B5;
        // cmp w8, #3
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_IsReleased()
    {
        return Result();
    }

    public bool get_IsReplayEpisode()
    {
        return Result();
    }

    public MasterSpecialStoryEpisode get_SpecialStoryEpisode()
    {
        return Result();
    }

}
