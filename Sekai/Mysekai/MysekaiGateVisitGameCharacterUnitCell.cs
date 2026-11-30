// Sekai.Mysekai.MysekaiGateVisitGameCharacterUnitCell
namespace Sekai.Mysekai;

class MysekaiGateVisitGameCharacterUnitCell
{
    public MysekaiGateVisitGameCharacterUnitCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(MysekaiGateVisitGameCharacterUnitCell.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        if (x0 == 0) goto B12;
        UI.CustomTextMesh.SetText(/* … */);
        Extensions.TransformExtensions.DestroyAllChildren(/* … */);
        if (x23 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B12;
        UIPartsDeformationCharacterIcon.set_CharacterId(/* … */);
        // cmp x24, x8
        if (ArmCondition.LT) goto B7;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

}
