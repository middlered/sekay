// Sekai.UIPartsCostBeforeAfterNumber
namespace Sekai;

class UIPartsCostBeforeAfterNumber
{
    public UIPartsCostBeforeAfterNumber()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetItemImage(string imageName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void SetItemName(string itemName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void SetUp(int numBefore, int numAfter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        PaletteUtility.GetColorCode(/* … */);
        PaletteUtility.GetColorCode(/* … */);
        if (w8 == 0) goto B5;
        // cmp w21, w19
        if (ArmCondition.GE) goto B6;
        goto B8;

    B5:
        PaletteUtility.GetColorCode(/* … */);
        goto B9;

    B6:
        if (ArmCondition.LE) goto B9;

    B8:
        PaletteUtility.GetColorCode(/* … */);

    B9:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x24 == 0) goto B12;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B12;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

}
