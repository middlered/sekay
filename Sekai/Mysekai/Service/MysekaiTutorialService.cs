// Sekai.Mysekai.Service.MysekaiTutorialService
namespace Sekai.Mysekai.Service;

class MysekaiTutorialService
{
    public MysekaiTutorialService()
    {
        TailCall(Sekai.Service.ServiceBase..ctor);
    }

    public UniTask<bool> Execute(int sectionId)
    {
        // Async MoveNext: 1448 bytes, 81 blocks, 31 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.Api.PutUserMysekaiTutorialApi..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1556 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnFinishAPI(APICore<EmptyRequest, UserMysekaiTutorialResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (x20 == 0) goto B13;
        UserDataManager.UpdateAll(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (x20 == 0) goto B13;
        UserDataManager.UpdateMysekaiTodayPhenomena(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        TailCall(Sekai.UserDataManager.UpdateMissionRequireData);

    B10:
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        return;

    B13:
        UnresolvedCall();
    }

    public UserMysekaiGamedata get_CachedGameData()
    {
        return Result();
    }

    public int get_CachedMissionSheetId()
    {
        return Result();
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

    public bool get_IsMissionComplete()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B8;
        // cmp w8, w9
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public bool get_IsObtainResoureces()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B5;
        // cmp w8, #0
        return Result();

    B5:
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

    public UserMysekaiTutorialResponse get_Response()
    {
        return Result();
    }

    private void set_Response(UserMysekaiTutorialResponse value)
    {
        TailCall(Unresolved);
    }

}
