// Sekai.UI.CustomBookButton
namespace Sekai.UI;

class CustomBookButton
{
    public CustomBookButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.UI.Button..ctor);
    }

}
