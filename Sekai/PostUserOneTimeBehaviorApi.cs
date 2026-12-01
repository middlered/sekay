// Sekai.PostUserOneTimeBehaviorApi
namespace Sekai;

class PostUserOneTimeBehaviorApi
{
    public PostUserOneTimeBehaviorApi(OneTimeBehaviorType type)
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
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        if (x1 == 0) goto B4;
        CallIndirect(x9);

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B8;
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        if (x0 == 0) goto B8;
        System.String.ToUpper(/* … */);
        System.String.Format(/* … */);
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Call(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    private void OnCallBack(APICore<EmptyRequest, SuiteUserCommonResponse> apiCore)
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
