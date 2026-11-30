// Sekai.Rendering.Mysekai.MysekaiLight
namespace Sekai.Rendering.Mysekai;

class MysekaiLight
{
    protected MysekaiLight()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.Rendering.Mysekai.MysekaiLightManager.TryAdd);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.Rendering.Mysekai.MysekaiLightManager.TryAdd);
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.Rendering.Mysekai.MysekaiLightManager.Remove);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.Rendering.Mysekai.MysekaiLightManager.Remove);
    }

    private void OnEnable()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.Rendering.Mysekai.MysekaiLightManager.TryAdd);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.Rendering.Mysekai.MysekaiLightManager.TryAdd);
    }

}
