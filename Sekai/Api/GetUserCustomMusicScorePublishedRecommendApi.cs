// Sekai.Api.GetUserCustomMusicScorePublishedRecommendApi
namespace Sekai.Api;

class GetUserCustomMusicScorePublishedRecommendApi
{
    public GetUserCustomMusicScorePublishedRecommendApi(IEnumerable<int> recentPlayedMusicIds, IEnumerable<int> totalPlayedMusicIds, IEnumerable<int> randomMusicIdsExcludingPlayHistory, MusicDifficulty musicDifficulty)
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
        UnresolvedCall();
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
        if (x0 == 0) goto B27;
        if (x0 == 0) goto B27;
        _ = UserInformationModel.UserId;
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B14;
        System.String.Join<__Il2CppFullySharedGenericType>(/* … */);
        System.String.Concat(/* … */);
        if (x21 == 0) goto B27;
        UnresolvedCall();

    B14:
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B17;
        System.String.Join<__Il2CppFullySharedGenericType>(/* … */);
        System.String.Concat(/* … */);
        if (x21 == 0) goto B27;
        UnresolvedCall();

    B17:
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B20;
        System.String.Join<__Il2CppFullySharedGenericType>(/* … */);
        System.String.Concat(/* … */);
        if (x21 == 0) goto B27;
        UnresolvedCall();

    B20:
        Extensions.MusicDifficultyExtensions.IsValid(/* … */);
        if (w0 == 0) goto B23;
        Extensions.MusicDifficultyExtensions.ToDifficultyString(/* … */);
        System.String.Concat(/* … */);
        if (x21 == 0) goto B27;
        UnresolvedCall();
        goto B24;

    B23:
        if (x21 == 0) goto B27;

    B24:
        // cmp w8, #1
        if (ArmCondition.LT) goto B26;
        System.String.Join(/* … */);
        System.String.Concat(/* … */);

    B26:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Call(/* … */);
        return Result();

    B27:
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
