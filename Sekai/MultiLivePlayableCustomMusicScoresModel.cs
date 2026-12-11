// Sekai.MultiLivePlayableCustomMusicScoresModel
namespace Sekai;

class MultiLivePlayableCustomMusicScoresModel
{
    public MultiLivePlayableCustomMusicScoresModel(UserMultiLivePlayableCustomMusicScoreListResponse otherPlayersResponse, int musicId, long myUserId, IEnumerable<UserCustomMusicScorePublishedResponse> myBookmarks, IEnumerable<UserCustomMusicScorePublishedResponse> myPublisheds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B6;
        if (x1 == 0) goto B6;
        if (x21 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        MultiLivePlayableCustomMusicScoresModel.BuildMyScores(/* … */);
        goto B7;

    B6:
        MultiLivePlayableCustomMusicScoresModel.BuildMyScores(/* … */);
        if (x21 == 0) goto B11;

    B7:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B9:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        MultiLivePlayableCustomMusicScoresModel.EnrichWithOfficialScores(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B9;

    B10:
        UnresolvedCall();
        return Result();

    B11:
        UnresolvedCall();
    }

    private static UserMultiLivePlayableCustomMusicScoreResponse BuildMyScores(int musicId, long myUserId, IEnumerable<UserCustomMusicScorePublishedResponse> bookmarks, IEnumerable<UserCustomMusicScorePublishedResponse> publisheds)
    {
        // Generated implementations: 1, 36 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x24 == 0) goto B74;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 != 0) goto B10;
        if (x8 == 0) goto B60;
        if ((w8 & (1UL << 0)) == 0) goto B61;

    B6:
        if (w8 == 0) goto B62;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:

    B10:
        if (x22 != 0) goto B17;
        if (x8 == 0) goto B64;
        if ((w8 & (1UL << 0)) == 0) goto B65;

    B13:
        if (w8 == 0) goto B66;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:

    B17:
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B74;
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B25;
        goto B68;

    B24:
        CallIndirect(x9);
        if (x0 == 0) goto B68;

    B25:
        goto B27;

    B26:
        if (x22 == 0) goto B68;

    B27:
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        if (x22 == 0) goto B70;
        if (x9 == 0) goto B39;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B37;

    B39:
        UnresolvedCall();
        goto B41;

    B40:

    B41:
        CallIndirect(x8);
        if (x0 == 0) goto B69;
        if (x21 == 0) goto B71;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        MultiLivePlayableCustomMusicScoresModel.ToMiniDisplay(/* … */);
        if (x20 == 0) goto B72;
        UnresolvedCall();
        goto B26;

    B46:
        if (x22 == 0) goto B54;

    B47:
        if (x9 == 0) goto B51;

    B49:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B52;
        if (ArmCondition.NE) goto B49;

    B51:
        UnresolvedCall();
        goto B53;

    B52:

    B53:
        CallIndirect(x8);

    B54:
        if (x21 != 0) goto B75;
        // cmp w23, #6
        if (ArmCondition.EQ) goto B57;
        if (w23 != 0) goto B59;

    B57:
        UnresolvedCall();
        CallConstructor<ApiData.UserMultiLivePlayableCustomMusicScoreResponse>(/* … */);
        if (x21 == 0) goto B74;
        UnresolvedCall();

    B59:
        return Result();

    B60:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B61:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B62:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B64:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B65:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B66:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B68:
        UnresolvedCall();
        goto B73;

    B69:
        UnresolvedCall();
        goto B73;

    B70:
        UnresolvedCall();
        goto B73;

    B71:
        UnresolvedCall();
        goto B73;

    B72:
        UnresolvedCall();

    B73:

    B74:
        UnresolvedCall();

    B75:
        UnresolvedCall();
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;

    B83:
        // cmp w1, #1
        if (ArmCondition.NE) goto B86;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B47;
        goto B54;

    B86:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static UserMultiLivePlayableCustomMusicScoreResponse EnrichWithOfficialScores(UserMultiLivePlayableCustomMusicScoreResponse response, int musicId)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x23 == 0) goto B51;
        if (x8 == 0) goto B45;
        if (w8 == 0) goto B45;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B51;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B9;

    B7:
        if (w8 == 0) goto B34;

    B8:
        CP.LogUtility.LogError(/* … */);

    B9:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B46;
        MasterDataManager.GetMasterCustomMusicScoreOfficialCreatorByScoreId(/* … */);
        if (x0 == 0) goto B25;
        // cmp w8, w21
        if (ArmCondition.NE) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        MasterDataManager.GetMasterCustomMusicScoreOfficialCreatorProfile(/* … */);
        UnresolvedCall();
        CallConstructor<ApiData.UserCustomMusicScoreMiniDisplay>(/* … */);
        if (x23 == 0) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B22;
        if (x1 != 0) goto B72;

    B22:

    B72:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B48;
        UnresolvedCall();
        goto B9;

    B25:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B29;
        goto B30;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B30;

    B29:
        UnresolvedCall();

    B30:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        goto B7;

    B34:
        UnresolvedCall();
        goto B8;

    B35:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B70;

    B36:
        // cmp w19, #0xa
        if (ArmCondition.EQ) goto B38;
        if (w19 != 0) goto B45;

    B38:
        if (x20 == 0) goto B51;
        if (w8 == 0) goto B45;
        if (x22 != 0) goto B42;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B42:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B51;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        UnresolvedCall();
        CallConstructor<ApiData.UserMultiLivePlayableCustomMusicScoreResponse>(/* … */);
        if (x20 == 0) goto B51;
        UnresolvedCall();
        UnresolvedCall();

    B45:
        return Result();

    B46:
        UnresolvedCall();
        goto B50;

    B47:
        UnresolvedCall();
        goto B50;

    B48:
        UnresolvedCall();
        goto B50;

    B49:
        UnresolvedCall();

    B50:

    B51:
        UnresolvedCall();
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;

    B68:
        // cmp w1, #1
        if (ArmCondition.NE) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B36;

    B70:
        UnresolvedCall();

    B71:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public UserCustomMusicScoreMiniDisplay FindScore(string customMusicScoreId)
    {
        // Generated implementations: 1, 36 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B7;

    B5:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);

    B6:
        if (x20 != 0) goto B18;

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B20;
        if (x20 == 0) goto B6;
        if (x21 != 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        goto B5;

    B17:

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B19:
        return Result();

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        goto B26;
        goto B26;
        goto B26;
        goto B26;
        goto B26;

    B26:
        // cmp w1, #1
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B29;
        goto B19;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RemoveScore(string customMusicScoreId)
    {
        // Generated implementations: 1, 36 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B5:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B18;
        if (x20 == 0) goto B6;
        if (x21 != 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        goto B5;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        goto B24;
        goto B24;
        goto B24;
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B17;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static UserCustomMusicScoreMiniDisplay ToMiniDisplay(UserCustomMusicScorePublishedResponse published)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<ApiData.UserCustomMusicScoreMiniDisplay>(/* … */);
        if (x20 == 0) goto B11;
        if (x19 == 0) goto B11;
        UnresolvedCall();
        if (x8 == 0) goto B6;
        goto B12;

    B6:

    B12:
        UnresolvedCall();
        _ = ApiData.UserCustomMusicScorePublishedResponse.ResolvedUserName;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B9;
        goto B10;

    B9:

    B10:
        UnresolvedCall();
        return Result();

    B11:
        UnresolvedCall();
    }

    public List<UserMultiLivePlayableCustomMusicScoreResponse> get_AllPlayableScores()
    {
        return Result();
    }

}
