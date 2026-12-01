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
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public string get_TitleText()
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    public void set_TitleKey(string value)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomText.SetWordingText);

    B5:
        UnresolvedCall();
    }

    public void set_TitleText(string value)
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x3);

    B5:
        UnresolvedCall();
    }

}
