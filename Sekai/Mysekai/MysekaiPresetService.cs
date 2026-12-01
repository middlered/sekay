// Sekai.Mysekai.MysekaiPresetService
namespace Sekai.Mysekai;

class MysekaiPresetService
{
    public MysekaiPresetService()
    {
        TailCall(Sekai.Service.ServiceBase..ctor);
    }

    private void OnFinishAPI(APICore<UserMysekaiSiteHousingPresetSlotApplyRequest, UserMysekaiHousingEditLayoutResponse> apiCore)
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

    B7:
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        return;

    B10:
        UnresolvedCall();
    }

    private void OnInterruption()
    {
        return;
    }

    public UniTask<UserMysekaiHousingEditLayoutResponse> SendApplyPresetCell(List<UserMysekaiHousingEditLayoutRequest> editList, int groupID, int slotID)
    {
        // Async MoveNext: 2832 bytes, 160 blocks, 59 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.Api.PostUserMysekaiHousingPresetSlotApplyApi..ctor x1
        // Async call: Sekai.ApiData.UserMysekaiSiteHousingPresetSlotApplyRequest..ctor x1
        // Async call: Sekai.Service.ServiceBase.Check x1
        // Async call: System.Action..ctor x1
        // Async call: System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x3
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>.get_Value x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 3144 bytes total.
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

    public void SendChangeNamePresetCell(List<UserMysekaiSiteHousingPresetSlotNameRequest> nameList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<ApiData.UserMysekaiSiteHousingPresetSlotNameSaveRequest>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<Api.PostUserMysekaiHousingPresetSlotRenameApi>(/* … */);
        _ = APIExecutor.Instance;
        if (x0 == 0) goto B7;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public void SendDeletePresetCell(int groupID, int slotID, APICore<A, B>.OnAPIEventHandler onDeletePresetCell)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        if (x8 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<Api.DeleteUserMysekaiHousingPresetSlotApi>(/* … */);
        _ = APIExecutor.Instance;
        if (x0 == 0) goto B6;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public void SendSetPresetCell(string encodeThumbnail, int groupID, int slotID, APICore<A, B>.OnAPIEventHandler openSetPresetConfirmationDialog)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B11;
        if (x23 == 0) goto B11;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<ApiData.UserMysekaiSiteHousingPresetSaveRequest>(/* … */);
        if (x23 == 0) goto B11;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<Api.PostUserMysekaiHousingPresetSlotApi>(/* … */);
        _ = APIExecutor.Instance;
        if (x0 == 0) goto B11;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

}
