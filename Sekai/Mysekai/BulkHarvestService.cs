// Sekai.Mysekai.BulkHarvestService
namespace Sekai.Mysekai;

class BulkHarvestService
{
    public BulkHarvestService()
    {
        TailCall(Sekai.Service.ServiceBase..ctor);
    }

    public UniTask<BulkHarvestExecuteResult> Execute(PostUserMysekaiBulkHarvestApi postUserMysekaiBulkHarvestApi, CancellationToken cancellationToken)
    {
        // Async MoveNext: 1900 bytes, 93 blocks, 35 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.Service.ServiceBase.Check x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.String.op_Equality x1
        // Generated implementations: 3, 2012 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnFinishAPI(APICore<UserMysekaiSiteBulkHarvestRequest, UserMysekaiSiteBulkHarvestResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B13;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B13;
        Mysekai.BulkHarvestService.UpdateHarvestUser(/* … */);
        _ = Mysekai.HarvestUserDataManager.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (x21 == 0) goto B13;
        goto B10;

    B9:

    B10:
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        return;

    B13:
        UnresolvedCall();
    }

    private void OnInterruption()
    {
        return;
    }

    private void UpdateHarvestUser(SuiteUser updatedResources, List<UserResource> playerRankRewards)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        UserDataManager.UpdateAll(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x20 == 0) goto B9;
        if (x8 == 0) goto B9;
        Mysekai.MysekaiPlayerRankUpData.UpdateData(/* … */);

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateHarvestUserEventData>(/* … */);
        if (x20 == 0) goto B9;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B9:
        UnresolvedCall();
    }

}
