// Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultHeaderView
namespace Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult;

class LotteryResultHeaderView
{
    static LotteryResultHeaderView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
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
        if (x20 == 0) goto B13;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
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

    B13:
        UnresolvedCall();
    }

    private void RefreshTheme()
    {
        if (x8 == 0) goto B10;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UI.CustomTextMesh.SetText(/* … */);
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
