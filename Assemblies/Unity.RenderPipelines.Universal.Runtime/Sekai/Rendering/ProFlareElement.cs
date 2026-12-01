// Sekai.Rendering.ProFlareElement
namespace Sekai.Rendering;

class ProFlareElement
{
    public ProFlareElement()
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<UnityEngine.Keyframe>(/* … */);
        if (x20 == 0) goto B14;
        if (w8 == 0) goto B13;
        CallConstructor<UnityEngine.Keyframe>(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B13;
        CallConstructor<UnityEngine.Keyframe>(/* … */);
        // cmp w8, #2
        if (ArmCondition.LS) goto B13;
        UnresolvedCall();
        CallConstructor<UnityEngine.AnimationCurve>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        CallConstructor<System.Object>(/* … */);
        return Result();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

}
