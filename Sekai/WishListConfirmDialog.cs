// Sekai.WishListConfirmDialog
namespace Sekai;

class WishListConfirmDialog
{
    public WishListConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public void ChangeMainText(string key)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomText.SetWordingText);

    B5:
        UnresolvedCall();
    }

    public void ChangeSubText(string key)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B5:
        UnresolvedCall();
    }

    private void OnClickRandom()
    {
        if (x9 == 0) goto B5;
        CallIndirect(x10);

    B5:
        TailJumpIndirect(x2);
    }

    public void Setup(Action onClickRandom)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B7;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

}
