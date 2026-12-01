// Sekai.Service.LimitedTimeMusicService
namespace Sekai.Service;

class LimitedTimeMusicService
{
    public LimitedTimeMusicService()
    {
        TailCall(System.Object..ctor);
    }

    public bool ExistsOpenedLimitedTimeMusic(int musicId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        Service.LimitedTimeMusicService.GetOpenedLimitedTimeMusicIds(/* … */);
        if (x0 == 0) goto B7;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);

    B7:
        return Result();
    }

    public MusicDifficulty GetMusicDifficulty(MusicDifficulty difficulty, IReadOnlyList<int> musicIds)
    {
        // Generated implementations: 4, 228 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B30;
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

    B30:
        UnresolvedCall();
        CallConstructor<Service.LimitedTimeMusicService.<>c__DisplayClass3_0>(/* … */);
        if (x19 == 0) goto B27;
        if (w8 == 0) goto B6;
        if (x21 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x21 != 0) goto B16;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        CP.IEnumerableExtensions.Distinct<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B18;
        goto B26;

    B18:
        if (w8 == 0) goto B21;
        if (x19 != 0) goto B25;
        goto B22;

    B21:
        UnresolvedCall();
        if (x19 != 0) goto B25;

    B22:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B25:
        System.Linq.Enumerable.Min<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B26:
        return Result();

    B27:
        UnresolvedCall();
    }

    public IReadOnlyList<int> GetOpenedCollaborationLimitedTimeMusics(DateTime dateTime)
    {
        // Generated implementations: 2, 56 bytes total.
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

    B2:
        Service.LimitedTimeMusicService.GetOpenedLimitedTimeMusics(/* … */);
        if (x0 == 0) goto B18;
        if (w9 == 0) goto B21;
        if (x19 != 0) goto B25;
        goto B22;

    B21:
        UnresolvedCall();
        if (x19 != 0) goto B25;

    B22:
        if (w10 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B25:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x20 != 0) goto B26;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B26:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B18;
        return Result();

    B18:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

    public IReadOnlyList<int> GetOpenedLimitedTimeMusicIds(DateTime dateTime)
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B29:
        Service.LimitedTimeMusicService.GetOpenedLimitedTimeMusics(/* … */);
        if (x0 == 0) goto B21;
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        if (x19 != 0) goto B36;
        if (w10 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B36:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B21:
        return Result();
    }

    private IReadOnlyList<MasterLimitedTimeMusic> GetOpenedLimitedTimeMusics(DateTime dateTime)
    {
        // Generated implementations: 1, 128 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<Service.LimitedTimeMusicService.<>c__DisplayClass4_0>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.DateTime.op_Equality(/* … */);
        if (w0 != 0) goto B8;
        if (w8 == 0) goto B11;

    B6:
        TimeUtility.DateTimeToTimestamp(/* … */);
        if (x19 != 0) goto B12;
        goto B16;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 != 0) goto B6;

    B11:
        UnresolvedCall();
        TimeUtility.DateTimeToTimestamp(/* … */);
        if (x19 == 0) goto B16;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        MasterDataManager.GetAllMasterLimitedTimeMusics(/* … */);
        if (x0 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B15:
        return Result();

    B16:
        UnresolvedCall();
    }

}
