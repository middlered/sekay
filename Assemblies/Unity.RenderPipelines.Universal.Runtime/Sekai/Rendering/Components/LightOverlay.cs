// Sekai.Rendering.Components.LightOverlay
namespace Sekai.Rendering.Components;

class LightOverlay
{
    public LightOverlay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.ColorParameter>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.ColorParameter>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.Vector2Parameter>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.Vector2Parameter>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.Rendering.VolumeComponent..ctor);
    }

    public override bool IsActive()
    {
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        // fcmp s0, s1
        if (ArmCondition.MI) goto B3;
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
