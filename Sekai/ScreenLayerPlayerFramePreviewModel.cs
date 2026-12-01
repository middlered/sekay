// Sekai.ScreenLayerPlayerFramePreviewModel
namespace Sekai;

class ScreenLayerPlayerFramePreviewModel
{
    public ScreenLayerPlayerFramePreviewModel(int playerFrameId, List<PlayerFramePartsLayoutItem> partsLayoutOverride, bool useMainUnitColorLayout = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B51;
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

    B51:
        CallConstructor<System.Object>(/* … */);
        ScreenLayerPlayerFramePreviewModel.CreateDisplayPlayerFrameModel(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        DeckUtility.GetMainDeck(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B35;
        if (x0 == 0) goto B35;
        UserDataManager.GetCard(/* … */);
        UnresolvedCall();
        CallConstructor<CardThumbnailViewDataBase>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        UserDataManager.GetHonorMissionMap(/* … */);
        if (x0 == 0) goto B35;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        if (x0 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B44:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        HonorUtility.TryFindUserHonorMission(/* … */);
        UnresolvedCall();
        CallConstructor<Honor.HonorInfo>(/* … */);
        if (x23 == 0) goto B34;
        UnresolvedCall();
        goto B11;

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B22:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        if (x0 == 0) goto B35;
        _ = UserInformationModel.UserName;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        if (x8 == 0) goto B35;
        if (x21 == 0) goto B35;
        _ = PlayerFrameModel.PlayerFrameId;
        if (x23 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        CallConstructor<FriendViewData>(/* … */);
        UnresolvedCall();
        Multiplay.MultiLiveUtility.CreateMyBasicInfo(/* … */);
        if (x0 == 0) goto B35;
        _ = PlayerFrameModel.PartsLayout;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        if (x0 == 0) goto B35;
        _ = UserInformationModel.UserName;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        if (x0 == 0) goto B35;
        _ = UserInformationModel.UserId;
        System.Int64.ToString(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;

    B45:
        // cmp w1, #1
        if (ArmCondition.NE) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x24 == 0) goto B22;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private PlayerFrameModel CreateDisplayPlayerFrameModel(int playerFrameId, List<PlayerFramePartsLayoutItem> partsLayoutOverride, bool useMainUnitColorLayout)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<PlayerFrameModel>(/* … */);
        return Result();

    B4:
        if (w21 == 0) goto B6;
        UnresolvedCall();
        goto B9;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        UserDataManager.GetUserPlayerFrame(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B9;
        CallConstructor<PlayerFrameModel>(/* … */);
        TailCall(Sekai.PlayerFrameUtility.CreateDisplayModel);

    B9:
        CallConstructor<PlayerFrameModel>(/* … */);
        TailCall(Sekai.PlayerFrameUtility.CreateDisplayModel);

    B10:
        UnresolvedCall();
    }

    public FriendViewData get_FriendViewData()
    {
        return Result();
    }

    public PlayerInfo get_PlayerCellData()
    {
        return Result();
    }

    private void set_FriendViewData(FriendViewData value)
    {
        TailCall(Unresolved);
    }

    private void set_PlayerCellData(PlayerInfo value)
    {
        TailCall(Unresolved);
    }

}
