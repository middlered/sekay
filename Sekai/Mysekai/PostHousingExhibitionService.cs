// Sekai.Mysekai.PostHousingExhibitionService
namespace Sekai.Mysekai;

class PostHousingExhibitionService
{
    public PostHousingExhibitionService()
    {
        TailCall(Sekai.Service.ServiceBase..ctor);
    }

    private void IdSearchVisitApiFinish(APICore<EmptyRequest, UserMysekaiHousingExhibitionEntryResponse> apicore, Action<APICore<EmptyRequest, UserMysekaiHousingExhibitionEntryResponse>> callBack)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B6;
        if (x21 == 0) goto B9;
        TailJumpIndirect(x3);

    B6:
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void RandomVisitApiFinish(APICore<EmptyRequest, UserMysekaiHousingExhibitionEntryResponse> apicore, Action<APICore<EmptyRequest, UserMysekaiHousingExhibitionEntryResponse>> callBack)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B6;
        if (x21 == 0) goto B9;
        TailJumpIndirect(x3);

    B6:
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public UniTask SendIdSearchVisitApi(int mysekaiHousingExhibitionId, Action<APICore<EmptyRequest, UserMysekaiHousingExhibitionEntryResponse>> onFinish, Action onInterruption)
    {
        // Async MoveNext: 1404 bytes, 76 blocks, 28 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.Api.PostUserMysekaiHousingExhibitionEntryApi..ctor x1
        // Async call: Sekai.Service.ServiceBase.Check x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1628 bytes total.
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

    public UniTask SendRandomVisitApi(Action<APICore<EmptyRequest, UserMysekaiHousingExhibitionEntryResponse>> onFinish, Action onInterruption)
    {
        // Async MoveNext: 1396 bytes, 76 blocks, 28 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.Api.PostUserMysekaiHousingExhibitionEntryForRandomVisitApi..ctor x1
        // Async call: Sekai.Service.ServiceBase.Check x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1620 bytes total.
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

}
