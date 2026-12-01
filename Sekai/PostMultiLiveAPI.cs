// Sekai.PostMultiLiveAPI
namespace Sekai;

class PostMultiLiveAPI
{
    public PostMultiLiveAPI(MultiLiveBootData bootData, MultiLiveRoomMatchingController matchingController)
    {
        // Generated implementations: 1, 112 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B64;

    B63:
        CallConstructor<APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 != 0) goto B6;
        goto B60;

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
        UnresolvedCall();
        if (w8 != 0) goto B63;

    B64:
        UnresolvedCall();
        CallConstructor<APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B60;

    B6:
        if (x0 == 0) goto B60;
        MultiLive.MultiLiveRoomBase.GetPartyMembers(/* … */);
        UnresolvedCall();
        CallConstructor<MultiLiveRequest>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B60;
        if (x8 == 0) goto B60;
        if (x8 == 0) goto B60;
        if (x22 == 0) goto B60;
        PostMultiLiveAPI.GetUserId(/* … */);
        PostMultiLiveAPI.GetUserId(/* … */);
        PostMultiLiveAPI.GetUserId(/* … */);
        PostMultiLiveAPI.GetUserId(/* … */);
        PostMultiLiveAPI.GetUserId(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B60;
        System.Int64.ToString(/* … */);
        if (x22 == 0) goto B60;
        MultiLive.MatchingRoom.GetPlayerSelectedMusicId(/* … */);
        if (x23 == 0) goto B60;
        System.Int64.ToString(/* … */);
        if (x22 == 0) goto B60;
        MultiLive.MatchingRoom.GetPlayerSelectedMusicId(/* … */);
        if (x23 == 0) goto B60;
        System.Int64.ToString(/* … */);
        if (x22 == 0) goto B60;
        MultiLive.MatchingRoom.GetPlayerSelectedMusicId(/* … */);
        if (x23 == 0) goto B60;
        System.Int64.ToString(/* … */);
        if (x22 == 0) goto B60;
        MultiLive.MatchingRoom.GetPlayerSelectedMusicId(/* … */);
        if (x23 == 0) goto B60;
        System.Int64.ToString(/* … */);
        if (x22 == 0) goto B60;
        MultiLive.MatchingRoom.GetPlayerSelectedMusicId(/* … */);
        if (x8 == 0) goto B60;
        if (x0 == 0) goto B60;
        UnresolvedCall();
        if (x19 == 0) goto B60;
        if (x8 == 0) goto B60;
        if (x9 == 0) goto B60;
        if (x22 == 0) goto B60;
        if ((w9 & (1UL << 0)) == 0) goto B69;
        goto B71;

    B69:
        if (x9 == 0) goto B60;

    B71:
        if (x9 == 0) goto B60;
        if (x9 == 0) goto B60;
        if (x8 == 0) goto B60;
        if (x0 == 0) goto B60;
        _ = MultiLive.MultiLiveRoomBase.IsPrivateRoom;
        if (x0 == 0) goto B60;
        _ = MultiLive.MultiLiveRoomBase.IsPrivateRoom;
        if (w0 == 0) goto B51;
        UnresolvedCall();
        CallConstructor<UserPrivateRoomSettings>(/* … */);
        if (x8 == 0) goto B60;
        System.Enum.ToString(/* … */);
        if (x22 == 0) goto B60;
        UnresolvedCall();
        if (x0 == 0) goto B60;
        _ = MultiLive.MultiLiveRoomBase.TotalPowerLowerLimit;
        if (x0 == 0) goto B60;
        _ = MultiLive.MultiLiveRoomBase.TotalPowerUpperLimit;
        if (x0 == 0) goto B60;
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        if (w0 == 0) goto B49;
        if (x0 == 0) goto B60;
        MultiLive.MultiLiveRoomBase.GetCustomRoomSettingData(/* … */);
        if (w8 == 0) goto B75;
        if (x23 != 0) goto B48;
        goto B45;

    B75:
        UnresolvedCall();
        if (x23 != 0) goto B48;

    B45:
        if (w9 != 0) goto B47;
        UnresolvedCall();

    B47:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B48:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        UnresolvedCall();

    B49:
        if (x0 == 0) goto B60;
        UnresolvedCall();

    B51:
        if (x8 == 0) goto B60;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B56;
        _ = ApplicationLocalSettings.EventBoostConsumeCount;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B60;
        CP.MathUtility.ClampMax(/* … */);
        if (x22 == 0) goto B60;

    B56:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B60;
        if (x8 == 0) goto B60;
        if (x21 == 0) goto B60;
        UserDataManager.set_LiveBeforeBoost(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B81;
        if (x0 == 0) goto B60;
        UnresolvedCall();

    B81:
        return Result();

    B60:
        UnresolvedCall();
    }

    public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        if (x1 == 0) goto B9;
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 != 0) goto B8;

    B6:
        UnresolvedCall();

    B7:

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Call);
    }

    private long GetUserId(List<PlayerInfo> partyInfo, int index)
    {
        // Generated implementations: 1, 20 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        System.Int64.Parse(/* … */);

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private void OnCallBack(APICore<MultiLiveRequest, MultiLiveResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        if (x8 == 0) goto B11;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B11;
        if (x21 == 0) goto B11;
        UserDataManager.UpdateAll(/* … */);

    B8:
        if (x8 == 0) goto B10;
        TailJumpIndirect(x3);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

}
