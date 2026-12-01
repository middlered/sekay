// Sekai.Service.MusicScoreSaveDraftServiceBase<__Il2CppFullySharedGenericType>
namespace Sekai.Service;

class MusicScoreSaveDraftServiceBase<__Il2CppFullySharedGenericType>
{
    protected MusicScoreSaveDraftServiceBase(int slotNo, TRequest request)
    {
        CallConstructor<Service.ServiceBase>(/* … */);
        // cmp w8, #0
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public UniTask<UserCustomMusicScoreDraftListResponse> ExecuteAsync()
    {
        // Generated implementations: 1, 20 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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

    protected virtual void OnFinishAPI(APICore<TRequest, UserCustomMusicScoreDraftListResponse> apiCore)
    {
        if (x1 == 0) goto B7;
        // cmp w9, #0x12
        if (ArmCondition.NE) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B3:
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        return;

    B7:
        UnresolvedCall();
    }

    protected virtual void OnInterruption()
    {
        return;
    }

    private APIErrorHandleActionAssign OverrideAPIErrorChangeHandler(UnityWebRequestClient httpInfo, ClientErrorInfomation clientErrorInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B6;
        if (x8 == 0) goto B6;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<APIErrorHandleActionAssign>(/* … */);
        return Result();

    B6:
        return Result();
    }

    public void SetAfterErrorDetectionType(APICoreParam.AfterErrorDetectionType type)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public bool get_IsBanned()
    {
        UnresolvedCall();
        return Result();
    }

    public bool get_IsError()
    {
        // cmp w8, #3
        return Result();
    }

    private void set_IsBanned(bool value)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

}
