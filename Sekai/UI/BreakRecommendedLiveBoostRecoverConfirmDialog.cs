// Sekai.UI.BreakRecommendedLiveBoostRecoverConfirmDialog
namespace Sekai.UI;

class BreakRecommendedLiveBoostRecoverConfirmDialog
{
    public BreakRecommendedLiveBoostRecoverConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public void Initialize(int recoverValue)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B13;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B15;

    B5:
        if (w8 == 0) goto B14;
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.GetFormat(/* … */);
        if (x21 == 0) goto B13;
        UI.CustomTextMesh.SetText(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        if (x20 == 0) goto B13;
        UIPartsNumberChanger.SetUp(/* … */);
        return;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
    }

}
