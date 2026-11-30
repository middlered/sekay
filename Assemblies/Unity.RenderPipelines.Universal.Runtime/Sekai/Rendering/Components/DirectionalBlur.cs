// Sekai.Rendering.Components.DirectionalBlur
namespace Sekai.Rendering.Components;

class DirectionalBlur
{
    public DirectionalBlur()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.IntParameter>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.MinFloatParameter>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.ClampedFloatParameter>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.Vector2Parameter>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.Rendering.VolumeComponent..ctor);
    }

    public DirectionalBlur.BlurType GetBlurType()
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    public override bool IsActive()
    {
        if (x0 == 0) goto B2;
        CallIndirect(x9);
        // fcmp s0, #0.0
        return Result();

    B2:
        UnresolvedCall();
    }

}
