// Sekai.CustomProfile.TemplateLayoutButton
namespace Sekai.CustomProfile;

class TemplateLayoutButton
{
    public TemplateLayoutButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Refresh(string nameMessage, Texture texture, bool isTemplateButton)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        UI.CustomTextMesh.SetText(/* … */);
        if (w21 == 0) goto B12;
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B9:
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public Button.ButtonClickedEvent get_OnSelected()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

}
