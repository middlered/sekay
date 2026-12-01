// Sekai.Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionScreenShot
namespace Sekai.Mysekai.MysekaiHousingCompetition;

class MysekaiHousingCompetitionScreenShot
{
    public MysekaiHousingCompetitionScreenShot()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Initialize(MysekaiSiteType siteType, int index, Texture2D texture, Action callback)
    {
        if (x0 == 0) goto B3;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomImage.Hide);

    B3:
        UnresolvedCall();
    }

    public void SetSelected(bool isSelected)
    {
        if (w1 == 0) goto B3;
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomImage.Show);

    B3:
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomImage.Hide);

    B5:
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

    public int get_Index()
    {
        return Result();
    }

    public MysekaiSiteType get_SiteType()
    {
        return Result();
    }

    public Texture2D get_Texture()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        if (x0 == 0) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B15;

    B5:
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        if (x0 == 0) goto B19;
        System.Object.GetType(/* … */);
        System.String.Format(/* … */);
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B9:
        if (w8 == 0) goto B18;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);

    B15:
        return Result();

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B18:
        UnresolvedCall();
        goto B10;

    B19:
        UnresolvedCall();
    }

    private void set_Index(int value)
    {
        return;
    }

    private void set_SiteType(MysekaiSiteType value)
    {
        return;
    }

}
