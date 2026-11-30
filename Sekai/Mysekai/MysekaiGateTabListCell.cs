// Sekai.Mysekai.MysekaiGateTabListCell
namespace Sekai.Mysekai;

class MysekaiGateTabListCell
{
    public MysekaiGateTabListCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(MysekaiGateTabListCell.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B12;
        if (x0 == 0) goto B12;
        // cmp w8, #0
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B12;
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B12;
        UI.CustomTextMesh.SetText(/* … */);
        // cmp w8, #0
        PaletteUtility.GetColor(/* … */);
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        if (x8 == 0) goto B12;
        // cmp w9, w10
        if (ArmCondition.HS) goto B13;
        if (x0 == 0) goto B12;
        UnityEngine.UI.Image.set_sprite(/* … */);
        // cmp w8, #0
        PaletteUtility.GetColor(/* … */);
        if (x21 == 0) goto B12;
        CallIndirect(x9);
        Mysekai.MysekaiGateTabListCell.SetupTapEffect(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
    }

    private void SetupTapEffect(bool isSelected)
    {
        // cmp w1, #0
        PaletteUtility.GetColor(/* … */);
        PaletteUtility.GetColor(/* … */);
        if (x0 == 0) goto B5;
        UI.GraphicButtonTapEffect.SetDefaultColor(/* … */);
        if (x0 == 0) goto B5;
        UI.GraphicButtonTapEffect.SetEffectColor(/* … */);
        // cmp w20, #0
        PaletteUtility.GetColor(/* … */);
        if (x0 == 0) goto B5;
        UI.GraphicButtonTapEffect.SetDefaultColor(/* … */);
        PaletteUtility.GetColor(/* … */);
        if (x19 == 0) goto B5;
        TailCall(Sekai.UI.GraphicButtonTapEffect.SetEffectColor);

    B5:
        UnresolvedCall();
    }

}
