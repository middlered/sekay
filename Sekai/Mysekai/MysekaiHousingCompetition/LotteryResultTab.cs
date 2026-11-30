// Sekai.Mysekai.MysekaiHousingCompetition.LotteryResultTab
namespace Sekai.Mysekai.MysekaiHousingCompetition;

class LotteryResultTab
{
    public LotteryResultTab()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B2:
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

    private void OnDestroy()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B2:
        UnresolvedCall();
    }

    public void Refresh()
    {
        if (x22 == 0) goto B25;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (w9 == 0) goto B8;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 != 0) goto B11;
        goto B25;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x20 == 0) goto B25;

    B11:
        UI.GraphicButtonTapEffect.SetDefaultColor(/* … */);
        if (x8 == 0) goto B25;
        if (w8 == 0) goto B16;
        if (w8 == 0) goto B17;

    B14:
        if (x20 != 0) goto B18;
        goto B25;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B17:
        UnresolvedCall();
        if (x20 == 0) goto B25;

    B18:
        CallIndirect(x9);
        if (x8 == 0) goto B25;
        if (w8 == 0) goto B23;
        if (w8 == 0) goto B24;

    B21:
        if (x19 == 0) goto B25;

    B22:
        TailJumpIndirect(x2);

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B24:
        UnresolvedCall();
        if (x19 != 0) goto B22;

    B25:
        UnresolvedCall();
    }

    public void Setup(LotteryResultTabData tabData, AssetBundleLoader iconLoader)
    {
        UnresolvedCall();
        if (x20 == 0) goto B3;
        Mysekai.MysekaiHousingCompetition.LotteryResultTab.SetupIcon(/* … */);
        if (x0 == 0) goto B3;
        UI.CustomTextMesh.SetText(/* … */);
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.LotteryResultTab.Refresh);

    B3:
        UnresolvedCall();
    }

    private void SetupIcon(AssetBundleLoader iconLoader, string iconFileName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B22;
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B15;

    B5:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B7:
        if (w8 == 0) goto B20;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        if (x0 == 0) goto B22;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B15:
        if (x0 == 0) goto B22;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B22;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B22:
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
