// Sekai.ReleaseConditionsDialog
namespace Sekai;

class ReleaseConditionsDialog
{
    public ReleaseConditionsDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public void Setup(string nameText, string conditionsText)
    {
        if (x0 == 0) goto B3;
        CallIndirect(x9);
        if (x0 == 0) goto B3;
        TailJumpIndirect(x3);

    B3:
        UnresolvedCall();
    }

}
