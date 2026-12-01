// Sekai.Mysekai.MysekaiLayoutEditService
namespace Sekai.Mysekai;

class MysekaiLayoutEditService
{
    public MysekaiLayoutEditService()
    {
        TailCall(Sekai.Service.ServiceBase..ctor);
    }

    private void OnCallBackResponse(APICore<UserMysekaiHousingEditLayoutRequest, UserMysekaiHousingEditLayoutResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x21 == 0) goto B10;
        UserDataManager.UpdateAll(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B7:
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        return;

    B10:
        UnresolvedCall();
    }

    private void OnTutorialCallBackResponse(APICore<UserMysekaiHousingEditLayoutRequest, UserMysekaiHousingEditLayoutResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x21 == 0) goto B10;
        UserDataManager.UpdateAll(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B7:
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        return;

    B10:
        UnresolvedCall();
    }

    public UniTask<UserMysekaiHousingEditLayoutResponse> PostUserMysekaiSaveLayout(int siteId, MysekaiSiteModel model, Nullable<int> phenomenaId)
    {
        // Async MoveNext: 2372 bytes, 145 blocks, 49 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x2
        // Async call: Sekai.APIExecutor.get_Instance x2
        // Async call: Sekai.Api.PostUserMysekaiHousingLayoutApi..ctor x1
        // Async call: Sekai.Api.PostUserMysekaiTutorialLayoutApi..ctor x1
        // Async call: Sekai.ApiData.UserMysekaiHousingEditLayoutRequest..ctor x1
        // Async call: Sekai.ApiData.UserMysekaiSiteHousingLayoutData.CreateLayoutData x1
        // Async call: Sekai.ApiData.UserMysekaiSiteHousingLayoutEdit..ctor x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.GetGridDataAll x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SurfaceAppearanceFloorData x3
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SurfaceAppearanceWallData x3
        // Async call: Sekai.Service.ServiceBase.Check x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 2484 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
