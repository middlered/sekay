// Sekai.DeckTotalPowerView
namespace Sekai;

class DeckTotalPowerView
{
    public DeckTotalPowerView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetEmpty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B9;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B9:
        UnresolvedCall();
    }

    public void Setup(DeckTotalPowerView.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w21 == 0) goto B11;
        if (x0 == 0) goto B14;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 != 0) goto B13;
        goto B14;

    B11:
        if (x0 == 0) goto B14;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B14;

    B13:
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B14:
        UnresolvedCall();
    }

}
