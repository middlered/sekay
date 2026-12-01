// Sekai.PutUserVirtualLiveScheduleAPI
namespace Sekai;

class PutUserVirtualLiveScheduleAPI
{
    public PutUserVirtualLiveScheduleAPI(UserVirtualLiveUpdateRequest request, PutUserVirtualLiveScheduleAPI.Type type, int virtualLiveId, int virtualLiveScheduleId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)
    {
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B30:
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        if (x8 == 0) goto B26;
        UnresolvedCall();
        if (x20 == 0) goto B26;
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B27;

    B14:
        if (w8 == 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B27;

    B17:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B27;

    B20:
        // cmp w8, #2
        if (ArmCondition.LS) goto B25;
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        if (x0 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B27;

    B23:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B25;
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Call(/* … */);
        return Result();

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnCallBack(APICore<UserVirtualLiveUpdateRequest, UserVirtualLiveUpdateResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (x21 == 0) goto B12;
        UserDataManager.UpdateAll(/* … */);

    B9:
        if (x8 == 0) goto B11;
        TailJumpIndirect(x3);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void Setup(UserVirtualLiveUpdateRequest request, PutUserVirtualLiveScheduleAPI.Type type, int virtualLiveId, int virtualLiveScheduleId)
    {
        UnresolvedCall();
        return;
    }

}
