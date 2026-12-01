// Sekai.Mysekai.MysekaiSketchService
namespace Sekai.Mysekai;

class MysekaiSketchService
{
    public MysekaiSketchService()
    {
        TailCall(Sekai.Service.ServiceBase..ctor);
    }

    private void ExhibitionSketchFinish(APICore<UserMysekaiHousingExhibitionSketchRequest, SuiteUser> apicore, Action<APIState, int> callBack)
    {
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
        if (x20 == 0) goto B31;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B31;
        UserDataManager.UpdateAll(/* … */);
        if (x19 != 0) goto B25;

    B6:
        return;

    B7:
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        if (x22 == 0) goto B31;
        if (w8 == 0) goto B32;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B32;
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        // cmp w8, #2
        if (ArmCondition.LS) goto B32;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B32;
        UnresolvedCall();
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        // cmp w9, #4
        if (ArmCondition.LS) goto B32;
        UnresolvedCall();
        System.String.Concat(/* … */);
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B19:
        if (w8 == 0) goto B29;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        CP.LogUtility.LogError(/* … */);
        if (x19 == 0) goto B6;

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B31;
        CallIndirect(x8);
        return;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
    }

    public UniTask SendExhibitionSketchApi(int fixtureID, int mysekaiHousingExhibitionId, Action<APIState, int> onFinish, Action onInterruption)
    {
        // Async MoveNext: 2124 bytes, 119 blocks, 43 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.Api.PostUserMysekaiHousingExhibitionSketchApi..ctor x1
        // Async call: Sekai.ApiData.UserMysekaiHousingExhibitionSketchRequest..ctor x1
        // Async call: Sekai.MasterDataManager.GetMysekaiBlueprints x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetCurrentSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: Sekai.Service.ServiceBase.Check x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Int32.ToString x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Concat x1
        // Generated implementations: 5, 2244 bytes total.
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

    public UniTask SendSketchApi(int fixtureID, Action<APIState, int> onFinish, Action onInterruption)
    {
        // Async MoveNext: 2332 bytes, 133 blocks, 48 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.Api.PostUserMysekaiHousingSketchApi..ctor x1
        // Async call: Sekai.ApiData.UserMysekaiHousingSketchRequest..ctor x1
        // Async call: Sekai.MasterDataManager.GetMysekaiBlueprints x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetCurrentSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: Sekai.Service.ServiceBase.Check x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Int32.ToString x1
        // Async call: System.Int64.Parse x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Concat x1
        // Generated implementations: 5, 2452 bytes total.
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

    private void SketchFinish(APICore<UserMysekaiHousingSketchRequest, SuiteUser> apicore, Action<APIState, int> callBack)
    {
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
        if (x20 == 0) goto B31;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B31;
        UserDataManager.UpdateAll(/* … */);
        if (x19 != 0) goto B25;

    B6:
        return;

    B7:
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        if (x22 == 0) goto B31;
        if (w8 == 0) goto B32;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B32;
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        // cmp w8, #2
        if (ArmCondition.LS) goto B32;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B32;
        UnresolvedCall();
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        // cmp w9, #4
        if (ArmCondition.LS) goto B32;
        UnresolvedCall();
        System.String.Concat(/* … */);
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B19:
        if (w8 == 0) goto B29;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        CP.LogUtility.LogError(/* … */);
        if (x19 == 0) goto B6;

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B31;
        CallIndirect(x8);
        return;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
    }

}
