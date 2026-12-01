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
        if (x23 == 0) goto B37;
        if (x0 == 0) goto B37;
        MasterDataManager.GetMasterRankMatchGrade(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        MasterDataManager.GetMasterRankMatchClass(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B37;
        UnresolvedCall();
        RankLive.Data.RankLiveRewardData.CreateResource(/* … */);
        if (w8 == 0) goto B42;
        if (x1 != 0) goto B45;
        goto B16;

    B42:
        UnresolvedCall();
        if (x1 != 0) goto B45;

    B16:
        if (w9 != 0) goto B44;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B45:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B46:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();

    B47:
        UnresolvedCall();
        // cmp w27, w19
        RankMatchUtility.IsBestGrade(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B49;
        if (x21 == 0) goto B37;
        goto B52;

    B49:
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B37;
        if (x24 == 0) goto B37;
        System.String.Format(/* … */);

    B52:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B37;
        UnresolvedCall();
        // cmp w28, w8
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
        if ((w9 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B50:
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
        if (x26 == 0) goto B25;
        // cmp w8, #1
        if (x19 == 0) goto B4;
        if (ArmCondition.LT) goto B5;

    B18:
        if (x8 == 0) goto B27;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x20 == 0) goto B29;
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
        if (x8 != 0) goto B56;

    B27:
        UnresolvedCall();
        goto B32;

    B56:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x20 != 0) goto B57;

    B29:
        UnresolvedCall();
        goto B32;

    B30:
        UnresolvedCall();

    B57:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B32:
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;

    B58:
        // cmp w1, #1
        if (ArmCondition.NE) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();

    B61:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
