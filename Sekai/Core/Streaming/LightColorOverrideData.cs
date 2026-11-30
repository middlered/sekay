// Sekai.Core.Streaming.LightColorOverrideData
namespace Sekai.Core.Streaming;

class LightColorOverrideData
{
    public LightColorOverrideData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.Gradient>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Core.Streaming.LightOverrideData..ctor);
    }

    public void DeepCopy(LightColorOverrideData data)
    {
        Core.Streaming.LightOverrideData.DeepCopy(/* … */);
        if (x19 == 0) goto B2;
        Core.Streaming.LightColorOverrideData.DeepCopyGradient(/* … */);
        UnresolvedCall();
        return;

    B2:
        UnresolvedCall();
    }

    private Gradient DeepCopyGradient(Gradient gradient)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.Gradient>(/* … */);
        if (x19 == 0) goto B9;
        _ = UnityEngine.Gradient.mode;
        if (x20 == 0) goto B9;
        UnityEngine.Gradient.set_mode(/* … */);
        _ = UnityEngine.Gradient.colorKeys;
        if (x0 == 0) goto B9;
        UnresolvedCall();
        _ = UnityEngine.Gradient.colorKeys;
        _ = UnityEngine.Gradient.colorKeys;
        if (x0 == 0) goto B9;
        System.Array.Copy(/* … */);
        _ = UnityEngine.Gradient.alphaKeys;
        if (x0 == 0) goto B9;
        UnresolvedCall();
        _ = UnityEngine.Gradient.alphaKeys;
        _ = UnityEngine.Gradient.alphaKeys;
        if (x0 == 0) goto B9;
        System.Array.Copy(/* … */);
        UnityEngine.Gradient.SetKeys(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

}
