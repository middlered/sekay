// Sekai.Rendering.EffectDistortionManager
namespace Sekai.Rendering;

class EffectDistortionManager
{
    public EffectDistortionManager()
    {
        TailCall(System.Object..ctor);
    }

    public static void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        return;
    }

    public bool get_EnableUseEffectDistortion()
    {
        return Result();
    }

    public static EffectDistortionManager get_Instance()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (x8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B4:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void set_EnableUseEffectDistortion(bool value)
    {
        return;
    }

}
