// Sekai.UIPartsUnitEffectCell
namespace Sekai;

class UIPartsUnitEffectCell
{
    public UIPartsUnitEffectCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void SetEffectText(double effect)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B8;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B10;

    B5:
        if (w8 == 0) goto B9;
        UnresolvedCall();
        if (x19 == 0) goto B8;
        // fcmp d8, #0.0
        UI.CustomTextMesh.SetWordingText(/* … */);
        return;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(UnitType type, double effect)
    {
        if (x0 == 0) goto B9;
        UIPartsLogoThumbnail.Setup(/* … */);
        TailCall(Sekai.UIPartsUnitEffectCell.SetEffectText);

    B9:
        UnresolvedCall();
    }

    public void Setup(double effect)
    {
        TailCall(Sekai.UIPartsUnitEffectCell.SetEffectText);
    }

}
