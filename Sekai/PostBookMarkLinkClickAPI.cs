// Sekai.PostBookMarkLinkClickAPI
namespace Sekai;

class PostBookMarkLinkClickAPI
{
    public PostBookMarkLinkClickAPI(long userId, StoryType storyType, int storyId, int storyEpisodeId, int talkId)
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
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B39:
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
        UnresolvedCall();
        if (x20 == 0) goto B36;
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B12:
        if (w8 == 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B15:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B18:
        // cmp w8, #2
        if (ArmCondition.LS) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B21:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B24;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B24:
        // cmp w8, #4
        if (ArmCondition.LS) goto B34;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B27:
        if (w8 == 0) goto B33;

    B28:
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        System.String.Format(/* … */);
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Call(/* … */);
        return Result();

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B28;

    B33:
        UnresolvedCall();
        goto B28;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();

    B36:
        UnresolvedCall();
    }

    private void OnCallBack(APICore<EmptyRequest, EmptyResponse> apiCore)
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

}
