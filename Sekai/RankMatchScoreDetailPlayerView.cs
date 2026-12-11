// Sekai.RankMatchScoreDetailPlayerView
namespace Sekai;

class RankMatchScoreDetailPlayerView
{
    public RankMatchScoreDetailPlayerView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private CardMemorialMoviePlayerData CreateMoviePlayerData(int cardId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<CardMemorialMovieDataCreator>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(Sekai.CardMemorialMovieDataCreator.Create);

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    private int GetHonorMissionProgress(UserProfileHonor userProfileHonor, UserHonorMission[] userHonorMissions)
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B10;
        _ = UserProfileHonor.Type;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterHonor(/* … */);
        if (x21 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B9;
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public void Initialize(RankLivePlayerInfoPayload playerInfo, UserProfileHonor[] userProfileHonors, UserHonorMission[] userHonorMissions, bool showDisconnectView = false)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x25 == 0) goto B15;
        if (x24 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;

    B6:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B9;
        RankMatchScoreDetailPlayerView.GetHonorMissionProgress(/* … */);
        // cmp w26, w8
        if (ArmCondition.LO) goto B18;
        goto B14;

    B9:
        // cmp w26, w8
        if (ArmCondition.HS) goto B14;

    B18:
        // cmp w9, w8
        if (ArmCondition.LT) goto B6;

    B19:
        if (x0 == 0) goto B15;
        MultiLivePlayerCellCommonInfo.SetupDefaultBaseColor(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public UniTask PlayMemorialAnimationAsync(int cardId, bool shouldPlayMemorialAnimation, CancellationToken ct)
    {
        // Async MoveNext: 1272 bytes, 83 blocks, 34 conditional branches.
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer..ctor x1
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.PlayAsync x1
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.SetMoviePlayer x1
        // Async call: Sekai.CriMoviePlayer.Deactivate x1
        // Async call: Sekai.MultiLivePlayerCellCommonInfo.get_CardRawImage x1
        // Async call: Sekai.RankMatchScoreDetailPlayerView.CreateMoviePlayerData x1
        // Async call: UnityEngine.Object.op_Equality x2
        // Generated implementations: 2, 1284 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask StopMemorialAnimationAsync()
    {
        // Async MoveNext: 984 bytes, 62 blocks, 26 conditional branches.
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.StopAsync x1
        // Generated implementations: 2, 996 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
