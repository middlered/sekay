// Sekai.PostStreamVirtualLiveLogAPI
namespace Sekai;

class PostStreamVirtualLiveLogAPI
{
    public PostStreamVirtualLiveLogAPI()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        if (x8 == 0) goto B7;
        return Result();

    B7:
        UnresolvedCall();
    }

    public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B5;
        return Result();

    B5:
        if (x20 == 0) goto B12;
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 != 0) goto B11;

    B9:
        UnresolvedCall();

    B10:

    B11:
        UnresolvedCall();

    B12:
        System.Int64.ToString(/* … */);
        System.String.Format(/* … */);
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Call);

    B13:
        UnresolvedCall();
    }

    private void OnCallBack(APICore<UserStreamVirtualLiveLogRequest, EmptyResponse> apiCore)
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    public void SetupEnter(int virtualLiveId, int virtualLiveScheduleId, string roomId, int ticketId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        System.Guid.NewGuid(/* … */);
        System.Guid.ToString(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B3;
        UserDataManager.AddTemporaryCache(/* … */);
        UnresolvedCall();
        CallConstructor<UserStreamVirtualLiveLogRequest>(/* … */);
        if (x25 == 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return;

    B3:
        UnresolvedCall();
    }

    public void SetupLeave(int virtualLiveId, int virtualLiveScheduleId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B7;
        UserDataManager.TryGetTemporaryCache<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<UserStreamVirtualLiveLogRequest>(/* … */);
        if (x22 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return;

    B7:
        UnresolvedCall();
    }

}
