// Sekai.HomeUtility
namespace Sekai;

class HomeUtility
{
    public HomeUtility()
    {
        TailCall(System.Object..ctor);
    }

    private static void AddAutoExchangeMusicVocal(List<RefreshableType> refreshableTypes)
    {
        // Generated implementations: 1, 160 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        if (w8 == 0) goto B7;
        if (x21 == 0) goto B8;

    B5:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B11;

    B6:
        return;

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B5;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B6;

    B11:
        if (x19 == 0) goto B13;
        UnresolvedCall();
        return;

    B13:
        UnresolvedCall();
    }

    private static void AddEventMissionExpiredReward(List<RefreshableType> refreshableTypes, RefreshableType[] userRefreshableTypes)
    {
        // Generated implementations: 2, 104 bytes total.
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        UserDataManager.GetMissionStatusMap(/* … */);
        if (x0 == 0) goto B24;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x22 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if (w8 != 0) goto B21;
        goto B23;

    B13:
        if (w8 == 0) goto B16;
        if (x22 != 0) goto B20;
        goto B17;

    B16:
        UnresolvedCall();
        if (x22 != 0) goto B20;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B20:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B23;

    B21:
        if (x19 == 0) goto B24;
        UnresolvedCall();

    B23:
        return;

    B24:
        UnresolvedCall();
    }

    private static void AddFriendInvitationMissionReward(List<RefreshableType> refreshableTypes, RefreshableType[] userRefreshableTypes)
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (w8 == 0) goto B17;
        if (x21 == 0) goto B7;

    B16:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B11;

    B13:
        return;

    B17:
        UnresolvedCall();
        if (x21 != 0) goto B16;

    B7:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B13;

    B11:
        if (x19 == 0) goto B14;
        UnresolvedCall();
        return;

    B14:
        UnresolvedCall();
    }

    private static void AddGachaConvertCeilItem(List<RefreshableType> refreshableTypes)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        UserDataManager.GetGachaCeilItems(/* … */);
        if (x0 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        goto B9;

    B8:
        // cmp w22, w8
        if (ArmCondition.GE) goto B17;

    B9:
        if (x21 == 0) goto B18;
        // cmp w9, #1
        if (ArmCondition.LT) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterGachaCeilItem(/* … */);
        if (x0 == 0) goto B17;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TimeUtility.GetCurrentTimestamp(/* … */);
        TimeUtility.IsPassedTime(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        goto B8;

    B15:
        if (x19 == 0) goto B18;
        UnresolvedCall();

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    public static HashSet<int> CollectOwnedAutoExchangeMusicVocalIds(UserObtainedMaterialAutoExchangeMusicVocal[] exchanges)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;
        if (x23 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LT) goto B27;
        goto B7;

    B6:
        // cmp w27, w8
        if (ArmCondition.GE) goto B27;

    B7:
        if (x22 == 0) goto B26;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x28 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;
        goto B14;

    B12:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B13:
        // cmp w22, w8
        if (ArmCondition.GE) goto B6;

    B14:
        if (x24 == 0) goto B26;
        _ = UserResource.ResourceType;
        // cmp w0, #5
        if (ArmCondition.NE) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterMusicVocal(/* … */);
        if (x0 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        UserDataManager.GetUserMusicVocals(/* … */);
        if (w9 == 0) goto B29;
        MusicUtility.IsOwnedMusicVocal(/* … */);
        if (w0 == 0) goto B13;
        goto B25;

    B29:
        UnresolvedCall();
        MusicUtility.IsOwnedMusicVocal(/* … */);
        if (w0 == 0) goto B13;

    B25:
        if (x0 != 0) goto B12;

    B26:
        UnresolvedCall();

    B27:
        return Result();
    }

    public static List<RefreshableType> GetHomeAPIRefreshableTypes()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        HomeUtility.AddGachaConvertCeilItem(/* … */);
        HomeUtility.AddEventMissionExpiredReward(/* … */);
        if (x19 == 0) goto B18;
        UnresolvedCall();
        HomeUtility.AddFriendInvitationMissionReward(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        UnresolvedCall();
        UnresolvedCall();

    B21:
        HomeUtility.AddAutoExchangeMusicVocal(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x9 == 0) goto B18;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B25:
        if (x8 != 0) goto B29;
        goto B18;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B28:
        UnresolvedCall();
        if (x8 == 0) goto B18;

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B31;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B18:
        UnresolvedCall();
    }

    public static UniTask<APICore<UserHomeRefreshRequest, UserHomeRefreshResponse>> GetUserHomeRefreshRequestAsync(List<RefreshableType> refreshableTypes)
    {
        // Async MoveNext: 1476 bytes, 72 blocks, 25 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.PutUserHomeRefreshAPI..ctor x1
        // Async call: System.Action..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 5, 1696 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static bool IsOwnedMusicVocal(int musicVocalId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterMusicVocal(/* … */);
        if (x0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        UserDataManager.GetUserMusicVocals(/* … */);
        if (w9 == 0) goto B11;
        TailCall(Sekai.MusicUtility.IsOwnedMusicVocal);

    B7:
        return Result();

    B11:
        UnresolvedCall();
        TailCall(Sekai.MusicUtility.IsOwnedMusicVocal);

    B9:
        UnresolvedCall();
    }

}
