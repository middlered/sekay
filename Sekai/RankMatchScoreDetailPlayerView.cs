// Sekai.RankMatchScoreDetailPlayerView
namespace Sekai;

class RankMatchScoreDetailPlayerView
{
    public RankMatchScoreDetailPlayerView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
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
        // Generated implementations: 1, 44 bytes total.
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
        if (ArmCondition.LT) goto B11;

    B6:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B9;
        RankMatchScoreDetailPlayerView.GetHonorMissionProgress(/* … */);
        // cmp w26, w8
        if (ArmCondition.LO) goto B10;
        goto B14;

    B9:
        // cmp w26, w8
        if (ArmCondition.HS) goto B14;

    B10:
        // cmp w9, w8
        if (ArmCondition.LT) goto B6;

    B11:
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

}
