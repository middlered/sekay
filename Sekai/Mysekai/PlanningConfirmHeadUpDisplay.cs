// Sekai.Mysekai.PlanningConfirmHeadUpDisplay
namespace Sekai.Mysekai;

class PlanningConfirmHeadUpDisplay
{
    public PlanningConfirmHeadUpDisplay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Initialize()
    {
        Mysekai.HeadUpDisplayBase.Setup(/* … */);
        TailJumpIndirect(x2);
    }

    public void Show(Action onClickOk, Action onClickCansel)
    {
        CallIndirect(x9);
        if (x8 == 0) goto B3;
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x8 == 0) goto B3;
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B3:
        UnresolvedCall();
    }

}
