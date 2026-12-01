// Sekai.Mysekai.SiteEnvironmentViewModel
namespace Sekai.Mysekai;

class SiteEnvironmentViewModel
{
    static SiteEnvironmentViewModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<Mysekai.SiteEnvironmentViewModel>(/* … */);
        TailCall(Unresolved);
    }

    public SiteEnvironmentViewModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.SiteTreasureShadowViewModel>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

}
