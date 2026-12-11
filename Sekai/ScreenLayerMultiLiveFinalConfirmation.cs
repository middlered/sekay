// Sekai.ScreenLayerMultiLiveFinalConfirmation
namespace Sekai;

class ScreenLayerMultiLiveFinalConfirmation
{
    public ScreenLayerMultiLiveFinalConfirmation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private static IReadOnlyDictionary<string, UserCustomMusicScorePublishedResponse> BuildPublishedScoreDic()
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B57;
        UserDataManager.GetUserCustomMusicScoreBookmarksAsPublished(/* … */);
        if (x0 == 0) goto B57;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x9);

    B11:
        if (x20 == 0) goto B53;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if (x20 == 0) goto B55;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if (x0 == 0) goto B56;
        if (x19 == 0) goto B54;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryAdd(/* … */);
        goto B11;

    B29:
        if (x21 == 0) goto B37;

    B30:
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B36;

    B35:

    B36:
        CallIndirect(x8);

    B37:
        if (x20 != 0) goto B74;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B57;
        if (x0 == 0) goto B52;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B50;

    B42:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B51;
        if ((w9 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B47;
        goto B48;

    B46:
        if ((w9 & (1UL << 0)) != 0) goto B48;

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
        UnresolvedCall();
        if (x2 == 0) goto B64;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryAdd(/* … */);
        goto B42;

    B50:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B58;

    B51:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B52:
        return Result();

    B53:
        UnresolvedCall();
        goto B66;

    B54:
        UnresolvedCall();
        goto B66;

    B55:
        UnresolvedCall();
        goto B66;

    B56:
        UnresolvedCall();
        goto B66;

    B57:
        UnresolvedCall();

    B58:
        if ((w9 & (1UL << 0)) != 0) goto B60;
        UnresolvedCall();
        goto B61;

    B60:

    B61:
        if ((w9 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();

    B63:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B65;

    B64:
        UnresolvedCall();
        goto B66;

    B65:
        UnresolvedCall();

    B66:
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;

    B72:
        // cmp w1, #1
        if (ArmCondition.NE) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B52;

    B74:
        UnresolvedCall();

    B75:
        UnresolvedCall();
        goto B86;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;

    B82:
        // cmp w1, #1
        if (ArmCondition.NE) goto B85;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B30;
        goto B37;

    B85:
        UnresolvedCall();

    B86:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ClearCustomScoreDictionary()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear);

    B4:
        return;
    }

    private void CloseDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B3:
        if (w8 == 0) goto B20;

    B14:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;

    B15:
        if (w8 == 0) goto B23;

    B16:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B24;

    B17:
        if (w9 == 0) goto B26;

    B18:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B5:
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B9:
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (w8 != 0) goto B14;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B21:
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (w8 != 0) goto B16;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B24:
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (w9 != 0) goto B18;

    B26:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private ConfirmCustomRoomMusicScoreCellViewData CreateConfirmCellViewData(PlayerInfo playerInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        CallConstructor<CardThumbnailViewDataBase>(/* … */);

    B4:
        ScreenLayerMultiLiveFinalConfirmation.CreateHonorInfos(/* … */);
        UnresolvedCall();
        CallConstructor<Dialog.ConfirmCustomRoomMusicScoreCellViewData>(/* … */);
        if (x22 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B6:
        UnresolvedCall();
    }

    private static HonorInfo[] CreateHonorInfos(PlayerInfo member)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B29;
        if (x22 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<UserProfileHonor>(/* … */);
        if (x21 == 0) goto B31;
        UnresolvedCall();
        CallConstructor<UserHonorMission>(/* … */);
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x22 == 0) goto B31;
        UnresolvedCall();
        CallConstructor<Honor.HonorInfo>(/* … */);
        if (x20 == 0) goto B31;
        UnresolvedCall();
        if (x8 == 0) goto B31;

    B10:
        if (x9 == 0) goto B29;
        if (x20 == 0) goto B21;
        goto B14;

    B13:
        if (x8 == 0) goto B31;

    B14:
        if (x9 == 0) goto B31;
        // cmp x24, x10
        if (ArmCondition.GE) goto B29;
        if (x21 == 0) goto B13;
        // cmp w9, #1
        if (ArmCondition.LT) goto B13;
        UnresolvedCall();
        CallConstructor<UserProfileHonor>(/* … */);
        if (x22 == 0) goto B31;
        UnresolvedCall();
        CallConstructor<UserHonorMission>(/* … */);
        if (x23 == 0) goto B31;
        UnresolvedCall();
        CallConstructor<Honor.HonorInfo>(/* … */);
        UnresolvedCall();
        goto B13;

    B21:
        // cmp x8, #1
        if (ArmCondition.LT) goto B29;
        goto B24;

    B23:
        // cmp x21, x8
        if (ArmCondition.GE) goto B29;

    B24:
        if (x19 == 0) goto B23;
        // cmp w10, #1
        if (ArmCondition.LT) goto B23;
        UnresolvedCall();
        CallConstructor<UserProfileHonor>(/* … */);
        if (x20 == 0) goto B31;
        UnresolvedCall();
        CallConstructor<UserHonorMission>(/* … */);
        if (x21 == 0) goto B31;
        UnresolvedCall();
        CallConstructor<Honor.HonorInfo>(/* … */);
        UnresolvedCall();

    B29:
        if (x20 == 0) goto B31;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray);

    B31:
        UnresolvedCall();
    }

    private UIPartsCustomScorePlayerSelectorCell.ViewData[] CreatePlayerSelectorViewData()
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
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        MultiLive.MultiLiveRoomBase.GetPartyMembers(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B12;
        if (x20 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B8:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<UIPartsCustomScorePlayerSelectorCell.ViewData>(/* … */);
        UnresolvedCall();
        // cmp w21, w8
        if (ArmCondition.LT) goto B8;

    B9:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B10:
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<UIPartsCustomScorePlayerSelectorCell.ViewData>(/* … */);

    B12:
        UnresolvedCall();
    }

    private UserCustomMusicScoreMiniDisplay FindCustomMusicScoreMiniDisplay(string customScoreId)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B35;
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B5:
        return Result();

    B6:
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        MultiLivePlayableCustomMusicScoresModel.FindScore(/* … */);
        if (x0 != 0) goto B5;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        UserDataManager.GetUserCustomMusicScoreBookmarksAsPublished(/* … */);
        if (x0 != 0) goto B18;
        if (x8 == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B14:
        if (w8 == 0) goto B33;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:

    B18:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        if (x21 != 0) goto B21;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B21:
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<ApiData.UserCustomMusicScoreMiniDisplay>(/* … */);
        if (x20 == 0) goto B35;
        UnresolvedCall();
        if (x8 == 0) goto B26;
        goto B27;

    B25:
        return Result();

    B26:

    B27:
        UnresolvedCall();
        _ = ApiData.UserCustomMusicScorePublishedResponse.ResolvedUserName;
        UnresolvedCall();
        if (x8 == 0) goto B29;
        goto B36;

    B29:

    B36:
        UnresolvedCall();
        return Result();

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B35:
        UnresolvedCall();
    }

    private void FirstSelectFromSaveDataDifficulty()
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
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        // cmp w21, #6
        if (ArmCondition.NE) goto B22;
        if (x20 == 0) goto B26;
        _ = MasterMusicAllModel.ExistsAppend;
        if ((w0 & (1UL << 0)) != 0) goto B22;
        ScreenLayerMultiLiveFinalConfirmation.GetMySelectedCustomMusicScoreDic(/* … */);
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;

    B22:
        if (x8 == 0) goto B26;
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        MusicUtility.GetMultiLiveAvailableDifficulty(/* … */);
        if (x19 == 0) goto B26;

    B25:
        return;

    B26:
        UnresolvedCall();
    }

    private Dictionary<MusicDifficulty, List<UserCustomMusicScorePublishedResponse>> GetAllPlayersSelectableCustomMusicScoreListDic(int musicId)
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B54;
        if (x8 == 0) goto B61;
        if (x8 == 0) goto B54;
        if (x24 == 0) goto B54;
        ScreenLayerMultiLiveFinalConfirmation.BuildPublishedScoreDic(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B10:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B56;
        if ((w9 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B14:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B39;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if (x20 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B32:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        ScreenLayerMultiLiveFinalConfirmation.ToPublishedResponse(/* … */);
        if (x23 == 0) goto B41;
        UnresolvedCall();
        goto B19;

    B34:

    B35:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 != 0) goto B59;
        // cmp w23, #5
        if (ArmCondition.EQ) goto B10;
        if (w23 == 0) goto B10;
        goto B56;

    B39:
        UnresolvedCall();
        goto B60;

    B40:
        UnresolvedCall();
        goto B60;

    B41:
        UnresolvedCall();
        goto B60;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;

    B52:
        // cmp w1, #1
        if (ArmCondition.NE) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        goto B35;

    B54:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B55:
        return Result();

    B56:

    B57:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B55;
        UnresolvedCall();

    B59:
        UnresolvedCall();

    B60:

    B61:
        UnresolvedCall();

    B62:
        UnresolvedCall();
        goto B68;
        goto B67;
        goto B67;
        goto B67;
        goto B67;

    B67:

    B68:
        // cmp w21, #1
        if (ArmCondition.NE) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        goto B57;

    B71:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private string GetCurrentCustomScoreId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        MultiLive.MatchingRoom.GetDecidedPartyMusicId(/* … */);
        if (w0 == 0) goto B13;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        if ((w0 & (1UL << 0)) == 0) goto B13;
        MusicSettingDataList.LoadFromStorage(/* … */);
        if (x0 == 0) goto B14;
        MusicSettingDataList.GetOrCreateSettingData(/* … */);
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        TailCall(Sekai.MusicSettingData.GetCustomMusicScoreId);

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    private static bool GetCustomMusicScoreIsOfficial(string customScoreId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterCustomMusicScoreOfficialCreatorByScoreId(/* … */);
        // cmp x0, #0
        return Result();

    B6:
        UnresolvedCall();
    }

    private Dictionary<string, UserCustomMusicScoreMiniDisplay> GetCustomScoreDictionary()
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

    B2:
        if (x0 == 0) goto B5;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w8, #0
        if (ArmCondition.GT) goto B45;
        if (x0 != 0) goto B6;

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B6:
        if (x8 == 0) goto B48;
        if (x8 == 0) goto B48;
        if (x8 == 0) goto B44;
        if (x0 == 0) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        if ((w9 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B15:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        if (x2 == 0) goto B20;
        if (x0 == 0) goto B34;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryAdd(/* … */);
        goto B20;

    B29:

    B30:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B46;
        // cmp w23, #5
        if (ArmCondition.EQ) goto B11;
        if (w23 == 0) goto B11;
        goto B41;

    B34:
        UnresolvedCall();
        goto B47;
        goto B38;
        goto B38;
        goto B38;

    B38:
        // cmp w1, #1
        if (ArmCondition.NE) goto B49;
        UnresolvedCall();
        UnresolvedCall();
        goto B30;

    B40:

    B41:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B57;

    B42:
        if (w23 == 0) goto B44;
        // cmp w23, #0xb
        if (ArmCondition.NE) goto B45;

    B44:

    B45:
        return Result();

    B46:
        UnresolvedCall();

    B47:

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
        goto B55;
        goto B54;
        goto B54;
        goto B54;
        goto B54;

    B54:

    B55:
        // cmp w8, #1
        if (ArmCondition.NE) goto B58;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B42;

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private Dictionary<MusicDifficulty, UserCustomMusicScorePublishedResponse> GetMySelectedCustomMusicScoreDic(int musicId)
    {
        // Generated implementations: 1, 200 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w9 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B45;
        if (x8 == 0) goto B85;
        if (x8 == 0) goto B45;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B46;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B85;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x21 == 0) goto B27;

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        if ((w9 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B15:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B11;
        if (x1 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        goto B11;

    B20:
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B27;
        if (x8 != 0) goto B91;

    B27:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B20;

    B28:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B29:
        MusicSettingDataList.LoadFromStorage(/* … */);
        if (x0 == 0) goto B85;
        MusicSettingDataList.GetOrCreateSettingData(/* … */);
        ScreenLayerMultiLiveFinalConfirmation.BuildPublishedScoreDic(/* … */);
        if (x23 == 0) goto B85;
        if (x0 == 0) goto B48;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B85;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B34:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B47;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B39;
        goto B40;

    B38:
        if ((w9 & (1UL << 0)) != 0) goto B40;

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Deconstruct(/* … */);
        if (x23 == 0) goto B88;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B89;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x0 == 0) goto B34;
        ScreenLayerMultiLiveFinalConfirmation.ToPublishedResponse(/* … */);
        if (x20 == 0) goto B90;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B34;

    B45:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B46:
        return Result();

    B47:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B48:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B85;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        EnumUtility.GetValues<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x0 == 0) goto B85;
        if (x23 == 0) goto B72;
        // cmp w8, #1
        if (x20 == 0) goto B78;
        if (ArmCondition.LT) goto B46;
        goto B57;

    B56:
        // cmp w9, w8
        if (ArmCondition.GE) goto B46;

    B57:
        // cmp w9, w8
        if (ArmCondition.HS) goto B87;
        if (w25 == 0) goto B56;
        MasterMusicAllModel.ExistDifficulty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B56;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B56;
        if (x21 == 0) goto B85;
        // cmp w8, #1
        if (ArmCondition.LT) goto B56;

    B64:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B85;
        if (w9 != 0) goto B67;
        UnresolvedCall();

    B67:
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w0, #0
        // ccmp w8, w25, #0, ne
        if (ArmCondition.EQ) goto B70;
        // cmp w26, w8
        if (ArmCondition.LT) goto B64;
        goto B56;

    B70:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x26 == 0) goto B56;
        ScreenLayerMultiLiveFinalConfirmation.SaveSelectedCustomMusicScore(/* … */);
        ScreenLayerMultiLiveFinalConfirmation.ToPublishedResponse(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B56;

    B72:
        // cmp w8, #1
        if (ArmCondition.LT) goto B46;

    B74:
        // cmp w9, w8
        if (ArmCondition.HS) goto B87;
        if (w10 != 0) goto B85;
        // cmp w9, w8
        if (ArmCondition.LT) goto B74;
        goto B46;

    B78:
        if (ArmCondition.LT) goto B86;
        goto B82;

    B80:

    B81:
        // cmp w9, w8
        if (ArmCondition.GE) goto B46;

    B82:
        // cmp w9, w8
        if (ArmCondition.HS) goto B87;
        if (w1 == 0) goto B81;
        MasterMusicAllModel.ExistDifficulty(/* … */);
        if (w0 != 0) goto B80;

    B85:
        UnresolvedCall();

    B86:
        goto B46;

    B87:
        UnresolvedCall();

    B88:
        UnresolvedCall();
        goto B92;

    B89:
        UnresolvedCall();
        goto B92;

    B90:
        UnresolvedCall();
        goto B92;

    B91:
        UnresolvedCall();

    B92:
        goto B111;
        goto B111;
        goto B111;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B111;
        goto B111;
        goto B107;
        goto B107;
        goto B107;

    B107:
        // cmp w1, #1
        if (ArmCondition.NE) goto B110;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 == 0) goto B48;
        UnresolvedCall();

    B110:
        UnresolvedCall();
        goto B115;

    B111:
        // cmp w1, #1
        if (ArmCondition.NE) goto B114;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B29;
        UnresolvedCall();

    B114:
        UnresolvedCall();

    B115:
        UnresolvedCall();
        UnresolvedCall();
    }

    private List<UserCustomMusicScoreMiniDisplay> GetPlayableMiniScoresByPlayerIndex(int playerIndex)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x22 == 0) goto B10;
        if (x21 == 0) goto B11;
        ScreenLayerMultiLiveFinalConfirmation.TryGetPlayerUserId(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B10;
        if (x19 == 0) goto B10;
        return Result();

    B10:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B11:
        UnresolvedCall();
    }

    private Dictionary<MusicDifficulty, List<UserCustomMusicScorePublishedResponse>> GetSelectableCustomMusicScoreListDicByPlayerIndex(int playerIndex, int musicId)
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;
        if (x8 == 0) goto B32;
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        ScreenLayerMultiLiveFinalConfirmation.BuildPublishedScoreDic(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ScreenLayerMultiLiveFinalConfirmation.GetPlayableMiniScoresByPlayerIndex(/* … */);
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B10:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if ((w9 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B14:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B28;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        if (x19 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B23:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        ScreenLayerMultiLiveFinalConfirmation.ToPublishedResponse(/* … */);
        if (x23 == 0) goto B30;
        UnresolvedCall();
        goto B10;

    B25:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B26:
        return Result();

    B27:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B26;

    B28:
        UnresolvedCall();
        goto B31;

    B29:
        UnresolvedCall();
        goto B31;

    B30:
        UnresolvedCall();

    B31:

    B32:
        UnresolvedCall();
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;

    B42:
        // cmp w1, #1
        if (ArmCondition.NE) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B26;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void HandleError(ErrorReason errorReason)
    {
        // Generated implementations: 1, 272 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B19;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B3:
        if (w8 == 0) goto B10;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B17:
        if (w8 == 0) goto B21;

    B18:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B22;
        goto B16;

    B19:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B8:
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B11:
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        if (x0 == 0) goto B16;
        CheerfulCarnival.MultiplayControllerBase<object>.Destroy(/* … */);
        if (w8 != 0) goto B18;

    B21:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;

    B22:
        ScreenManager.IsActiveDialog(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        return;

    B15:
        // cmp w19, #0x197
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Multiplay.MultiLiveUtility.ShowErrorDialogWithErrorCode);

    B16:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<Service.MultiLiveDataService>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Service.HonorMissionDataService>(/* … */);
        UnresolvedCall();
        ScreenLayerMultiLiveFinalConfirmation.SetupStampScreen(/* … */);
        ScreenLayerMultiLiveFinalConfirmation.SetupMatchingController(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);

    B8:
        UnresolvedCall();
        CallConstructor<LastSelectedMusicConfig>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    private void OnChangeVocal()
    {
        // Generated implementations: 1, 48 bytes total.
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
        if (x8 == 0) goto B39;
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B41;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B42;
        MasterDataManager.GetMasterMusicAll(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B43;
        _ = ChangeVocalSubWindowDialog.SelectVocalId;
        if (x22 == 0) goto B44;
        MasterDataManager.GetMasterMusicVocal(/* … */);
        if (x0 == 0) goto B45;
        if (x0 == 0) goto B46;
        MusicViewDataBase.SetMasterMusicVocal(/* … */);
        if (x20 == 0) goto B47;
        if (x8 == 0) goto B48;
        if (x0 == 0) goto B49;
        MusicSettingDataList.GetOrCreateSettingData(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B50;
        MusicSettingDataList.SaveToStorage(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        SpecialSeasonUtility.IsAprilFool(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if (x8 == 0) goto B55;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        SpecialSeasonUtility.GetAprilFoolVocalId(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B98;
        UnresolvedCall();

    B98:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B26;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        SpecialSeasonUtility.SetAprilFoolVocalId(/* … */);

    B26:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B34;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x8 == 0) goto B53;
        if (w8 != 0) goto B100;
        UnresolvedCall();

    B100:
        AssetBundleNames.GetMusicShortName(/* … */);
        AssetBundleNames.GetMusicShortFileName(/* … */);
        if (x23 == 0) goto B54;
        OutGameBGMController.LoadAndPlayAsync(/* … */);

    B34:
        if (x0 == 0) goto B51;
        ScreenLayerMultiLiveCellPhone.UpdateJacket(/* … */);
        if (x8 == 0) goto B104;
        if (x0 == 0) goto B104;
        MusicInfoContent.SetMusicData(/* … */);
        if (x0 == 0) goto B52;
        LiveModeButton.SetupLiveMode(/* … */);

    B38:
        return;

    B104:
        UnresolvedCall();
        goto B96;

    B39:
        UnresolvedCall();
        goto B96;

    B40:
        UnresolvedCall();
        goto B96;

    B41:
        UnresolvedCall();
        goto B96;

    B42:
        UnresolvedCall();
        goto B96;

    B43:
        UnresolvedCall();
        goto B96;

    B44:
        UnresolvedCall();
        goto B96;

    B45:
        UnresolvedCall();
        goto B96;

    B46:
        UnresolvedCall();
        goto B96;

    B47:
        UnresolvedCall();
        goto B96;

    B48:
        UnresolvedCall();
        goto B96;

    B49:
        UnresolvedCall();
        goto B96;

    B50:
        UnresolvedCall();
        goto B96;

    B51:
        UnresolvedCall();
        goto B96;

    B52:
        UnresolvedCall();
        goto B96;

    B53:
        UnresolvedCall();
        goto B96;

    B54:
        UnresolvedCall();
        goto B96;

    B55:
        UnresolvedCall();
        goto B96;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;

    B90:
        // cmp w1, #1
        if (ArmCondition.NE) goto B97;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B95;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B94;
        UnresolvedCall();

    B94:
        CP.LogUtility.LogException(/* … */);
        goto B38;

    B95:
        UnresolvedCall();
        UnresolvedCall();

    B96:
        UnresolvedCall();

    B97:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnClickChangeMusicScore(MusicDifficulty difficulty)
    {
        // Generated implementations: 2, 216 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B37;
        UnresolvedCall();
        if (w9 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B34;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B34;

    B7:
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B34;
        MultiLive.MatchingRoom.GetDecidedPartyMusicId(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        MultiLive.MultiLiveRoomBase.GetPartyMembers(/* … */);
        if (x0 == 0) goto B37;
        // cmp w8, #1
        if (x21 == 0) goto B20;
        if (ArmCondition.LT) goto B21;
        goto B16;

    B15:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w22, w8
        if (ArmCondition.GE) goto B21;

    B16:
        ScreenLayerMultiLiveFinalConfirmation.GetSelectableCustomMusicScoreListDicByPlayerIndex(/* … */);
        if (x0 == 0) goto B37;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B16;
        goto B21;

    B20:
        if (ArmCondition.GE) goto B35;

    B21:
        ScreenLayerMultiLiveFinalConfirmation.CreatePlayerSelectorViewData(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B25;
        MasterMusicAll.ExistDifficulty(/* … */);
        ScreenLayerMultiLiveFinalConfirmation.GetMySelectedCustomMusicScoreDic(/* … */);
        if (x0 != 0) goto B26;
        goto B37;

    B25:
        ScreenLayerMultiLiveFinalConfirmation.GetMySelectedCustomMusicScoreDic(/* … */);
        if (x0 == 0) goto B37;

    B26:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (x8 == 0) goto B28;
        if (x25 != 0) goto B29;

    B28:

    B29:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x27 == 0) goto B37;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B37;
        Dialog.ChangeCustomRoomMusicScoreSubWindowDialog.Setup(/* … */);

    B34:
        return;

    B35:
        ScreenLayerMultiLiveFinalConfirmation.GetSelectableCustomMusicScoreListDicByPlayerIndex(/* … */);
        if (x0 == 0) goto B37;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
    }

    private void OnClickConfirmMusicScore()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w9 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B24;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w9 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;

    B6:
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B24;
        MultiLive.MultiLiveRoomBase.GetPartyMembers(/* … */);
        if (x21 == 0) goto B25;
        UnresolvedCall();
        if (w0 == 0) goto B12;
        // cmp w2, #1
        if (ArmCondition.LT) goto B13;
        System.Array.Clear(/* … */);
        goto B13;

    B12:

    B13:
        if (x0 == 0) goto B25;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x20 == 0) goto B25;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;
        goto B18;

    B17:
        // cmp w21, w8
        if (ArmCondition.GE) goto B22;

    B18:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        ScreenLayerMultiLiveFinalConfirmation.CreateConfirmCellViewData(/* … */);
        if (x0 == 0) goto B17;
        if (x0 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B25;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        ScreenLayerMultiLiveFinalConfirmation.UpdateScoreConfirmCellViewData(/* … */);
        goto B17;

    B22:
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        Dialog.ConfirmCustomRoomMusicScoreDialog.Show(/* … */);
        UnresolvedCall();

    B24:
        return;

    B25:
        UnresolvedCall();
    }

    private void OnClickLiveSettingsButton()
    {
        // Generated implementations: 1, 128 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B12;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B12;
        OptionDialog.Setup(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    public void OnClickPrepare()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B6:
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B9:
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B23;
        if (x0 == 0) goto B23;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #6
        if (ArmCondition.NE) goto B17;
        if (x0 == 0) goto B23;
        _ = MultiLive.MultiLiveRoomMatchingController.MyPlayerStatusHandler;
        if (x0 == 0) goto B23;
        MultiLive.MyPlayerStatusHandler.SetPlayerStatusToSelectDifficulty(/* … */);
        goto B25;

    B17:
        if (x0 == 0) goto B23;
        _ = MultiLive.MultiLiveRoomMatchingController.MyPlayerStatusHandler;
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        ScreenLayerMultiLiveFinalConfirmation.GetCurrentCustomScoreId(/* … */);
        if (x20 == 0) goto B23;
        MultiLive.MyPlayerStatusHandler.SetPlayerStatusToReadyToLive(/* … */);

    B25:
        ScreenLayerMultiLiveFinalConfirmation.UpdatePrepareDisplay(/* … */);

    B8:
        return;

    B23:
        UnresolvedCall();
    }

    private void OnCloseChangeMusicScoreDialog(ChangeCustomRoomMusicScoreSubWindowDialog dialog, int musicId, MusicDifficulty difficulty, int selectedPlayerTabIndex)
    {
        if (x1 == 0) goto B2;
        _ = Dialog.ChangeCustomRoomMusicScoreSubWindowDialog.SelectMusicScoreId;
        ScreenLayerMultiLiveFinalConfirmation.SaveSelectedCustomMusicScore(/* … */);
        TailCall(Sekai.ScreenLayerMultiLiveFinalConfirmation.UpdateFinalConfirmView);

    B2:
        UnresolvedCall();
    }

    private void OnCountEnd()
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B15;
        if (x0 == 0) goto B15;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #6
        if (ArmCondition.EQ) goto B14;
        if (x0 == 0) goto B15;
        _ = MultiLive.MultiLiveRoomMatchingController.MyPlayerStatusHandler;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        ScreenLayerMultiLiveFinalConfirmation.GetCurrentCustomScoreId(/* … */);
        if (x20 == 0) goto B15;
        MultiLive.MyPlayerStatusHandler.SetPlayerStatusToReadyToLive(/* … */);
        ScreenLayerMultiLiveFinalConfirmation.UpdatePrepareDisplay(/* … */);
        if (x8 == 0) goto B15;
        _ = ClientConfig.MultiLive.AutoDisconnectTime;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B15;
        MultiLive.MultiLiveRoomBase.StartDisconnectCountDownTimer(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void OnDissolutionParty()
    {
        TailCall(Sekai.ScreenLayerMultiLiveFinalConfirmation.HandleError);
    }

    private void OnErrorDisconnected()
    {
        TailCall(Sekai.ScreenLayerMultiLiveFinalConfirmation.HandleError);
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B19;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;

    B6:
        ScreenManager.RemoveScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x2f
        if (ArmCondition.EQ) goto B20;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B19;
        ScreenLayerHeader.set_EnableButton(/* … */);

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);

    B13:
        if (x0 == 0) goto B19;
        ScreenLayerStamp.AllowStampReceive(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        ScreenManager.RemoveScreen(/* … */);
        if (x0 == 0) goto B19;
        TailCall(Sekai.ScreenLayerLiveCellPhoneBase.RemoveScreen);

    B19:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        if ((w8 & (1UL << 0)) == 0) goto B24;
        ScreenLayerMultiLiveFinalConfirmation.SaveSelectedConfig(/* … */);
        if (w8 == 0) goto B10;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;

    B3:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x30
        if (ArmCondition.EQ) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B12;
        OutGameController.PlayBgm(/* … */);

    B8:
        return;

    B24:
        UnresolvedCall();
        ScreenLayerMultiLiveFinalConfirmation.SaveSelectedConfig(/* … */);
        if (w8 != 0) goto B2;

    B10:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        goto B19;
        // cmp w1, #1
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        TailCall(CP.LogUtility.LogException);

    B18:
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnExpiredLimitedTimeMusic()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        MultiLive.MultiLiveRoomBase.StopDisconnectCountDownTimer(/* … */);
        UI.BoostRecoveryDialog.CancelBoostRecoveryDialog(/* … */);
        Multiplay.MultiLiveUtility.HideCountDown(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        ScreenManager.RemoveScreen(/* … */);
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if (x0 == 0) goto B10;
        MultiLive.MultiLiveRoomMatchingController.LeaveRoom(/* … */);
        Multiplay.MultiLiveUtility.UpdateMultiLivePlayStatus(/* … */);
        TailCall(Sekai.Multiplay.MultiLiveUtility.TransitionMultiRoomSelect);

    B10:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        MultiLive.MultiLiveRoomBase.ClearMissedCountDownEnd(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Multiplay.MultiLiveUtility.StartCountDown(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    private void OnFinishedDownloadError()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        CheerfulCarnival.MultiplayControllerBase<object>.InvokeDisconnectError(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Multiplay.MultiLiveUtility.ShowErrorDisconnectedDialog(/* … */);
        TailCall(Sekai.ScreenLayerMultiLiveFinalConfirmation.CloseDialog);

    B4:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B24;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B17;

    B24:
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B17;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B17;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B17;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B17;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B17;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B17;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (w8 == 0) goto B34;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B33;

    B32:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);

    B33:
        ScreenLayerMultiLiveFinalConfirmation.SetupView(/* … */);
        return;

    B34:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B32;
        goto B33;

    B17:
        UnresolvedCall();
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        TailCall(CP.LogUtility.LogException);

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnPlayerReadyFinal(string userId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B35:
        if (x8 == 0) goto B71;
        if (x0 == 0) goto B71;
        CP.Realtime.Room.GetPlayer(/* … */);
        if (x0 == 0) goto B88;
        if (x8 == 0) goto B71;
        if (x0 == 0) goto B71;
        MultiLive.MultiLiveRoomBase.GetSelectedDifficulty(/* … */);
        if (x8 == 0) goto B71;
        if (x0 == 0) goto B71;
        MultiLive.MultiLiveRoomBase.GetSelectedCustomScoreId(/* … */);
        if (x8 == 0) goto B71;
        goto B45;

    B31:
        MultiLiveFinalConfirmationPlayerCell.Setup(/* … */);

    B44:
        if (x8 == 0) goto B71;

    B45:
        // cmp x27, x8
        if (ArmCondition.GE) goto B72;
        if (x8 == 0) goto B71;
        // cmp x27, x9
        if (ArmCondition.HS) goto B98;
        // cmp w8, #1
        if (ArmCondition.NE) goto B61;
        _ = ScreenLayerMultiLiveFinalConfirmation.IsDifficultySelectDisabledForOwnerOnly;
        if (w0 == 0) goto B61;
        if (x24 == 0) goto B71;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B44;
        if (x22 == 0) goto B71;
        System.String.ToUpper(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B71;
        if (x0 == 0) goto B71;
        MultiLive.MatchingRoom.GetPlayerStatus(/* … */);
        // cmp w0, #6
        if (x8 == 0) goto B71;
        if (x0 == 0) goto B71;
        _ = MultiLive.MultiLiveRoomBase.ScoreSelectType;
        if (x8 == 0) goto B71;
        if (x0 == 0) goto B71;
        CP.Realtime.Room.GetPlayer(/* … */);
        if (x0 == 0) goto B67;
        goto B68;

    B61:
        if (x24 == 0) goto B71;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B44;
        if (x22 == 0) goto B71;
        System.String.ToUpper(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B71;
        if (x0 == 0) goto B71;
        _ = MultiLive.MultiLiveRoomBase.ScoreSelectType;
        if (x8 != 0) goto B69;
        goto B71;

    B67:

    B68:
        if (x8 == 0) goto B71;

    B69:
        // cmp x27, x9
        if (ArmCondition.HS) goto B98;
        if (x0 != 0) goto B31;

    B71:
        UnresolvedCall();

    B72:
        // cmp w8, #1
        if (ArmCondition.NE) goto B87;
        if (x8 == 0) goto B71;
        if (x0 == 0) goto B71;
        _ = MultiLive.MultiLiveRoomBase.IsMasterClient;
        if ((w0 & (1UL << 0)) != 0) goto B87;
        _ = ScreenLayerMultiLiveFinalConfirmation.IsDifficultySelectDisabledForOwnerOnly;
        if (w0 == 0) goto B87;
        if (w8 != 0) goto B77;
        UnresolvedCall();

    B77:
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 == 0) goto B81;
        if (x8 == 0) goto B71;
        if (x8 == 0) goto B71;

    B81:
        if (x8 == 0) goto B71;
        if (x0 == 0) goto B71;
        MultiLive.MatchingRoom.GetDecidedPartyMusicId(/* … */);
        if (x8 == 0) goto B71;
        if (x8 == 0) goto B71;
        ScreenLayerMultiLiveFinalConfirmation.SaveSelectedCustomMusicScore(/* … */);
        if (x0 == 0) goto B71;
        _ = MultiLive.MultiLiveRoomMatchingController.MyPlayerStatusHandler;
        if (x8 == 0) goto B71;
        if (x8 == 0) goto B71;
        if (x0 == 0) goto B71;
        MultiLive.MyPlayerStatusHandler.SetPlayerStatusToCustomScore(/* … */);

    B87:
        ScreenLayerMultiLiveFinalConfirmation.UpdateConfirmMusicScoreDialog(/* … */);
        return;

    B88:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B94;
        if ((w8 & (1UL << 0)) == 0) goto B95;

    B90:
        if (w8 == 0) goto B96;

    B91:
        if ((w8 & (1UL << 0)) != 0) goto B92;

    B26:
        UnresolvedCall();

    B92:
        if (w8 != 0) goto B93;
        UnresolvedCall();

    B93:
        TailCall(CP.LogUtility.LogError);

    B94:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B90;

    B95:
        UnresolvedCall();
        if (w8 != 0) goto B91;

    B96:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B26;
        goto B92;

    B98:
        UnresolvedCall();
    }

    private void OnPlayerSelectDifficulty(Player player, MusicDifficulty difficulty)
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
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B32;
        UnresolvedCall();
        if (x8 == 0) goto B32;
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B13;
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B7:
        if (w8 == 0) goto B17;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(CP.LogUtility.LogError);

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B19;
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        return;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B19:
        if (x8 == 0) goto B32;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B22:
        if (w8 == 0) goto B30;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        CP.LogUtility.LogError(/* … */);
        return;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B32:
        UnresolvedCall();
    }

    private void OnPlayerSelectDifficulty(string userId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        CP.Realtime.Room.GetPlayer(/* … */);
        if (x0 == 0) goto B38;
        if (x8 == 0) goto B9;
        // cmp w9, #1
        if (ArmCondition.NE) goto B39;
        goto B26;

    B25:
        MultiLiveFinalConfirmationPlayerCell.Setup(/* … */);

    B1:
        if (x8 == 0) goto B9;

    B26:
        // cmp w22, w8
        if (ArmCondition.GE) goto B41;
        if (x8 == 0) goto B9;
        // cmp w22, w9
        if (ArmCondition.HS) goto B15;
        if (x21 == 0) goto B9;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B33;
        if (x8 != 0) goto B35;
        goto B9;

    B33:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B1;
        if (x8 == 0) goto B9;

    B35:
        // cmp w22, w9
        if (ArmCondition.HS) goto B15;
        if (x0 != 0) goto B25;
        goto B9;

    B10:
        return;

    B38:
        if (x8 == 0) goto B9;

    B39:

    B3:
        // cmp w23, w8
        if (ArmCondition.GE) goto B41;
        if (x8 == 0) goto B9;
        // cmp w23, w9
        if (ArmCondition.HS) goto B15;
        if (x21 == 0) goto B9;
        System.String.op_Equality(/* … */);
        if (w0 != 0) goto B11;
        if (x8 != 0) goto B3;

    B9:
        UnresolvedCall();

    B11:
        if (x8 == 0) goto B9;
        // cmp w23, w9
        if (ArmCondition.HS) goto B15;
        if (x0 == 0) goto B9;
        MultiLiveFinalConfirmationPlayerCell.Setup(/* … */);

    B41:
        TailCall(Sekai.ScreenLayerMultiLiveFinalConfirmation.UpdateConfirmMusicScoreDialog);

    B15:
        UnresolvedCall();
    }

    private void OnPlayerStatusChanged(string userId)
    {
        TailCall(Sekai.ScreenLayerMultiLiveFinalConfirmation.UpdatePrepareDisplay);
    }

    private void OnPlayerStatusChanged(string userId, MultiLivePlayerProperty.Status status)
    {
        TailCall(Sekai.ScreenLayerMultiLiveFinalConfirmation.UpdatePrepareDisplay);
    }

    private void OnReadyFinalAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B28:
        if ((w8 & (1UL << 0)) != 0) goto B16;
        ScreenLayerMultiLiveFinalConfirmation.CloseDialog(/* … */);
        if (w8 == 0) goto B36;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B37;
        goto B40;

    B36:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B40;

    B37:
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);

    B40:
        if (x0 == 0) goto B27;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        MultiLive.MultiLiveRoomBase.StopCountDownTimer(/* … */);
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        MultiLive.MultiLiveRoomBase.StopDisconnectCountDownTimer(/* … */);
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        MultiLive.MyPlayerStatusHandler.SetPlayerStatusToLoading(/* … */);
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        Multiplay.MultiLiveUtility.IsActiveDisconnectDialog(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 == 0) goto B31;
        MusicUtility.CheckLimitedTimeMusicExpiredAndShowDialog(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;

    B16:
        return;

    B31:
        UnresolvedCall();
        MusicUtility.CheckLimitedTimeMusicExpiredAndShowDialog(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B24:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CP.SystemUtility.DelayCall(/* … */);
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        CollaborationModeToggle.SwitchIsTouchable(/* … */);
        return;

    B27:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        if (x8 == 0) goto B5;

    B2:
        // cmp w20, w9
        if (ArmCondition.GE) goto B6;
        if (x0 == 0) goto B5;
        MultiLiveFinalConfirmationPlayerCell.PlayScreenInTween(/* … */);
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();

    B6:
        return;
    }

    private void OnSelectDifficulty(MusicDifficulty difficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B15;
        MultiFinalConfirmButtonContent.SetMusicData(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        DifficultySelectContent.SelectDifficulty(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    private void OnUpdateCountDownTimer(int sec)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenLayerMultiLiveCountDown.OnUpdateCountDownTimer);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private UniTask OnWillExitAsync()
    {
        // Async MoveNext: 1956 bytes, 121 blocks, 48 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAny x1
        // Async call: Sekai.MultiLiveFinalConfirmationPlayerCell.StopMemorialAnimationAsync x2
        // Async call: Sekai.ScreenLayer.ScreenWillExitDone x1
        // Async call: System.String.Format x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 1968 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SaveSelectedConfig()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<LastSelectedMusicConfig>(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B17;
        if (x0 == 0) goto B17;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B17;
        if (x0 == 0) goto B17;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B17;
        if (w9 != 0) goto B15;
        if (x20 == 0) goto B17;
        if (x9 == 0) goto B17;

    B15:
        if (x8 == 0) goto B17;
        CallIndirect(x9);
        return;

    B17:
        UnresolvedCall();
    }

    private void SaveSelectedCustomMusicScore(int musicId, MusicDifficulty difficulty, string customMusicScoreId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        MusicSettingDataList.LoadFromStorage(/* … */);
        if (x0 == 0) goto B6;
        MusicSettingDataList.GetOrCreateSettingData(/* … */);
        if (x0 == 0) goto B6;
        MusicSettingData.SetCustomMusicScoreId(/* … */);
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        MusicSettingDataList.SaveToStorage(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private void SetPartyInfo(List<PlayerInfo> partyInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B17;

    B42:
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        MultiLive.MultiLiveRoomBase.GetMasterClient(/* … */);
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        if (x8 == 0) goto B37;
        MultiLive.MatchingRoom.GetPlayerStatus(/* … */);
        if (x21 == 0) goto B37;
        // cmp w8, #1
        if (ArmCondition.LT) goto B27;

    B6:
        if (x8 == 0) goto B37;
        // cmp w22, w9
        if (ArmCondition.HS) goto B39;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B37;
        UnresolvedCall();
        if (x8 == 0) goto B37;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x25 == 0) goto B37;
        MultiLive.MatchingRoom.GetPlayerStatus(/* … */);
        // cmp w0, #6
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        _ = MultiLive.MultiLiveRoomBase.ScoreSelectType;
        if (x8 == 0) goto B37;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x25 == 0) goto B37;
        CP.Realtime.Room.GetPlayer(/* … */);
        if (x0 == 0) goto B57;
        if (x8 != 0) goto B58;
        goto B37;

    B57:
        if (x8 == 0) goto B37;

    B58:
        // cmp w22, w9
        if (ArmCondition.HS) goto B39;
        if (x0 == 0) goto B37;
        MultiLiveFinalConfirmationPlayerCell.Setup(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B6;
        if (x8 != 0) goto B28;
        goto B37;

    B17:
        if (x8 == 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B37;

    B20:
        // cmp x23, x8
        if (ArmCondition.GE) goto B42;
        UnresolvedCall();
        CallConstructor<MultiLiveFinalConfirmationPlayerCell.ViewData>(/* … */);
        if (x22 == 0) goto B37;
        UnresolvedCall();
        if (x27 == 0) goto B37;
        UnresolvedCall();
        if (x0 == 0) goto B40;
        // cmp x23, x8
        if (ArmCondition.HS) goto B39;
        UnresolvedCall();
        if (x8 != 0) goto B20;
        goto B37;

    B27:
        if (x8 == 0) goto B37;

    B28:

    B29:
        // cmp w23, w8
        if (ArmCondition.GE) goto B38;
        if (x8 == 0) goto B37;
        // cmp w23, w9
        if (ArmCondition.HS) goto B39;
        if (x21 == 0) goto B37;
        UnresolvedCall();
        if (x8 == 0) goto B37;
        // cmp w23, w9
        if (ArmCondition.HS) goto B39;
        if (x0 == 0) goto B37;
        MultiLiveFinalConfirmationPlayerCell.Setup(/* … */);
        if (x8 != 0) goto B29;

    B37:
        UnresolvedCall();

    B38:
        return;

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupMatchingController()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B3:
        if (x0 != 0) goto B8;
        goto B21;

    B5:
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
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B7:
        _ = MultiLive.MultiLiveRoomMatchingController.Instance;
        UnresolvedCall();
        if (x0 == 0) goto B21;

    B8:
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B21;
        UnresolvedCall();
        if (x8 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B21;
        UnresolvedCall();
        if (x8 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B21;
        _ = MultiLive.MultiLiveRoomMatchingController.RoomAdapter;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B21;
        _ = MultiLive.MultiLiveRoomMatchingController.RoomAdapter;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B21;
        _ = MultiLive.MultiLiveRoomMatchingController.RoomAdapter;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B21;
        TailCall(Unresolved);

    B21:
        UnresolvedCall();
    }

    private void SetupStampScreen()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B9;
        ScreenLayerStamp.AllowStampReceive(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.ScreenLayerStamp.SetStampSize);

    B9:
        UnresolvedCall();
    }

    private void SetupView()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B116;

    B4:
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B116;

    B6:
        if (x8 == 0) goto B78;
        if (x8 == 0) goto B116;
        if (x0 == 0) goto B78;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B78;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (x0 == 0) goto B78;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        MultiLive.MultiLiveRoomBase.GetPartyMembers(/* … */);
        ScreenLayerMultiLiveFinalConfirmation.SetPartyInfo(/* … */);
        if (x8 == 0) goto B78;

    B112:
        // cmp w22, w9
        if (ArmCondition.GE) goto B117;
        if (x0 == 0) goto B78;
        MultiLiveFinalConfirmationPlayerCell.PlayMemorialAnimation(/* … */);
        if (x8 != 0) goto B112;
        goto B78;

    B116:
        if (x0 == 0) goto B78;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.ScreenLayerMultiLiveFinalConfirmation.SetPartyInfo);

    B117:
        ScreenLayerMultiLiveFinalConfirmation.UpdateStampPoint(/* … */);
        if (x8 == 0) goto B78;

    B15:
        // cmp w21, w9
        if (ArmCondition.GE) goto B21;
        if (x0 == 0) goto B78;
        MultiLiveFinalConfirmationPlayerCell.SetPreparingReferenceTween(/* … */);
        if (x8 != 0) goto B15;

    B78:
        UnresolvedCall();

    B21:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        MusicSettingDataList.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        _ = MultiLive.MultiLiveRoomBase.IsPrivateRoom;
        if (x21 == 0) goto B78;
        // cmp w0, #0
        _ = ApplicationLocalSettings.DefaultMusicType;
        UnresolvedCall();
        CallConstructor<MusicViewDataBase>(/* … */);
        UnresolvedCall();
        ScreenLayerMultiLiveFinalConfirmation.FirstSelectFromSaveDataDifficulty(/* … */);
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        if (w0 == 0) goto B84;
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        _ = MultiLive.MultiLiveRoomBase.MusicDifficultyTypes;
        if (x8 == 0) goto B78;
        if (x8 == 0) goto B78;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        if (x8 == 0) goto B78;
        if (x9 == 0) goto B78;
        goto B39;

    B35:
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        _ = MultiLive.MultiLiveRoomBase.MusicDifficultyTypes;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B78;

    B39:
        if (x8 == 0) goto B78;
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        _ = MultiLive.MultiLiveRoomBase.MusicDifficultyTypes;
        if (x21 == 0) goto B78;
        UnresolvedCall();

    B84:
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        if (w0 == 0) goto B88;
        if (x20 == 0) goto B78;
        _ = MasterMusicAllModel.Id;
        ScreenLayerMultiLiveFinalConfirmation.GetMySelectedCustomMusicScoreDic(/* … */);
        _ = MasterMusicAllModel.Id;
        ScreenLayerMultiLiveFinalConfirmation.GetAllPlayersSelectableCustomMusicScoreListDic(/* … */);
        goto B45;

    B88:
        if (x20 == 0) goto B78;

    B45:
        _ = MasterMusicAllModel.Id;
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        _ = MasterMusicVocalModel.Id;
        if (x8 == 0) goto B78;
        if (x8 == 0) goto B78;
        _ = ScreenLayerMultiLiveFinalConfirmation.IsDifficultySelectDisabledForOwnerOnly;
        if (w0 == 0) goto B94;
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        _ = MultiLive.MultiLiveRoomBase.IsMasterClient;
        goto B95;

    B94:

    B95:
        if (x23 == 0) goto B78;
        ScreenLayerMultiLiveCellPhone.SetupFinalConfirm(/* … */);
        if (w9 == 0) goto B99;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B100;
        goto B105;

    B99:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B105;

    B100:
        if (x0 == 0) goto B78;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        if (x21 == 0) goto B78;
        UnityEngine.GameObject.SetActive(/* … */);

    B105:
        if (x0 == 0) goto B78;
        OriginalMemberButton.RemoveIcon(/* … */);
        if (x0 == 0) goto B78;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B78;
        UnityEngine.GameObject.SetActive(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B78;
        _ = ApplicationLocalSettings.DefaultMusicType;
        if (w8 != 0) goto B56;
        UnresolvedCall();

    B56:
        MusicUtility.TryGetMusicVideoCharactersFrom(/* … */);
        if (w8 == 0) goto B59;
        if (x0 == 0) goto B78;
        OriginalMemberButton.SetIcon(/* … */);
        goto B62;

    B59:
        if (x0 == 0) goto B78;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B78;
        UnityEngine.GameObject.SetActive(/* … */);

    B62:
        if (x0 == 0) goto B78;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B78;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B107;
        if (x0 == 0) goto B78;
        OriginalMemberButton.set_IsCheckOn(/* … */);

    B107:
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        _ = MasterMusicVocalModel.Id;
        if (x21 == 0) goto B78;
        LiveModeButton.SetupLiveMode(/* … */);
        if (x0 == 0) goto B78;
        _ = CheerfulCarnival.MultiplayControllerBase<object>.InRoom;
        if (w0 == 0) goto B71;
        Multiplay.MultiLiveUtility.GetCurrentMusicBundleName(/* … */);
        UnresolvedCall();

    B71:
        ScreenLayerMultiLiveFinalConfirmation.UpdatePrepareDisplay(/* … */);
        if (x19 == 0) goto B78;
        // cmp w8, #1
        if (ArmCondition.LT) goto B106;

    B74:
        if (x0 == 0) goto B78;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B74;

    B106:
        return;
    }

    private void ShowChangeVocalDialog()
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
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B12;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = MasterMusicVocalModel.Id;
        if (x19 == 0) goto B12;
        ChangeVocalSubWindowDialog.Setup(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    private void ShowMultiLiveLoading()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;

    B6:
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B13;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B13;
        ScreenLayerHeader.HideScreen(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.GameObject.SetActive);

    B13:
        UnresolvedCall();
    }

    private static UserCustomMusicScorePublishedResponse ToPublishedResponse(UserCustomMusicScoreMiniDisplay mini, int musicId, IReadOnlyDictionary<string, UserCustomMusicScorePublishedResponse> publishedScoreDic)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B16;
        if (x21 == 0) goto B16;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<ApiData.UserCustomMusicScorePublishedResponse>(/* … */);
        if (x21 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B13;
        goto B14;

    B13:

    B14:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<ApiData.UserCustomMusicScoreInfo>(/* … */);
        if (x22 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B16:
        UnresolvedCall();
    }

    private void TransitionLoading()
    {
        // Async MoveNext: 3784 bytes, 308 blocks, 108 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType> x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x14
        // Async call: CP.SystemUtility.DelayCall x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.ApplicationLocalSettings.LoadFromStorage x1
        // Async call: Sekai.ApplicationLocalSettings.SaveToStorage x1
        // Async call: Sekai.LiveBootDataBase.SetLiveMode x1
        // Async call: Sekai.LiveModeButton.SaveChanges x1
        // Async call: Sekai.MasterDataManager.GetMasterCustomMusicScoreOfficialCreatorByScoreId x1
        // Async call: Sekai.MasterMusicVocalModel.get_Id x1
        // Async call: Sekai.MultiLive.MultiLiveRoomBase.GetPartyMembers x2
        // Async call: Sekai.MultiLive.MultiLiveRoomBase.StopDisconnectCountDownTimer x1
        // Async call: Sekai.MultiLive.MultiLiveRoomBase.get_IsCustomRoom x1
        // Async call: Sekai.MultiLive.MultiLiveRoomBase.get_IsHiddenPlayerInfo x1
        // Async call: Sekai.MultiLive.MultiLiveRoomBase.get_IsTournamentScoreCalculate x1
        // Async call: Sekai.MultiLiveBootData..ctor x1
        // Async call: Sekai.MultiLiveFinalConfirmationPlayerCell.PlayScreenOutTween x1
        // Async call: Sekai.Multiplay.MultiLivePartyInfo..ctor x1
        // Async call: Sekai.Multiplay.MultiLiveUtility.CreateFormationDatas x1
        // Async call: Sekai.Multiplay.MultiLiveUtility.GetLiveType x1
        // Async call: Sekai.Multiplay.MultiLiveUtility.HideCountDown x1
        // Async call: Sekai.MusicCollaborationUtility.GetMusicCollaborationModeState x1
        // Async call: Sekai.MusicPlayHistory.MusicPlayHistoryService..ctor x1
        // Async call: Sekai.MusicPlayHistory.MusicPlayHistoryService.AddPlayHistory x1
        // Async call: Sekai.OriginalMemberButton.get_IsCheckOn x2
        // Async call: Sekai.ScreenLayerMultiLiveFinalConfirmation.FindCustomMusicScoreMiniDisplay x1
        // Async call: Sekai.ScreenLayerMultiLiveFinalConfirmation.GetCurrentCustomScoreId x1
        // Async call: Sekai.ScreenLayerMultiLiveFinalConfirmation.SaveSelectedConfig x1
        // Async call: Sekai.ScreenManager.RemoveScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.Service.HonorMissionDataService.StampUseHistory x1
        // Async call: Sekai.Service.MultiLiveDataService.LoadComboCutin x1
        // Async call: Sekai.UI.BoostRecoveryDialog.CancelBoostRecoveryDialog x1
        // Async call: System.Action..ctor x1
        // Async call: System.Enum.ToString x1
        // Async call: System.String.IsNullOrEmpty x3
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.get_activeSelf x1
        // Generated implementations: 2, 3796 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private bool TryGetPlayerIndex(string userId, out int playerIndex)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B6:
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B14;
        MultiLive.MultiLiveRoomBase.GetPartyMembers(/* … */);
        if (x0 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;

    B11:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.String.op_Equality(/* … */);
        if (w0 != 0) goto B15;
        // cmp w22, w8
        if (ArmCondition.LT) goto B11;

    B13:

    B14:
        return Result();

    B15:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B16:
        UnresolvedCall();
    }

    private bool TryGetPlayerUserId(int playerIndex, out long userId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B3:

    B4:
        return Result();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B7:
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B4;
        MultiLive.MultiLiveRoomBase.GetPartyMembers(/* … */);
        if (x0 == 0) goto B13;
        // cmp w8, w20
        if (ArmCondition.LE) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Int64.TryParse(/* … */);
        return Result();

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    private void UpdateConfirmMusicScoreDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        goto B10;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B10:
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B3;
        MultiLive.MultiLiveRoomBase.GetPartyMembers(/* … */);
        if (x0 == 0) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if ((w9 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B18:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayerMultiLiveFinalConfirmation.UpdateScoreConfirmCellViewData(/* … */);
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if (x2 == 0) goto B27;
        if (x0 == 0) goto B28;
        Dialog.ConfirmCustomRoomMusicScoreDialog.UpdateScoreInfo(/* … */);
        goto B14;

    B25:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        return;

    B26:
        UnresolvedCall();
        goto B29;

    B27:
        UnresolvedCall();
        goto B29;

    B28:
        UnresolvedCall();

    B29:

    B30:
        UnresolvedCall();
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;

    B37:
        // cmp w1, #1
        if (ArmCondition.NE) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B3;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateFinalConfirmView(int musicId, MusicDifficulty difficulty)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        ScreenLayerMultiLiveFinalConfirmation.GetMySelectedCustomMusicScoreDic(/* … */);
        ScreenLayerMultiLiveFinalConfirmation.GetAllPlayersSelectableCustomMusicScoreListDic(/* … */);
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        _ = MasterMusicVocalModel.Id;
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        _ = ScreenLayerMultiLiveFinalConfirmation.IsDifficultySelectDisabledForOwnerOnly;
        if (w0 == 0) goto B16;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        _ = MultiLive.MultiLiveRoomBase.IsMasterClient;
        goto B17;

    B16:

    B17:
        if (x23 == 0) goto B19;
        TailCall(Sekai.ScreenLayerMultiLiveCellPhone.SetupFinalConfirm);

    B19:
        UnresolvedCall();
    }

    private void UpdatePrepareDisplay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        System.Int64.ToString(/* … */);
        if (x20 == 0) goto B16;
        MultiLive.MatchingRoom.GetPlayerStatus(/* … */);
        // cmp w0, #6
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x21 == 0) goto B16;
        if (x0 == 0) goto B16;
        MultiFinalConfirmButtonContent.SwitchButtonState(/* … */);
        // cmp w20, #6
        if (ArmCondition.NE) goto B14;
        if (x0 == 0) goto B16;
        TailCall(Sekai.DifficultySelectContent.ConfirmDifficulty);

    B14:
        if (x0 == 0) goto B16;
        TailCall(Sekai.DifficultySelectContent.SelectDifficulty);

    B16:
        UnresolvedCall();
    }

    private void UpdateScoreConfirmCellViewData(string userId)
    {
        // Generated implementations: 1, 160 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x0 == 0) goto B64;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B63;
        if (x8 == 0) goto B64;
        if (x0 == 0) goto B64;
        CP.Realtime.Room.GetPlayer(/* … */);
        if (x8 == 0) goto B64;
        if (x0 == 0) goto B64;
        MultiLive.MatchingRoom.GetPlayerStatus(/* … */);
        if (x8 == 0) goto B64;
        if (x0 == 0) goto B64;
        _ = MultiLive.MultiLiveRoomBase.ScoreSelectType;
        // cmp w0, #1
        if (ArmCondition.NE) goto B21;
        if (x8 == 0) goto B64;
        if (x0 == 0) goto B64;
        MultiLive.MultiLiveRoomBase.GetMasterClient(/* … */);
        if (x8 == 0) goto B64;
        if (x0 == 0) goto B64;
        MultiLive.MultiLiveRoomBase.GetSelectedDifficulty(/* … */);
        if (x0 != 0) goto B17;

    B17:
        if (x8 == 0) goto B64;
        if (x0 == 0) goto B64;
        MultiLive.MultiLiveRoomBase.GetSelectedCustomScoreId(/* … */);
        if (x0 != 0) goto B28;

    B20:
        goto B29;

    B21:
        if (x8 == 0) goto B64;
        if (x0 == 0) goto B64;
        MultiLive.MultiLiveRoomBase.GetSelectedDifficulty(/* … */);
        if (x0 != 0) goto B25;

    B25:
        if (x8 == 0) goto B64;
        if (x0 == 0) goto B64;
        MultiLive.MultiLiveRoomBase.GetSelectedCustomScoreId(/* … */);
        if (x0 == 0) goto B20;

    B28:

    B29:
        System.String.IsNullOrEmpty(/* … */);
        if (x22 == 0) goto B64;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B34;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);

    B34:
        if ((w23 & (1UL << 0)) == 0) goto B43;
        // cmp w21, #6
        if (ArmCondition.NE) goto B71;
        if (x8 == 0) goto B64;
        if (x0 == 0) goto B64;
        MultiLive.MatchingRoom.GetDecidedPartyMusicId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B64;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B71;
        if (x26 == 0) goto B73;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x9 == 0) goto B71;
        goto B69;

    B43:
        ScreenLayerMultiLiveFinalConfirmation.GetCustomScoreDictionary(/* … */);
        if (x0 == 0) goto B64;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B71;
        if (x8 == 0) goto B64;
        Utility.UserDataUtility.GetResolvedDisplayUserName(/* … */);
        if (x9 == 0) goto B64;

    B69:
        if (x0 != 0) goto B51;
        goto B64;

    B71:
        if (x0 == 0) goto B64;

    B51:
        // cmp w21, #6
        UnresolvedCall();
        if (x0 == 0) goto B64;
        UnresolvedCall();
        if (x8 == 0) goto B64;
        if (x8 == 0) goto B64;
        if (x0 == 0) goto B64;
        MultiLive.MultiLiveRoomBase.GetMasterClient(/* … */);
        if (x8 == 0) goto B64;
        if (x0 == 0) goto B64;
        if (x8 == 0) goto B64;
        MultiLive.MatchingRoom.GetPlayerStatus(/* … */);
        if (x20 == 0) goto B64;
        if (x21 == 0) goto B64;
        // cmp w0, #6
        if (x8 == 0) goto B64;
        if (x0 == 0) goto B64;
        _ = MultiLive.MultiLiveRoomBase.ScoreSelectType;
        // cmp w0, #1

    B63:
        return;

    B73:
        if (x0 != 0) goto B51;

    B64:
        UnresolvedCall();
    }

    private void UpdateStampPoint(List<PlayerInfo> partyInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B22;
        ScreenLayerStamp.SetStampSize(/* … */);
        if (x20 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B31:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x8 == 0) goto B19;
        // cmp w24, w9
        if (ArmCondition.HS) goto B18;
        if (x0 == 0) goto B20;
        ScreenLayerStamp.RegisterRect(/* … */);
        goto B5;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
        goto B21;

    B19:
        UnresolvedCall();
        goto B21;

    B20:
        UnresolvedCall();

    B21:

    B22:
        UnresolvedCall();
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;

    B32:
        // cmp w1, #1
        if (ArmCondition.NE) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B17;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public ScreenLayerMultiLiveFinalConfirmation.DataShip get_DataShipSetting()
    {
        return Result();
    }

    private bool get_IsDifficultySelectDisabledForOwnerOnly()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        if (w0 == 0) goto B8;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = MultiLive.MultiLiveRoomBase.ScoreSelectType;
        // cmp w0, #1

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public void set_DataShipSetting(ScreenLayerMultiLiveFinalConfirmation.DataShip value)
    {
        return;
    }

    // Generated implementations without a unique parent method: 1.
}
