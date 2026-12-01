// Sekai.Rendering.Components.IncidentLight
namespace Sekai.Rendering.Components;

class IncidentLight
{
    public IncidentLight()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.BoolParameter>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.IntParameter>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.ColorParameter>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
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

    public override bool IsActive()
    {
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (w0 == 0) goto B4;
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        // fcmp s0, #0.0

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool IsValidLight()
    {
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (w0 == 0) goto B4;
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        // fcmp s0, #0.0

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

}
