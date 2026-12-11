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
        // Generated implementations: 2, 168 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B44:
        UnresolvedCall();
        CallConstructor<SelectPlayerFrameCell.<>c__DisplayClass7_0>(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B23;
        if (x9 == 0) goto B6;
        if (w9 == 0) goto B67;

    B6:
        if (x0 == 0) goto B23;

    B48:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B23;
        if (x9 == 0) goto B29;
        if (x9 == 0) goto B29;
        if (x9 == 0) goto B29;
        _ = PlayerFrameModel.IsCombination;
        if (w0 == 0) goto B69;
        if (x24 == 0) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();

    B56:
        if (x8 == 0) goto B70;
        if (x8 == 0) goto B70;
        // cmp w8, #1
        goto B59;

    B29:

    B59:
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B23;
        if (x9 == 0) goto B66;
        if (x9 == 0) goto B66;
        if (x8 == 0) goto B66;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        PlayerFrameUtility.CreateDisplayModel(/* … */);
        if (x21 == 0) goto B23;
        PlayerFrameCell.Setup(/* … */);
        goto B19;

    B66:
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

    B67:
        if (x9 == 0) goto B6;
        // cmp x8, #0
        if (x0 != 0) goto B48;

    B23:
        UnresolvedCall();

    B69:
        goto B59;

    B70:
        goto B59;
    }

    public void SetupSelectFrame(bool isSelect)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

}
