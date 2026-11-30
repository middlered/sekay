// Sekai.Core.Live.HeightFogClip
namespace Sekai.Core.Live;

class HeightFogClip
{
    public HeightFogClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceEnumParam<__Il2CppFullySharedGenericStructType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceEnumParam<__Il2CppFullySharedGenericStructType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceColorBlend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceColorBlend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceClipBase>(/* … */);
        return Result();
    }

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        TailCall(UnityEngine.Playables.ScriptPlayable<object>.op_Implicit);
    }

    private void OnDestroy()
    {
        return;
    }

    public ReferenceEnumParam<HeightFogEnums.FogAxisMode> get_AxisMode()
    {
        return Result();
    }

    public ReferenceFloatBlend get_DistanceColorDuo()
    {
        return Result();
    }

    public ReferenceColorBlend get_DistanceColorEnd()
    {
        return Result();
    }

    public ReferenceColorBlend get_DistanceColorStart()
    {
        return Result();
    }

    public ReferenceFloatBlend get_DistanceEnd()
    {
        return Result();
    }

    public ReferenceFloatBlend get_DistanceStart()
    {
        return Result();
    }

    public ReferenceFloatBlend get_FarDistanceHeight()
    {
        return Result();
    }

    public ReferenceFloatBlend get_FarDistanceOffset()
    {
        return Result();
    }

    public ReferenceFloatBlend get_FogIntensity()
    {
        return Result();
    }

    public ReferenceEnumParam<HeightFogEnums.FogLayersMode> get_FogMode()
    {
        return Result();
    }

    public ReferenceFloatBlend get_HeightEnd()
    {
        return Result();
    }

    public ReferenceFloatBlend get_HeightStart()
    {
        return Result();
    }

    public ReferenceFloatBlend get_LightIntensity()
    {
        return Result();
    }

    public override ClipCaps get_clipCaps()
    {
        return Result();
    }

}
