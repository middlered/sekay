// Sekai.ChangeLiveCostumeColorCell
namespace Sekai;

class ChangeLiveCostumeColorCell
{
    public ChangeLiveCostumeColorCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void OnClickInnerCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B19;
        // cmp w9, #1
        if (ArmCondition.NE) goto B14;
        if (x0 == 0) goto B19;
        _ = MasterCostume3DDataModel.HowToObtain;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if (x8 == 0) goto B19;
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        CostumeUtility.GetReleaseConditionText(/* … */);
        if (w8 != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B19;
        Common1ButtonDialog.SetMessageBodyText(/* … */);

    B14:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);

    B15:
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        _ = MasterCostume3DDataModel.HowToObtain;
        if (w8 != 0) goto B11;
        goto B10;

    B19:
        UnresolvedCall();
    }

    public void Setup(ChangeLiveCostumeColorCell.ViewData viewData, UnitType selectUnitType, ScreenLayerLiveCostumeSelect.SelectMode mode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B30;
        if (x0 == 0) goto B18;
        _ = UserCostume3DStatus.Status;
        // cmp w23, #1
        if (ArmCondition.EQ) goto B19;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B19;

    B6:
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w9 != 0) goto B33;
        UnresolvedCall();

    B33:
        CostumeUtility.GetReleaseConditionText(/* … */);
        if (x23 == 0) goto B30;
        CallIndirect(x9);
        if (x0 == 0) goto B30;
        CallIndirect(x9);
        // fcmp s0, s1
        // fcmp s0, s2
        if (x0 == 0) goto B30;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B30;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B30;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x23 == 0) goto B30;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B25;

    B18:
        // cmp w23, #1
        if (ArmCondition.NE) goto B6;

    B19:
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B30;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B30;
        _ = UserCostume3DStatus.Status;
        if (x0 == 0) goto B30;
        // cmp w8, #2
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B30;

    B25:
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B30;
        _ = MasterCostume3DDataModel.Id;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B30;
        _ = MasterCostume3DDataModel.ColorName;
        if (x19 == 0) goto B30;
        CallIndirect(x9);
        return;

    B30:
        UnresolvedCall();
    }

    public ChangeLiveCostumeColorCell.ViewData get_Data()
    {
        return Result();
    }

    public bool get_IsOn()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_IsSelected()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B5:
        UnresolvedCall();
    }

    public bool get_IsUnrelease()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B5:
        UnresolvedCall();
    }

    public Action<ChangeLiveCostumeColorCell> get_OnClick()
    {
        return Result();
    }

    public void set_Data(ChangeLiveCostumeColorCell.ViewData value)
    {
        TailCall(Unresolved);
    }

    public void set_IsOn(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.UI.Toggle.set_isOn);

    B5:
        UnresolvedCall();
    }

    public void set_IsSelected(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void set_IsUnrelease(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void set_OnClick(Action<ChangeLiveCostumeColorCell> value)
    {
        TailCall(Unresolved);
    }

}
