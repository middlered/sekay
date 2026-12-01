// Sekai.Mysekai.ContentList.SiteEditFixtureLayoutCountInfo
namespace Sekai.Mysekai.ContentList;

class SiteEditFixtureLayoutCountInfo
{
    public SiteEditFixtureLayoutCountInfo()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ChangeJointEditModeView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();

    B12:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B7;
        // cmp x9, x8
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x19 == 0) goto B9;
        _ = UnityEngine.RectTransform.anchoredPosition;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B7:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void ChangeNormalEditModeView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();

    B12:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B7;
        // cmp x9, x8
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x19 == 0) goto B9;
        _ = UnityEngine.RectTransform.anchoredPosition;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B7:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private string FormatLayoutCountText(int currentCost, int limitCost)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, w19
        if (ArmCondition.GE) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B9;

    B6:
        PaletteUtility.GetColor(/* … */);
        UnityEngine.ColorUtility.ToHtmlStringRGB(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();

    B9:
        System.String.Format(/* … */);
        return Result();
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Refresh(ContentListType contentListType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #4
        if (ArmCondition.HI) goto B9;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B11;
        UI.CustomTextMesh.SetText(/* … */);
        Mysekai.SiteEditModeUtility.GetCurrentSiteTotalPutCost(/* … */);
        Mysekai.SiteEditModeUtility.GetFixturePutLimitPutCost(/* … */);
        Mysekai.ContentList.SiteEditFixtureLayoutCountInfo.FormatLayoutCountText(/* … */);
        if (x20 == 0) goto B11;
        UI.CustomTextMesh.SetText(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.GameObject.SetActive);

    B9:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.GameObject.SetActive);

    B11:
        UnresolvedCall();
    }

    public void RefreshWithPlanning(ContentListType contentListType, int fixtureId, int colorId, int planningCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w23, #4
        if (ArmCondition.HI) goto B9;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        WordingManager.Get(/* … */);
        if (x23 == 0) goto B11;
        UI.CustomTextMesh.SetText(/* … */);
        Mysekai.SiteEditModeUtility.GetCurrentTotalPutCostIncludingPlanning(/* … */);
        Mysekai.SiteEditModeUtility.GetFixturePutLimitPutCost(/* … */);
        Mysekai.ContentList.SiteEditFixtureLayoutCountInfo.FormatLayoutCountText(/* … */);
        if (x20 == 0) goto B11;
        UI.CustomTextMesh.SetText(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.GameObject.SetActive);

    B9:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.GameObject.SetActive);

    B11:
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
