// Sekai.UI.UIPartsLeftTabListTextCell
namespace Sekai.UI;

class UIPartsLeftTabListTextCell
{
    public UIPartsLeftTabListTextCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected override void SetView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        // cmp w12, w11
        if (ArmCondition.LO) goto B5;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        if (x9 == 0) goto B9;
        if (x0 == 0) goto B9;
        UI.CustomTextMesh.SetText(/* … */);
        TailCall(Sekai.UI.UIPartsLeftTabListCellBase.SetView);

    B9:
        UnresolvedCall();
    }

}
