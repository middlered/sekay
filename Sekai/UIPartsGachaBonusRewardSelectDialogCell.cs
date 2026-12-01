// Sekai.UIPartsGachaBonusRewardSelectDialogCell
namespace Sekai;

class UIPartsGachaBonusRewardSelectDialogCell
{
    public UIPartsGachaBonusRewardSelectDialogCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private void OnClickCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    private void SetSelectedLabel(bool active)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void SetSelecting(bool active)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void Setup(UIPartsGachaBonusRewardSelectDialogCell.ViewData viewData)
    {
        UnresolvedCall();
        if (x19 == 0) goto B4;
        UIPartsGachaBonusRewardSelectDialogCell.SetupThumbnail(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    private void SetupThumbnail(MasterResourceBox box)
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B21;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B5;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B5:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B7:
        if (w8 == 0) goto B15;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        return;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B15:
        UnresolvedCall();
        goto B8;

    B16:
        if (x8 == 0) goto B21;
        if (w9 == 0) goto B22;
        if (x8 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B21;
        TailCall(Sekai.UIPartsItemThumbnail.Setup);

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    public int get_DataIndex()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public Action<UIPartsGachaBonusRewardSelectDialogCell> get_OnClick()
    {
        return Result();
    }

    public void set_OnClick(Action<UIPartsGachaBonusRewardSelectDialogCell> value)
    {
        TailCall(Unresolved);
    }

}
