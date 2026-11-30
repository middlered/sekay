// Sekai.Timeline.Common.ReferenceControlGroupSingleLayerSequence<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
namespace Sekai.Timeline.Common;

class ReferenceControlGroupSingleLayerSequence<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
{
    public ReferenceControlGroupSingleLayerSequence()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceControlGroupProcessor<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public ReferenceControlGroupSingleLayerSequence<TRange, TProcess, TValue> DeepCopy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceControlGroupProcessor<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x0 == 0) goto B6;
        Timeline.Common.ReferenceControlGroupProcessor<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.DeepCopy(/* … */);
        UnresolvedCall();
        return Result();

    B6:
        UnresolvedCall();
    }

    public float get_Duration()
    {
        return Result();
    }

    public IControlGroupProcessor<TValue> get_Processor()
    {
        return Result();
    }

}
