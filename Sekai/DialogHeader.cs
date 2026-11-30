// Sekai.DialogHeader
namespace Sekai;

class DialogHeader
{
    public DialogHeader()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public CustomText get_Title()
    {
        return Result();
    }

    public string get_TitleKey()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public string get_TitleText()
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    public void set_TitleKey(string value)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomText.SetWordingText);

    B2:
        UnresolvedCall();
    }

    public void set_TitleText(string value)
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        UnresolvedCall();
    }

}
