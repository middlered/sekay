// Sekai.Mysekai.MysekaiMissionService
namespace Sekai.Mysekai;

class MysekaiMissionService
{
    public MysekaiMissionService()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<ApiData.UserMysekaiNormalMissionRewardRequest>(/* … */);
        TailCall(Unresolved);
    }

    public void BulkReceive(int missionSheetId, List<int> normalMissionIds, Action<bool, UserMysekaiNormalMissionRewardResponse> onFinish)
    {
        if (x0 == 0) goto B2;
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiMissionService.ExecuteRewardApi);

    B2:
        UnresolvedCall();
    }

    private void ExecuteRewardApi(UserMysekaiNormalMissionRewardRequest request, Action<bool, UserMysekaiNormalMissionRewardResponse> onFinish)
    {
        // Generated implementations: 2, 784 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiMissionService.<>c__DisplayClass18_0>(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w21 == 0) goto B11;
        if (x0 == 0) goto B15;
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<Api.PostUserMysekaiTutorialNormalMissionRewardApi>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 != 0) goto B14;
        goto B15;

    B11:
        if (x0 == 0) goto B15;
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<Api.PostUserMysekaiNormalMissionRewardApi>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B15;

    B14:
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    public void Receive(int missionSheetId, int normalMissionId, Action<bool, UserMysekaiNormalMissionRewardResponse> onFinish)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B6;
        UnresolvedCall();
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        UnresolvedCall();
        Mysekai.MysekaiMissionService.ExecuteRewardApi(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public UserMysekaiGamedata get_CachedGameData()
    {
        return Result();
    }

    public bool get_IsCompleteSheet()
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiMissionService.<>c__DisplayClass14_0>(/* … */);
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        Mysekai.MysekaiMissionUtility.GetParentMission(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public bool get_IsFixturePossessionLevelUp()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        if (x8 == 0) goto B6;
        // cmp w19, w8
        return Result();

    B6:
        UnresolvedCall();
    }

    public bool get_IsMaterialPossessionLevelUp()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        if (x8 == 0) goto B6;
        // cmp w19, w8
        return Result();

    B6:
        UnresolvedCall();
    }

    public bool get_IsSekaiRankUp()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        if (x8 == 0) goto B6;
        // cmp w19, w8
        return Result();

    B6:
        UnresolvedCall();
    }

    public bool get_IsTracdeMachineLevelUp()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        if (x8 == 0) goto B6;
        // cmp w19, w8
        return Result();

    B6:
        UnresolvedCall();
    }

}
