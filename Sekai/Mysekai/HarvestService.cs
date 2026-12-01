// Sekai.Mysekai.HarvestService
namespace Sekai.Mysekai;

class HarvestService
{
    public HarvestService()
    {
        TailCall(Sekai.Service.ServiceBase..ctor);
    }

    public UniTask Execute(PostUserMysekaiHarvestApi postUserMysekaiHarvestApi, CancellationToken cancellationToken, Action onSuccess, Nullable<long> apiStartTimestamp)
    {
        // Async MoveNext: 1316 bytes, 72 blocks, 27 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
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

    public UniTask Execute(PostUserMysekaiTutorialHarvestApi postUserMysekaiHarvestApi, CancellationToken cancellationToken, Action onSuccess, Nullable<long> apiStartTimestamp)
    {
        // Async MoveNext: 1316 bytes, 72 blocks, 27 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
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

    private void OnFinishPostMysekaiHarvestAPI(APICore<UserMysekaiHarvestRequest, UserMysekaiHarvestHarvestResponse> apiCore, Action onSuccess, Nullable<long> apiStartTimestamp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B15;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B13;
        if (x23 == 0) goto B6;
        CallIndirect(x8);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B15;
        Mysekai.HarvestService.UpdateHarvestUser(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B15;
        Mysekai.HarvestService.UpdateHarvestObject(/* … */);
        _ = Mysekai.HarvestUserDataManager.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B15;
        if (x20 == 0) goto B15;
        goto B14;

    B13:

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void OnFinishPostMysekaiHarvestAPI(APICore<UserMysekaiHarvestRequest, UserMysekaiTutorialHarvestResponse> apiCore, Action onSuccess, Nullable<long> apiStartTimestamp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B16;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B14;
        if (x23 == 0) goto B6;
        CallIndirect(x8);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B16;
        Mysekai.HarvestService.UpdateHarvestUser(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B16;
        if (x20 == 0) goto B16;
        Mysekai.MysekaiTutorialStaminaLimited.Update(/* … */);
        _ = Mysekai.HarvestUserDataManager.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B16;
        if (x20 == 0) goto B16;
        goto B15;

    B14:

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    private void UpdateBreakTimeStacksAfterHarvest(int oldCurrentPoint, Nullable<long> apiStartTimestamp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B10;
        // cmp w20, w19
        if (ArmCondition.LE) goto B10;
        _ = Mysekai.HarvestUserDataManager.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x19 == 0) goto B11;
        Mysekai.HarvestUserDataManager.RemoveReflectedBreakTimeStacks(/* … */);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void UpdateHarvestObject(int siteId, MysekaiSiteHarvestFixtureTarget fixtureTarget)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateHarvestObjectEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B5:
        UnresolvedCall();
    }

    private void UpdateHarvestUser(SuiteUser updatedResources, List<UserResource> playerRankRewards, Nullable<long> apiStartTimestamp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        if (x8 == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B15;
        goto B9;

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;

    B15:
        UserDataManager.UpdateAll(/* … */);
        Mysekai.HarvestService.UpdateBreakTimeStacksAfterHarvest(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x20 == 0) goto B9;
        if (x8 == 0) goto B9;
        Mysekai.MysekaiPlayerRankUpData.UpdateData(/* … */);

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateHarvestUserEventData>(/* … */);
        if (x20 == 0) goto B9;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B9:
        UnresolvedCall();
    }

    public HarvestService.ExecuteStatus get_CurrentStatus()
    {
        return Result();
    }

    private void set_CurrentStatus(HarvestService.ExecuteStatus value)
    {
        return;
    }

    // Generated implementations without a unique parent method: 8.
}
