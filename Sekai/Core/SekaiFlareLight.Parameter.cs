// Sekai.Core.SekaiFlareLight.Parameter
namespace Sekai.Core;

class SekaiFlareLight.Parameter
{
    static Parameter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w9 != 0) goto B4;
        UnresolvedCall();

    B4:
        return Result();
    }

}
