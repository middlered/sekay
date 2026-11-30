// Sekai.UI.CustomWebView
namespace Sekai.UI;

class CustomWebView
{
    public CustomWebView()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(UniWebView..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(UniWebView..ctor);
    }

}
