// Sekai.Mysekai.MysekaiInventoryService
namespace Sekai.Mysekai;

class MysekaiInventoryService
{
    public MysekaiInventoryService()
    {
        TailCall(Sekai.Service.ServiceBase..ctor);
    }

    private void OnFinishAPI<A, B>(APICore<A, B> apiCore, ContentListType contentListType, Action onCallback)
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B9;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B5;
        TailCall(Sekai.Mysekai.MysekaiInventoryService.UpdateUserData<object, __Il2CppFullySharedGenericType>);

    B5:
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x19 == 0) goto B9;
        return;

    B9:
        UnresolvedCall();
    }

    public UniTask SendDisassembleApi(object selectedObj, ContentListType contentListType, Action onCallback)
    {
        // Async MoveNext: 2448 bytes, 136 blocks, 46 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x3
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x3
        // Async call: Sekai.APIExecutor.get_Instance x3
        // Async call: Sekai.Api.PostUserMysekaiDisassembleFixtureApi..ctor x1
        // Async call: Sekai.Api.PostUserMysekaiRecycleMaterialApi..ctor x1
        // Async call: Sekai.Api.PostUserMysekaiRecycleToolApi..ctor x1
        // Async call: Sekai.ApiData.UserMysekaiFixtureDisassembleRequest..ctor x1
        // Async call: Sekai.ApiData.UserMysekaiRecycleMaterialRequest..ctor x1
        // Async call: Sekai.ApiData.UserMysekaiRecycleToolRequest..ctor x1
        // Async call: Sekai.Mysekai.MysekaiInventoryUtility.GetViewData x1
        // Async call: Sekai.Service.ServiceBase.Check x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 6, 2824 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static void UpdateUserData<A, B>(APICore<A, B> apiCore, ContentListType contentListType, Action onCallback)
    {
        if (x8 != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B23;
        UnresolvedCall();

    B23:
        if (x20 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B9;
        // cmp w11, w10
        if (ArmCondition.LO) goto B9;
        // cmp x9, x8
        if (ArmCondition.NE) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        UserDataManager.UpdateAll(/* … */);

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B24;
        // cmp w11, w10
        if (ArmCondition.LO) goto B24;
        // cmp x9, x8
        if (ArmCondition.NE) goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        UserDataManager.UpdateAll(/* … */);

    B24:
        Mysekai.MysekaiInventoryUtility.OpenCreateResponseDialog<object, __Il2CppFullySharedGenericType>(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B17;
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

}
