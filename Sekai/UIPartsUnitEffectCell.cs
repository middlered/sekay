// Sekai.UIPartsUnitEffectCell
namespace Sekai;

class UIPartsUnitEffectCell
{
    public UIPartsUnitEffectCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(UnitType type, double effect)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        UIPartsLogoThumbnail.Setup(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B9;
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B11;

    B6:
        if (w8 == 0) goto B10;
        UnresolvedCall();
        if (x19 == 0) goto B9;
        // fcmp d8, #0.0
        UI.CustomTextMesh.SetWordingText(/* … */);
        return;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
    }

}
