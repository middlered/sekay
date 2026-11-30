// Sekai.Rendering.Components.EnablePostEffectToCameraDecoration
namespace Sekai.Rendering.Components;

class EnablePostEffectToCameraDecoration
{
    public EnablePostEffectToCameraDecoration()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public static bool get_EnablePostEffect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public static void set_EnablePostEffect(bool value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return;
    }

}
