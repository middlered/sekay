// Sekai.Rendering.Components.FadeOutBeforeProp
namespace Sekai.Rendering.Components;

class FadeOutBeforeProp
{
    public FadeOutBeforeProp()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.ClampedFloatParameter>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.ClampedFloatParameter>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.Rendering.VolumeComponent..ctor);
    }

    public override bool IsActive()
    {
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        // fcmp s0, s1
        if (ArmCondition.LE) goto B3;
        return Result();

    B3:
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        // fcmp s0, s1
        return Result();

    B5:
        UnresolvedCall();
    }

}
