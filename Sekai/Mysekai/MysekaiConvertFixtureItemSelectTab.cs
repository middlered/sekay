// Sekai.Mysekai.MysekaiConvertFixtureItemSelectTab
namespace Sekai.Mysekai;

class MysekaiConvertFixtureItemSelectTab
{
    public MysekaiConvertFixtureItemSelectTab()
    {
        TailCall(Sekai.UI.UIPartsLeftTabListCellBase..ctor);
    }

    private void Refresh()
    {
        Mysekai.MysekaiConvertFixtureItemSelectTab.RefreshBaseImage(/* … */);
        Mysekai.MysekaiConvertFixtureItemSelectTab.RefreshIcon(/* … */);
        Mysekai.MysekaiConvertFixtureItemSelectTab.RefreshName(/* … */);
        TailCall(Sekai.Mysekai.MysekaiConvertFixtureItemSelectTab.RefreshTapEffect);
    }

    private void RefreshBaseImage()
    {
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        // cmp w8, #0
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    private void RefreshIcon()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B20;
        // cmp x10, x9
        if (ArmCondition.NE) goto B20;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetMysekaiCategoryIconName(/* … */);
        if (x0 == 0) goto B21;
        UI.UITextureLoader.Load(/* … */);
        if (x8 == 0) goto B22;
        if (x9 == 0) goto B23;
        if (w9 == 0) goto B16;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x20 == 0) goto B19;

    B13:
        CallIndirect(x9);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B25;
        UnityEngine.Behaviour.set_enabled(/* … */);
        return;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x20 != 0) goto B13;

    B19:
        UnresolvedCall();
        goto B43;

    B20:
        UnresolvedCall();
        goto B43;

    B21:
        UnresolvedCall();
        goto B43;

    B22:
        UnresolvedCall();
        goto B43;

    B23:
        UnresolvedCall();
        goto B43;

    B24:
        UnresolvedCall();
        goto B43;

    B25:
        UnresolvedCall();
        goto B43;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;

    B34:
        // cmp w1, #1
        if (ArmCondition.NE) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B42;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        CP.LogUtility.LogException(/* … */);
        if (x8 == 0) goto B41;
        if (x0 == 0) goto B41;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void RefreshName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        // cmp x10, x9
        if (ArmCondition.NE) goto B16;
        if (x0 == 0) goto B17;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B18;
        if (w9 == 0) goto B12;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x19 == 0) goto B15;

    B10:
        CallIndirect(x9);
        if (x0 == 0) goto B19;
        UI.CustomTextMesh.SetActive(/* … */);
        return;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x19 != 0) goto B10;

    B15:
        UnresolvedCall();
        goto B32;

    B16:
        UnresolvedCall();
        goto B32;

    B17:
        UnresolvedCall();
        goto B32;

    B18:
        UnresolvedCall();
        goto B32;

    B19:
        UnresolvedCall();
        goto B32;
        goto B24;
        goto B24;
        goto B24;
        goto B25;

    B24:

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        CP.LogUtility.LogException(/* … */);
        if (x0 == 0) goto B33;
        TailCall(Sekai.UI.CustomTextMesh.SetActive);

    B31:
        UnresolvedCall();
        UnresolvedCall();

    B32:

    B33:
        UnresolvedCall();
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void RefreshTapEffect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x0 == 0) goto B39;
        CallIndirect(x9);

    B5:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        if (x8 == 0) goto B39;
        if (w9 == 0) goto B12;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x20 != 0) goto B15;
        goto B39;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x20 == 0) goto B39;

    B15:
        UI.GraphicButtonTapEffect.SetDefaultColor(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x20 == 0) goto B39;
        UI.GraphicButtonTapEffect.SetEffectColor(/* … */);

    B19:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        return;

    B21:
        if (x8 == 0) goto B39;
        if (w9 == 0) goto B27;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x20 != 0) goto B30;
        goto B39;

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x20 == 0) goto B39;

    B30:
        UI.GraphicButtonTapEffect.SetDefaultColor(/* … */);
        if (x8 == 0) goto B39;
        if (w9 == 0) goto B36;
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        if (x19 == 0) goto B39;

    B35:
        TailCall(Sekai.UI.GraphicButtonTapEffect.SetEffectColor);

    B36:
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        if (x19 != 0) goto B35;

    B39:
        UnresolvedCall();
    }

    protected override void SetView()
    {
        Mysekai.MysekaiConvertFixtureItemSelectTab.RefreshBaseImage(/* … */);
        Mysekai.MysekaiConvertFixtureItemSelectTab.RefreshIcon(/* … */);
        Mysekai.MysekaiConvertFixtureItemSelectTab.RefreshName(/* … */);
        TailCall(Sekai.Mysekai.MysekaiConvertFixtureItemSelectTab.RefreshTapEffect);
    }

}
