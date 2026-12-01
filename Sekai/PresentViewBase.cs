// Sekai.PresentViewBase
namespace Sekai;

class PresentViewBase
{
    protected PresentViewBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public virtual void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public virtual void Initialize()
    {
        TailJumpIndirect(x2);
    }

    protected void ResetListViewContentPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        TailCall(Sekai.UI.ListView.SetContentPosition);

    B4:
        UnresolvedCall();
    }

    private void SetActive(bool value)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w0, w19
        if (ArmCondition.EQ) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void SetIndex(int index)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.ListView.SetContentFirstIndex);

    B5:
        UnresolvedCall();
    }

    public virtual void Show(UserPresent userPresent, Action<string, int> onClickReceive)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) == 0) goto B3;
        return;

    B3:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

}
