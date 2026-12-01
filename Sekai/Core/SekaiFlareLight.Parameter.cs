// Sekai.Core.SekaiFlareLight.Parameter
namespace Sekai.Core;

class SekaiFlareLight.Parameter
{
    static Parameter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if ((w9 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        return Result();
    }

}
