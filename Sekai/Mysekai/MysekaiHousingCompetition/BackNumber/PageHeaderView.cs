// Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.PageHeaderView
namespace Sekai.Mysekai.MysekaiHousingCompetition.BackNumber;

class PageHeaderView
{
    public PageHeaderView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Refresh()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B3:
        UnresolvedCall();
    }

    public void SetPositionX(float posX)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B4;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B5;

    B4:
        return;

    B5:
        _ = UnityEngine.RectTransform.anchoredPosition;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);
    }

    public void Setup(PageHeaderViewData viewData)
    {
        UnresolvedCall();
        if (x0 == 0) goto B3;
        Mysekai.MysekaiHousingCompetition.BackNumber.PageHeaderViewData.LoadIconTexture(/* … */);
        if (x19 == 0) goto B3;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B3:
        UnresolvedCall();
    }

}
