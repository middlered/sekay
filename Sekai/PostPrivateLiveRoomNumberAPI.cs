// Sekai.PostPrivateLiveRoomNumberAPI
namespace Sekai;

class PostPrivateLiveRoomNumberAPI
{
    public PostPrivateLiveRoomNumberAPI(PrivateRoomType privateRoomType, Nullable<LiveRuleType> liveRuleType, string roomId)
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<PrivateRoomNumberRequest>(/* … */);
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        if (x23 == 0) goto B17;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if ((w9 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B21;

    B11:
        goto B15;

    B20:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B13:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        System.Enum.ToString(/* … */);

    B15:
        if (x21 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B17:
        UnresolvedCall();
    }

    public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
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
        if (x0 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Call(/* … */);
        return Result();

    B13:
        UnresolvedCall();
    }

    private void OnCallBack(APICore<PrivateRoomNumberRequest, PrivateRoomNumberPayload> apiCore)
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

}
