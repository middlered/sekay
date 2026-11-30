// Sekai.PostUserStoryAPI
namespace Sekai;

class PostUserStoryAPI
{
    public PostUserStoryAPI(string storyType, int episodeId)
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B9;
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
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Call(/* … */);
        return Result();

    B13:
        UnresolvedCall();
    }

    private void OnCallBack(APICore<EmptyRequest, UserStoryResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B21;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B6;
        goto B13;

    B6:
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x22 == 0) goto B12;
        // cmp w8, #0x193
        if (ArmCondition.NE) goto B12;
        System.String.op_Equality(/* … */);
        // cmp w0, #0
        goto B13;

    B12:

    B13:
        UnresolvedCall();
        if (x8 == 0) goto B21;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B21;
        if (x21 == 0) goto B21;
        UserDataManager.UpdateAll(/* … */);

    B18:
        if (x8 == 0) goto B20;
        TailJumpIndirect(x3);

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    public PostUserStoryAPIResult get_APIResult()
    {
        return Result();
    }

    private void set_APIResult(PostUserStoryAPIResult value)
    {
        TailCall(Unresolved);
    }

}
