// Sekai.UI.CustomBookButton
namespace Sekai.UI;

class CustomBookButton
{
    public CustomBookButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.UI.Button..ctor);
    }

}
