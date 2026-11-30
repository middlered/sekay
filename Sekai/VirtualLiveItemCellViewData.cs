// Sekai.VirtualLiveItemCellViewData
namespace Sekai;

class VirtualLiveItemCellViewData
{
    public VirtualLiveItemCellViewData()
    {
        TailCall(System.Object..ctor);
    }

    public void AddStartTempLimitTimestamp(long startTempLimitTimestamp)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (x8 == 0) goto B5;

    B2:
        VirtualLiveItemCellViewData.RemoveStartTempLimitTimestamp(/* … */);
        if (x0 == 0) goto B6;

    B3:
        UnresolvedCall();
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        VirtualLiveItemCellViewData.RemoveStartTempLimitTimestamp(/* … */);
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void RemoveStartTempLimitTimestamp()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 != 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;

    B4:
        // cmp w8, #0xa
        if (ArmCondition.GE) goto B6;
        return;

    B6:
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveRange);

    B7:
        UnresolvedCall();
    }

    public bool get_HasMax()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        // cmp w8, #9
        return Result();

    B4:
        UnresolvedCall();
    }

}
