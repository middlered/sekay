// Sekai.PostUserVirtualLiveWaitingRoomLogAPI
namespace Sekai;

class PostUserVirtualLiveWaitingRoomLogAPI
{
    public PostUserVirtualLiveWaitingRoomLogAPI(PostUserVirtualLiveWaitingRoomLogAPI.Setting setting)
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<UserVirtualLiveWaitingRoomLogRequest>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x19 == 0) goto B16;
        System.Enum.ToString(/* … */);
        if (x21 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UserVirtualLiveLobbyAction>(/* … */);
        PostUserVirtualLiveWaitingRoomLogAPI.Setting.GetStampUsages(/* … */);
        if (x22 == 0) goto B16;
        UnresolvedCall();
        PostUserVirtualLiveWaitingRoomLogAPI.Setting.GetAvatarMotionUsage(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B16;
        UnresolvedCall();
        if (x8 == 0) goto B16;
        return Result();

    B16:
        UnresolvedCall();
    }

    public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)
    {
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B22:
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
        if (x0 == 0) goto B19;
        if (w8 == 0) goto B18;
        UnresolvedCall();
        System.Int64.ToString(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B18;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B18;
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B18;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B18;
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        // cmp w8, #5
        if (ArmCondition.LS) goto B18;
        UnresolvedCall();
        // cmp w8, #6
        if (ArmCondition.LS) goto B18;
        UnresolvedCall();
        System.String.Concat(/* … */);
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Call);

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
    }

    private void OnCallBack(APICore<UserVirtualLiveWaitingRoomLogRequest, EmptyResponse> apiCore)
    {
        if (x1 == 0) goto B5;
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B4;
        TailJumpIndirect(x3);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

}
