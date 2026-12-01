// Sekai.Service.CustomMusicScorePublishedListResult
namespace Sekai.Service;

class CustomMusicScorePublishedListResult
{
    public CustomMusicScorePublishedListResult(CustomMusicScorePublishedSearchListResponse response)
    {
        CallConstructor<System.Object>(/* … */);
        Service.CustomMusicScorePublishedListResult.BuildMergedList(/* … */);
        TailCall(Unresolved);
    }

    private static IReadOnlyList<UserCustomMusicScorePublishedResponse> BuildMergedList(CustomMusicScorePublishedSearchListResponse response)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B43;
        if (x1 == 0) goto B6;
        if (x19 == 0) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);

    B6:
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B23;

    B9:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B13:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        Service.CustomMusicScorePublishedListResult.ConvertOfficialToUserResponse(/* … */);
        if (x1 == 0) goto B9;
        UnresolvedCall();
        goto B9;

    B17:
        if ((w9 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B20:
        if ((w9 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        Service.CustomMusicScorePublishedListResult.ConvertOfficialToUserResponse(/* … */);
        if (x0 != 0) goto B42;

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B17;

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B25:
        if (w8 == 0) goto B29;
        if (x1 == 0) goto B30;

    B27:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B33;
        goto B41;

    B29:
        UnresolvedCall();
        if (x1 != 0) goto B27;

    B30:
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B41;

    B33:
        if (w8 == 0) goto B36;
        if (x1 != 0) goto B40;
        goto B37;

    B36:
        UnresolvedCall();
        if (x1 != 0) goto B40;

    B37:
        if (w9 != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B40:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);

    B41:
        return Result();

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;

    B50:
        // cmp w1, #1
        if (ArmCondition.NE) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B25;
        UnresolvedCall();

    B53:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static UserCustomMusicScorePublishedResponse ConvertOfficialToUserResponse(CustomMusicScoreOfficialCreatorPublishedResponse official)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x19 == 0) goto B25;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterCustomMusicScoreOfficialCreatorByScoreId(/* … */);
        if (x0 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterCustomMusicScoreOfficialCreatorProfile(/* … */);
        UnresolvedCall();
        CallConstructor<ApiData.UserCustomMusicScorePublishedResponse>(/* … */);
        if (x21 == 0) goto B25;
        UnresolvedCall();
        if (x22 == 0) goto B9;
        if (x1 != 0) goto B10;

    B9:

    B10:
        UnresolvedCall();
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<ApiData.UserCustomMusicScoreInfo>(/* … */);
        if (x19 == 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B20;

    B12:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B14:
        if (w8 == 0) goto B23;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        CP.LogUtility.LogError(/* … */);

    B20:
        return Result();

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B25:
        UnresolvedCall();
    }

    public IReadOnlyList<UserCustomMusicScorePublishedResponse> get_MergedList()
    {
        return Result();
    }

}
