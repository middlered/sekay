// Sekai.Rendering.Components.ScreenDistortion
namespace Sekai.Rendering.Components;

class ScreenDistortion
{
    public ScreenDistortion()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.FloatParameter>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.FloatParameter>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.FloatParameter>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.BoolParameter>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.Vector2Parameter>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.Vector2Parameter>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.FloatParameter>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.Rendering.VolumeComponent..ctor);
    }

    public bool IsActive()
    {
        if (x0 == 0) goto B2;
        CallIndirect(x9);
        // fcmp s0, #0.0
        return Result();

    B2:
        UnresolvedCall();
    }

    private void Reset()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Unresolved);
    }

    private void ResetName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Unresolved);
    }

}
