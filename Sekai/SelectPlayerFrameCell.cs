// Sekai.SelectPlayerFrameCell
namespace Sekai;

class SelectPlayerFrameCell
{
    public SelectPlayerFrameCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnDestroy()
    {
        if (x0 == 0) goto B2;
        PlayerFrameCell.Dispose(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllListeners);

    B2:
        UnresolvedCall();
    }

    public void Setup(PlayerFrameModel model, bool isSelect, Action<int> onTap, Action<int> onLongPress)
    {
        // Generated implementations: 2, 160 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B23;
        if (x9 == 0) goto B6;
        if (w9 == 0) goto B21;

    B6:
        if (x0 == 0) goto B23;

    B7:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B23;
        if (x9 == 0) goto B16;
        if (x9 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        PlayerFrameCell.Setup(/* … */);
        goto B19;

    B16:
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);

    B19:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B23;
        TailCall(Unresolved);

    B21:
        if (x9 == 0) goto B6;
        // cmp x8, #0
        if (x0 != 0) goto B7;

    B23:
        UnresolvedCall();
    }

    public void SetupSelectFrame(bool isSelect)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
