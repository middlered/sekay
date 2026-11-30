// Sekai.UI.CustomUIParticle
namespace Sekai.UI;

class CustomUIParticle
{
    public CustomUIParticle()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Coffee.UIExtensions.UIParticle..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Coffee.UIExtensions.UIParticle..ctor);
    }

    public void SetScale(float scale)
    {
        TailCall(Coffee.UIExtensions.UIParticle.set_scale);
    }

}
