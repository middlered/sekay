// Sekai.Api.GetUserCustomMusicScorePublishedSearchApi
namespace Sekai.Api;

class GetUserCustomMusicScorePublishedSearchApi
{
    public GetUserCustomMusicScorePublishedSearchApi(MusicScoreSearchConditionRequest condition)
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

    private string BuildQueryString()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B16;
        // cmp w9, #1
        if (ArmCondition.LT) goto B6;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        if (x8 == 0) goto B16;

    B6:
        // cmp w9, #1
        if (ArmCondition.LT) goto B9;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        if (x8 == 0) goto B16;

    B9:
        Extensions.MusicDifficultyExtensions.IsValid(/* … */);
        if (w0 == 0) goto B13;
        if (x8 == 0) goto B16;
        Extensions.MusicDifficultyExtensions.ToDifficultyString(/* … */);
        System.String.Concat(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();

    B13:
        if (x8 == 0) goto B16;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        System.String.Join(/* … */);
        return Result();

    B16:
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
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
        if (x0 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = UserInformationModel.UserId;
        UnresolvedCall();
        System.String.Format(/* … */);
        Api.GetUserCustomMusicScorePublishedSearchApi.BuildQueryString(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        System.String.Concat(/* … */);

    B13:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Call(/* … */);
        return Result();

    B14:
        UnresolvedCall();
    }

    private void OnCallBack(APICore<EmptyRequest, CustomMusicScorePublishedSearchListResponse> apiCore)
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

}
