// Sekai.CommunityReportDialog
namespace Sekai;

class CommunityReportDialog
{
    public CommunityReportDialog()
    {
        TailCall(Sekai.DialogBase..ctor);
    }

    private CommunityReportUtility.CommunityReportCategory ConvertToCommunityReportCategory(CommunityReportDialog.DisplayCategory displayCategory)
    {
        // cmp w1, #3
        return Result();
    }

    private List<CommunityReportUtility.CommunityReportType> GetSelectCheckBoxIndexList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B16;
        if (x19 == 0) goto B10;
        goto B6;

    B5:
        if (x8 == 0) goto B16;

    B6:
        // cmp w21, w9
        if (ArmCondition.GE) goto B15;
        if (x9 == 0) goto B16;
        // cmp w9, #1
        if (ArmCondition.NE) goto B5;
        UnresolvedCall();
        goto B5;

    B10:
        // cmp w9, #1
        if (ArmCondition.LT) goto B15;

    B12:
        if (x11 == 0) goto B16;
        if ((w11 & (1UL << 0)) != 0) goto B16;
        // cmp w10, w9
        if (ArmCondition.LT) goto B12;

    B15:
        return Result();

    B16:
        UnresolvedCall();
    }

    private CommunityReportUtility.CommunityReportCategory GetSelectedCategory()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        System.Type.GetTypeFromHandle(/* … */);
        if (x0 != 0) goto B6;
        goto B24;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (x0 == 0) goto B24;

    B6:
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        System.Enum.IsDefined(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (x0 == 0) goto B24;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        // cmp w0, #3
        return Result();

    B11:
        if (x0 == 0) goto B24;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B14:
        if (w8 == 0) goto B22;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B24:
        UnresolvedCall();
    }

    public void Setup(CommunityReportUtility.CommunityReportCategory[] categories)
    {
        // Generated implementations: 3, 472 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B26;
        if (x0 == 0) goto B26;
        // cmp w21, #1
        UnityEngine.GameObject.SetActive(/* … */);
        CommunityReportDialog.SetupCategoryToggleGroup(/* … */);
        if (x20 == 0) goto B26;
        // cmp w21, #1
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x20 == 0) goto B26;
        // cmp w21, #1
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        // cmp w21, #1
        UnityEngine.RectOffset.set_top(/* … */);
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        // cmp w21, #1
        UnityEngine.RectOffset.set_bottom(/* … */);
        if (x0 == 0) goto B26;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B16;
        // cmp x9, x1
        if (ArmCondition.NE) goto B27;
        // cmp x9, x1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        if (x23 != 0) goto B17;
        goto B26;

    B16:
        UnresolvedCall();
        if (x23 == 0) goto B26;

    B17:
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;
        goto B21;

    B19:

    B20:
        UnresolvedCall();
        // cmp w24, w8
        if (ArmCondition.GE) goto B25;

    B21:
        if (x20 == 0) goto B26;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B19;
        UnresolvedCall();
        if (x0 != 0) goto B20;
        UnresolvedCall();

    B25:
        return;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
    }

    private void SetupCategoryToggleGroup(CommunityReportUtility.CommunityReportCategory[] categories)
    {
        // Generated implementations: 1, 404 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);

    B5:
        UnresolvedCall();
    }

}
