// Sekai.Mysekai.MysekaiHousingCompetitionSubmitConfirmSiteCell
namespace Sekai.Mysekai;

class MysekaiHousingCompetitionSubmitConfirmSiteCell
{
    public MysekaiHousingCompetitionSubmitConfirmSiteCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B3;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B3;
        TailJumpIndirect(x3);

    B3:
        UnresolvedCall();
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Setup(MysekaiHousingCompetitionSubmitConfirmSiteCell.ViewData viewData)
    {
        if (x1 == 0) goto B4;
        if (x0 == 0) goto B4;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B4;
        TailJumpIndirect(x3);

    B4:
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

}
