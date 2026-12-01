// Sekai.TutorialUnitConfirmDialog
namespace Sekai;

class TutorialUnitConfirmDialog
{
    public TutorialUnitConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public void Setup(UnitType unitType)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UnitLogoLoader.Load);

    B5:
        UnresolvedCall();
    }

}
