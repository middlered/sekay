// Sekai.Live.PenlightAnimation
namespace Sekai.Live;

class PenlightAnimation
{
    public PenlightAnimation()
    {
        TailCall(UnityEngine.ScriptableObject..ctor);
    }

    public Texture2D CreateTexture()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.Texture2D>(/* … */);
        if (x20 == 0) goto B11;
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.LT) goto B15;

    B5:
        if (x0 == 0) goto B11;
        UnityEngine.AnimationCurve.Evaluate(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.AnimationCurve.Evaluate(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.AnimationCurve.Evaluate(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.AnimationCurve.Evaluate(/* … */);
        UnityEngine.Texture2D.SetPixel(/* … */);
        CallIndirect(x9);
        // cmp w21, w0
        if (ArmCondition.LT) goto B5;

    B15:
        UnityEngine.Texture2D.Apply(/* … */);
        return Result();

    B11:
        UnresolvedCall();
    }

    public float get_OffsetTime()
    {
        return Result();
    }

    public float get_Speed()
    {
        return Result();
    }

}
