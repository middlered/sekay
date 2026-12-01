// Sekai.VirtualBoothShop.CollectionGachaService
namespace Sekai.VirtualBoothShop;

class CollectionGachaService
{
    public CollectionGachaService(CollectionGachaService.ICollectionGachaServiceHandler responseHandler)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public void ExecuteSpinApi(int gachaId, int behaviourId, int virtualLiveId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<CustomProfileCollectionGachaExecuteAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B4;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private void OnFinishSpinApi(APICore<CustomProfileCollectionGachaExecuteRequest, CustomProfileCollectionGachaExecuteResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B21;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B10;
        if (x19 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B18;

    B10:
        if (x19 == 0) goto B16;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B20;

    B16:
        return;

    B17:

    B18:
        TailJumpIndirect(x3);

    B19:

    B20:
        TailJumpIndirect(x2);

    B21:
        UnresolvedCall();
    }

    public void ReExecuteSpinApi()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<CustomProfileCollectionGachaExecuteAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B4;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public int get_LastBehaviourId()
    {
        return Result();
    }

    public int get_LastGachaId()
    {
        return Result();
    }

    private void set_LastBehaviourId(int value)
    {
        return;
    }

    private void set_LastGachaId(int value)
    {
        return;
    }

}
