// Sekai.RankLive.Data.RankLiveRewardData
namespace Sekai.RankLive.Data;

class RankLiveRewardData
{
    public RankLiveRewardData()
    {
        TailCall(System.Object..ctor);
    }

    public static List<RankLiveRewardData.Setting> Create(MasterRankMatchSeason master)
    {
        // Generated implementations: 1, 88 bytes total.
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
        if (x20 == 0) goto B37;
        if (x9 == 0) goto B37;
        // cmp w8, #1
        if (ArmCondition.LT) goto B36;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B37;
        if (x0 == 0) goto B37;
        MasterDataManager.GetMasterRankMatchTier(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x25 == 0) goto B37;
        if (x0 == 0) goto B37;
        MasterDataManager.GetMasterRankMatchGrade(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        MasterDataManager.GetMasterRankMatchClass(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B37;
        UnresolvedCall();
        RankLive.Data.RankLiveRewardData.CreateResource(/* … */);
        if (w8 == 0) goto B15;
        if (x27 != 0) goto B19;
        goto B16;

    B15:
        UnresolvedCall();
        if (x27 != 0) goto B19;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B19:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        // cmp w28, w19
        // ccmp w8, #0, #4, eq
        RankMatchUtility.IsBestGrade(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if (x23 == 0) goto B37;
        goto B34;

    B29:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        WordingManager.Get(/* … */);
        if (x23 == 0) goto B37;
        if (x26 == 0) goto B37;
        System.String.Format(/* … */);

    B34:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B37;
        UnresolvedCall();
        // cmp w21, w8
        if (ArmCondition.LT) goto B6;

    B36:
        return Result();

    B37:
        UnresolvedCall();
    }

    private static List<RankLiveRewardData.Setting.ResourceData> CreateResource(List<int> rewards)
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B5;

    B4:
        if (ArmCondition.GE) goto B26;

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B5;
        MasterResourceBox.IsExistDetails(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        if (x28 == 0) goto B25;
        // cmp w8, #1
        if (x19 == 0) goto B4;
        if (ArmCondition.LT) goto B5;

    B18:
        if (x8 == 0) goto B27;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x21 == 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w27, w8
        if (ArmCondition.LT) goto B18;
        goto B5;

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B23:
        return Result();

    B24:
        UnresolvedCall();
        goto B32;

    B25:
        UnresolvedCall();
        goto B32;

    B26:
        if (x8 != 0) goto B28;

    B27:
        UnresolvedCall();
        goto B32;

    B28:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x21 != 0) goto B31;

    B29:
        UnresolvedCall();
        goto B32;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B32:
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;

    B46:
        // cmp w1, #1
        if (ArmCondition.NE) goto B49;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
