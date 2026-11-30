// Sekai.Rendering.Mysekai.MysekaiAreaLight
namespace Sekai.Rendering.Mysekai;

class MysekaiAreaLight
{
    public MysekaiAreaLight()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public bool get_IsCastShadowActive()
    {
        return Result();
    }

    public MysekaiShadowSettings get_Settings()
    {
        return Result();
    }

    public void set_IsCastShadowActive(bool value)
    {
        return;
    }

}
