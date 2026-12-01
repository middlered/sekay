// Sekai.PutUserHomeRefreshAPI
namespace Sekai;

class PutUserHomeRefreshAPI
{
    public PutUserHomeRefreshAPI(RefreshableType[] types)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        CallConstructor<UserHomeRefreshRequest>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B13;
        UnresolvedCall();
        if (x21 == 0) goto B13;
        UnresolvedCall();
        if (x8 == 0) goto B13;

    B17:
        if (x26 == 0) goto B13;
        // cmp x21, x8
        if (ArmCondition.GE) goto B14;
        // cmp x21, x8
        if (ArmCondition.HS) goto B15;
        System.Enum.ToString(/* … */);
        // cmp x21, x8
        if (ArmCondition.HS) goto B15;
        UnresolvedCall();
        if (x8 != 0) goto B17;

    B13:
        UnresolvedCall();

    B14:
        return Result();

    B15:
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

    private void OnCallBack(APICore<UserHomeRefreshRequest, UserHomeRefreshResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B12;
        if (x8 == 0) goto B12;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B12;
        HomeUtility.CollectOwnedAutoExchangeMusicVocalIds(/* … */);
        if (x21 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x21 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (x21 == 0) goto B12;
        UserDataManager.UpdateAll(/* … */);

    B9:
        if (x8 == 0) goto B22;
        TailJumpIndirect(x3);

    B22:
        return;

    B12:
        UnresolvedCall();
    }

}
