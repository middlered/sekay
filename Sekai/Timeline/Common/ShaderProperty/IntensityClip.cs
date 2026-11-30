// Sekai.Timeline.Common.ShaderProperty.IntensityClip
namespace Sekai.Timeline.Common.ShaderProperty;

class IntensityClip
{
    public IntensityClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceControlGroupSingleLayerSequence<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Timeline.Common.ShaderProperty.ShaderPropertyControlGroupClipBase<__Il2CppFullySharedGenericType>..ctor);
    }

    public double GetLoopedTime(double timeFromClipStart)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Timeline.Common.ControlGroupProcessorImpl.GetLoopedTime<__Il2CppFullySharedGenericType>);
    }

    public void GetSequenceAndLoopedTimeFromSequenceStart(double loopedTime, out IControlGroupProcessor<float> processor, out double loopedTimeFromSequenceStart)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        UnresolvedCall();
        return;

    B4:
        UnresolvedCall();
    }

    public IControlGroupSingleLayerSequence<float> get_Sequence()
    {
        return Result();
    }

    public override ClipCaps get_clipCaps()
    {
        return Result();
    }

}
