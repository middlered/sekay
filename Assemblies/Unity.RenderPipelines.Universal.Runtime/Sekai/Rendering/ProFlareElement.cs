// Sekai.Rendering.ProFlareElement
namespace Sekai.Rendering;

class ProFlareElement
{
    public ProFlareElement()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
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
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CallConstructor<System.Object>(/* … */);
        return Result();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

}
