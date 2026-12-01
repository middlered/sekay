// Sekai.GetUserBillableLimitAgeAPI
namespace Sekai;

class GetUserBillableLimitAgeAPI
{
    public GetUserBillableLimitAgeAPI(int year, int month, int day)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

    public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B23:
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
        if (x0 == 0) goto B20;
        if (w8 == 0) goto B19;
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B19;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B19;
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B19;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B19;
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        // cmp w8, #5
        if (ArmCondition.LS) goto B19;
        UnresolvedCall();
        System.String.Concat(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Call);

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
    }

    private void OnCallBack(APICore<EmptyRequest, UserBillableLimitAgeReceiveResponse> apiCore)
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
