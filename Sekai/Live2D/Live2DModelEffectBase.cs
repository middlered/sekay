// Sekai.Live2D.Live2DModelEffectBase
namespace Sekai.Live2D;

class Live2DModelEffectBase
{
    public Live2DModelEffectBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public virtual void Destroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(UnityEngine.Object.Destroy);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);
    }

    public virtual void Setup()
    {
        return;
    }

}
