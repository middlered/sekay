// Sekai.Service.VirtualLiveMessageShopService
namespace Sekai.Service;

class VirtualLiveMessageShopService
{
    public VirtualLiveMessageShopService()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        CallConstructor<Service.ServiceBase>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterResourceBoxes(/* … */);
        if (x0 == 0) goto B5;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public UniTask<bool> ExecuteAsyncIfNeeded(int virtualLiveId)
    {
        // Async MoveNext: 1960 bytes, 125 blocks, 47 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.MasterDataManager.GetMasterPaidVirtualLiveShopItem x1
        // Async call: Sekai.MasterDataManager.GetMasterPaidVirtualLivesByVirtualLiveId x1
        // Async call: Sekai.POSTUserPaidVirtualLiveShopAPI..ctor x1
        // Async call: Sekai.Service.ServiceBase.Check x1
        // Async call: Sekai.UserDataManager.HasUserPaidVirtualLive x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 2072 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private MasterResourceBox GetMasterResourceBox(int paidVirtualLiveId)
    {
        if (x10 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;
        goto B19;

    B18:
        // cmp x9, x8
        if (ArmCondition.EQ) goto B12;

    B19:
        if (x0 == 0) goto B14;
        if (x12 == 0) goto B14;
        // cmp w11, #1
        if (ArmCondition.LT) goto B18;

    B8:
        if (x13 == 0) goto B14;
        // cmp w13, w1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B8;
        goto B18;

    B12:

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    private void OnFinishAPI(APICore<EmptyRequest, UserPaidVirtualLiveShopItemResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x21 == 0) goto B10;
        UserDataManager.UpdateAll(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void OnInterruptionAPI()
    {
        return;
    }

}
