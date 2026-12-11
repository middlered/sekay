// Sekai.UI.UIPartsHashTag
namespace Sekai.UI;

class UIPartsHashTag
{
    public UIPartsHashTag()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ApplyLayout()
    {
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 == 0) goto B7;
        TailJumpIndirect(x2);

    B7:
        UnresolvedCall();
    }

    public float GetWidth()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B4;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B5;

    B4:
        return Result();

    B5:
        _ = UnityEngine.RectTransform.rect;
        return Result();
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void SetSE(SeType seType)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void SetTagText(string text)
    {
        if (x0 == 0) goto B3;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B3;
        TailJumpIndirect(x4);

    B3:
        UnresolvedCall();
    }

    public void Setup(UIPartsHashTagViewModel viewModel)
    {
        UnresolvedCall();
        UI.UIPartsHashTag.SetupBaseImage(/* … */);
        if (x19 == 0) goto B4;
        if (x0 == 0) goto B4;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        TailCall(Sekai.UI.UIPartsHashTag.SetupButton);

    B4:
        UnresolvedCall();
    }

    private void SetupBaseImage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x19 == 0) goto B11;
        // cmp w20, #0
        TailJumpIndirect(x2);

    B11:
        UnresolvedCall();
    }

    private void SetupButton(UIPartsHashTagViewModel viewModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        _ = UI.UIPartsHashTagViewModel.IsSelectable;
        if (w8 == 0) goto B6;
        if (x0 == 0) goto B8;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B6:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B8:
        UnresolvedCall();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public UIPartsHashTagViewModel get_ViewModel()
    {
        return Result();
    }

}
