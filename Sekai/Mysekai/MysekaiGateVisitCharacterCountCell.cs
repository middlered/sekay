// Sekai.Mysekai.MysekaiGateVisitCharacterCountCell
namespace Sekai.Mysekai;

class MysekaiGateVisitCharacterCountCell
{
    public MysekaiGateVisitCharacterCountCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(MysekaiGateVisitCharacterCountCell.ViewData viewData)
    {
        if (x1 == 0) goto B4;
        if (x0 == 0) goto B4;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B4:
        UnresolvedCall();
    }

}
