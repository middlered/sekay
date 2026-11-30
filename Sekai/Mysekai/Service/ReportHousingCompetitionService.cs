// Sekai.Mysekai.Service.ReportHousingCompetitionService
namespace Sekai.Mysekai.Service;

class ReportHousingCompetitionService
{
    public ReportHousingCompetitionService(long reportedUserId, int mysekaiHousingCompetitionId, string location, CommunityReportUtility.CommunityReportType[] communityReportTypes, UserMysekaiHousingCompetitionReportPartType[] reportPartTypes)
    {
        // Generated implementations: 2, 224 bytes total.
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

    B2:
        CallConstructor<Service.ServiceBase>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        if (x8 == 0) goto B17;
        UnresolvedCall();
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x22 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x21 != 0) goto B16;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B17:
        UnresolvedCall();
    }

    public UniTask<bool> ExecuteAsync()
    {
        // Async MoveNext: 1684 bytes, 81 blocks, 29 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.Api.PostUserReportMysekaiHousingCompetitionApi..ctor x1
        // Async call: Sekai.ApiData.UserReportMysekaiHousingCompetitionRequest..ctor x1
        // Async call: Sekai.Service.ServiceBase.Check x1
        // Async call: Sekai.UserReportReason..ctor x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1796 bytes total.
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

    private void OnFinishAPI(APICore<UserReportMysekaiHousingCompetitionRequest, EmptyResponse> apiCore)
    {
        if (x1 == 0) goto B4;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B3;

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    private void OnInterruption()
    {
        return;
    }

}
