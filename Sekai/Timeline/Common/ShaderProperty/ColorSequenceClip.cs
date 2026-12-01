// Sekai.Timeline.Common.ShaderProperty.ColorSequenceClip
namespace Sekai.Timeline.Common.ShaderProperty;

class ColorSequenceClip
{
    public ColorSequenceClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Timeline.Common.ShaderProperty.ShaderPropertyControlGroupClipBase<__Il2CppFullySharedGenericType>..ctor);
    }

    public double GetLoopedTime(double timeFromClipStart)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Timeline.Common.ControlGroupProcessorImpl.GetLoopedTime<__Il2CppFullySharedGenericType>);
    }

    public void GetSequenceAndLoopedTimeFromSequenceStart(double loopedTime, out IControlGroupProcessor<Color> processor, out double loopedTimeFromSequenceStart)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        Timeline.Common.ControlGroupProcessorImpl.GetSequenceIndexAndTime(/* … */);
        if ((w1 & (1UL << 31)) != 0) goto B7;
        if (x0 == 0) goto B9;
        // cmp w1, w8
        if (ArmCondition.GE) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B9;
        goto B8;

    B7:

    B8:
        UnresolvedCall();
        return;

    B9:
        UnresolvedCall();
    }

    public IReadOnlyList<IControlGroupSingleLayerSequence<Color>> get_Sequences()
    {
        return Result();
    }

}
