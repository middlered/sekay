// Sekai.RankLive.Matching.FixOpponentView.PlayerViewData
namespace Sekai.RankLive.Matching;

class FixOpponentView.PlayerViewData
{
    public PlayerViewData(RankLivePlayerInfoPayload playerInfo, bool isOtherUser)
    {
        CardMemorialUtility.CanPlayMemorialAnimation(/* … */);
        TailCall(Sekai.RankLive.Matching.FixOpponentView.PlayerViewData..ctor);
    }

    public PlayerViewData(long userId, string userName, int cardId, bool isTrained, int rankId, bool shouldPlayMemorialAnimation)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B5;
        goto B6;

    B5:

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        AssetBundleNames.GetMemberCutOutName(/* … */);
        UnresolvedCall();
        // cmp w21, #0
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<CardMemorialMovieDataCreator>(/* … */);
        if (x20 == 0) goto B13;
        CardMemorialMovieDataCreator.Create(/* … */);
        goto B12;

    B11:

    B12:
        TailCall(Unresolved);

    B13:
        UnresolvedCall();
    }

}
