// Sekai.Mysekai.EnvironmentShaderViewModel
namespace Sekai.Mysekai;

class EnvironmentShaderViewModel
{
    public EnvironmentShaderViewModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public Light get_Light()
    {
        return Result();
    }

    public EnvironmentSiteExtensionData get_SiteExtensionData()
    {
        return Result();
    }

    public void set_Light(Light value)
    {
        TailCall(Unresolved);
    }

    public void set_SiteExtensionData(EnvironmentSiteExtensionData value)
    {
        TailCall(Unresolved);
    }

}
