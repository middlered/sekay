// Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultHeaderView
namespace Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult;

class LotteryResultHeaderView
{
    static LotteryResultHeaderView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        TailCall(Unresolved);
    }

    public LotteryResultHeaderView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Refresh()
    {
        Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultHeaderView.RefreshTheme(/* … */);
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultHeaderView.RefreshPeriod);
    }

    private void RefreshPeriod()
    {
        if (x0 == 0) goto B13;
        _ = Mysekai.MysekaiHousingCompetition.LotteryResult.HeaderViewData.ShouldShowPeriod;
        if (w8 == 0) goto B17;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B17:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.GameObject.SetActive);

    B13:
        UnresolvedCall();
    }

    private void RefreshTheme()
    {
        if (x0 == 0) goto B10;
        _ = Mysekai.MysekaiHousingCompetition.LotteryResult.HeaderViewData.ShouldShowTheme;
        if (w0 == 0) goto B13;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.GameObject.SetActive);

    B13:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        UnresolvedCall();
    }

    public void Setup(AssetBundleLoader bundleLoader, HeaderViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x20 == 0) goto B7;
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B7;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultHeaderView.RefreshTheme(/* … */);
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultHeaderView.RefreshPeriod);

    B7:
        UnresolvedCall();
    }

}
