// Sekai.PostUserLiveAPI
namespace Sekai;

class PostUserLiveAPI
{
    public PostUserLiveAPI(int musicId, int musicDifficultyId, int deckId, int boostCount, int musicVocalId, bool isAuto = false, MusicCategory musicCategory = (MusicCategory)2, string customMusicScoreId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        CallConstructor<APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        Extensions.MusicCategoryExtensions.GetCategoryName(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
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
        UnresolvedCall();
        CallConstructor<UserLiveRequest>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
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

    private void OnCallBack(APICore<UserLiveRequest, UserLive> apiCore)
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

}
