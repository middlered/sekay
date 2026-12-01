// Sekai.StoryFavorite.PostShareStoryFavoriteAPI
namespace Sekai.StoryFavorite;

class PostShareStoryFavoriteAPI
{
    public PostShareStoryFavoriteAPI(PostShareStoryFavoriteRequest request)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)
    {
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B28:
        if (x1 == 0) goto B4;
        CallIndirect(x9);

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        if (x8 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B23;
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B9:
        if (w8 == 0) goto B24;
        UnresolvedCall();
        if (x8 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B13:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B24;
        UnresolvedCall();
        if (x8 == 0) goto B23;
        if (x21 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B17:
        // cmp w8, #2
        if (ArmCondition.LS) goto B24;
        UnresolvedCall();
        if (x8 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B21:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B24;
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Call(/* … */);
        return Result();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnCallBack(APICore<PostShareStoryFavoriteRequest, SuiteUserCommonResponse> apiCore)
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
