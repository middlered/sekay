// Sekai.Core.Streaming.LightIntensityOverrideData
namespace Sekai.Core.Streaming;

class LightIntensityOverrideData
{
    public LightIntensityOverrideData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<UnityEngine.AnimationCurve>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public void DeepCopy(LightIntensityOverrideData data)
    {
        if (x1 == 0) goto B6;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x21 == 0) goto B9;
        _ = UnityEngine.AnimationCurve.keys;
        UnresolvedCall();
        CallConstructor<UnityEngine.AnimationCurve>(/* … */);

    B9:
        UnresolvedCall();
        return;

    B6:
        UnresolvedCall();
    }

    private AnimationCurve DeepCopyCurve(AnimationCurve curve)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        _ = UnityEngine.AnimationCurve.keys;
        UnresolvedCall();
        CallConstructor<UnityEngine.AnimationCurve>(/* … */);

    B4:
        return Result();
    }

}
