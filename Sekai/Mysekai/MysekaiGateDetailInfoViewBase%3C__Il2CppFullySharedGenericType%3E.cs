// Sekai.Mysekai.MysekaiGateDetailInfoViewBase<__Il2CppFullySharedGenericType>
namespace Sekai.Mysekai;

class MysekaiGateDetailInfoViewBase<__Il2CppFullySharedGenericType>
{
    protected MysekaiGateDetailInfoViewBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Hide()
    {
        UnresolvedCall();
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B4:
        UnresolvedCall();
    }

    public virtual void Setup(T viewDataModel)
    {
        // cmp w8, #0
        UnresolvedCall();
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    public void Show()
    {
        UnresolvedCall();
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B4:
        UnresolvedCall();
    }

}
