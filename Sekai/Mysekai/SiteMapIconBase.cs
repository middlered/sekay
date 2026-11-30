// Sekai.Mysekai.SiteMapIconBase
namespace Sekai.Mysekai;

class SiteMapIconBase
{
    protected SiteMapIconBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected virtual void OnDestroy()
    {
        TailJumpIndirect(x2);
    }

    public MysekaiSiteType get_MysekaiSiteType()
    {
        return Result();
    }

}
