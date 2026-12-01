// Sekai.PostUserMultiLiveAPI
namespace Sekai;

class PostUserMultiLiveAPI
{
    public PostUserMultiLiveAPI(MultiLiveBootData bootData, MultiLiveRoomMatchingController matchingController)
    {
        // Generated implementations: 1, 112 bytes total.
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

    B2:
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        CallConstructor<APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<UserMultiLiveRequest>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B42;
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B42;
        UnresolvedCall();
        if (x19 == 0) goto B42;
        if (x8 == 0) goto B42;
        if (x9 == 0) goto B42;
        if (x23 == 0) goto B42;
        if ((w9 & (1UL << 0)) == 0) goto B47;
        goto B49;

    B47:
        if (x9 == 0) goto B42;

    B49:
        if (x9 == 0) goto B42;
        if (x9 == 0) goto B42;
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B42;
        _ = MultiLive.MultiLiveRoomBase.IsPrivateRoom;
        Extensions.MusicCategoryExtensions.GetCategoryName(/* … */);
        if (x23 == 0) goto B42;
        UnresolvedCall();
        if (x0 == 0) goto B42;
        _ = MultiLive.MultiLiveRoomBase.IsPrivateRoom;
        if (w0 == 0) goto B36;
        UnresolvedCall();
        CallConstructor<UserPrivateRoomSettings>(/* … */);
        if (x8 == 0) goto B42;
        System.Enum.ToString(/* … */);
        if (x23 == 0) goto B42;
        UnresolvedCall();
        if (x0 == 0) goto B42;
        _ = MultiLive.MultiLiveRoomBase.TotalPowerLowerLimit;
        if (x0 == 0) goto B42;
        _ = MultiLive.MultiLiveRoomBase.TotalPowerUpperLimit;
        if (x0 == 0) goto B42;
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        if (w0 == 0) goto B34;
        if (x0 == 0) goto B42;
        MultiLive.MultiLiveRoomBase.GetCustomRoomSettingData(/* … */);
        if (w8 == 0) goto B52;
        if (x25 != 0) goto B33;
        goto B53;

    B52:
        UnresolvedCall();
        if (x25 != 0) goto B33;

    B53:
        if (w9 != 0) goto B54;
        UnresolvedCall();

    B54:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B33:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        UnresolvedCall();

    B34:
        if (x0 == 0) goto B42;
        UnresolvedCall();

    B36:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B40;
        _ = ApplicationLocalSettings.EventBoostConsumeCount;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B42;
        CP.MathUtility.ClampMax(/* … */);
        if (x24 == 0) goto B42;

    B40:
        if (x0 == 0) goto B42;
        MultiLive.MatchingRoom.GetLiveId(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B59;
        if (x0 == 0) goto B42;
        UnresolvedCall();

    B59:
        return Result();

    B42:
        UnresolvedCall();
    }

    public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B12;
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Call(/* … */);
        return Result();

    B12:
        UnresolvedCall();
    }

    private void OnCallBack(APICore<UserMultiLiveRequest, UserMultiLiveResponse> apiCore)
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
