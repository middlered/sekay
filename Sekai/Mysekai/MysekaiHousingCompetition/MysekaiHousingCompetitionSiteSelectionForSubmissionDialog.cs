// Sekai.Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionSiteSelectionForSubmissionDialog
namespace Sekai.Mysekai.MysekaiHousingCompetition;

class MysekaiHousingCompetitionSiteSelectionForSubmissionDialog
{
    public MysekaiHousingCompetitionSiteSelectionForSubmissionDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public override void Close()
    {
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionSiteSelectionForSubmissionDialog.Dispose(/* … */);
        TailCall(Sekai.DialogBase.Close);
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x0 == 0) goto B9;
        UnresolvedCall();

    B5:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        return;

    B7:
        if (x0 == 0) goto B9;
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    protected override void OnClickCancel()
    {
        if (x21 == 0) goto B7;
        if (x22 == 0) goto B4;
        Mysekai.MysekaiHousingCompetition.SiteSelectionForSubmissionModel.ConvertToSubmissionScope(/* … */);
        Mysekai.MysekaiHousingCompetition.SiteSelectionForSubmissionModel.ConvertToSiteType(/* … */);
        CallIndirect(x8);

    B7:
        Common2ButtonDialog.OnClickCancel(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        if (x21 == 0) goto B7;
        if (x22 == 0) goto B4;
        Mysekai.MysekaiHousingCompetition.SiteSelectionForSubmissionModel.ConvertToSubmissionScope(/* … */);
        Mysekai.MysekaiHousingCompetition.SiteSelectionForSubmissionModel.ConvertToSiteType(/* … */);
        CallIndirect(x8);

    B7:
        Common2ButtonDialog.OnClickOK(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private void OnScopeChanged(int index)
    {
        if (x8 == 0) goto B3;
        // cmp w10, #2
        // ccmp w1, #1, #0, eq
        if (x0 == 0) goto B3;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionSiteSelectionForSubmissionDialog.RefreshSiteToggleGroup);

    B3:
        UnresolvedCall();
    }

    private void OnSiteChanged(int index)
    {
        if (x8 == 0) goto B6;
        // cmp w9, #2
        if (ArmCondition.NE) goto B4;
        // cmp w9, #1
        if (ArmCondition.NE) goto B4;

    B4:
        if (x0 == 0) goto B6;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionSiteSelectionForSubmissionDialog.RefreshSiteToggleGroup);

    B6:
        UnresolvedCall();
    }

    private void Refresh()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionSiteSelectionForSubmissionDialog.RefreshSiteToggleGroup);

    B3:
        UnresolvedCall();
    }

    private void RefreshScopeToggleGroup()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify);

    B3:
        UnresolvedCall();
    }

    private void RefreshSiteToggle(CustomToggle target, int index)
    {
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B15;
        Mysekai.MysekaiHousingCompetition.SiteSelectionForSubmissionModel.ConvertToSiteType(/* … */);
        if (w9 == 0) goto B16;

    B14:
        Mysekai.MysekaiUtility.IsReleasedSiteType(/* … */);
        if (x19 != 0) goto B7;
        goto B12;

    B15:
        UnresolvedCall();
        Mysekai.MysekaiHousingCompetition.SiteSelectionForSubmissionModel.ConvertToSiteType(/* … */);
        if (w9 != 0) goto B14;

    B16:
        UnresolvedCall();
        Mysekai.MysekaiUtility.IsReleasedSiteType(/* … */);
        if (x19 == 0) goto B12;

    B7:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w22 == 0) goto B11;
        if (x0 == 0) goto B12;
        Mysekai.MysekaiHousingCompetition.SiteSelectionForSubmissionModel.IsSelectableSiteType(/* … */);
        TailCall(UnityEngine.Behaviour.set_enabled);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void RefreshSiteToggleGroup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        if (x8 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);

    B6:
        UnresolvedCall();
    }

    private void Setup(Action<SiteSelectionForSubmissionResult> onResult)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        Mysekai.MysekaiUtility.IsReleasedSiteType(/* … */);
        Mysekai.MysekaiHousingCompetition.SiteSelectionForSubmissionModel.GetRestrictSubmissionScopeTitle(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionSiteSelectionForSubmissionDialog.RefreshSiteToggleGroup);

    B16:
        UnresolvedCall();
    }

    public static MysekaiHousingCompetitionSiteSelectionForSubmissionDialog Show(Action<SiteSelectionForSubmissionResult> onResult)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.MysekaiUtility.IsReleasedSiteType(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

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
        Mysekai.MysekaiUtility.IsReleasedSiteType(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        if (w8 == 0) goto B13;
        Mysekai.MysekaiUtility.IsReleasedSiteType(/* … */);
        if (w0 == 0) goto B14;

    B8:
        if (w8 != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B16;
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionSiteSelectionForSubmissionDialog.Setup(/* … */);
        return Result();

    B13:
        UnresolvedCall();
        Mysekai.MysekaiUtility.IsReleasedSiteType(/* … */);
        if (w0 != 0) goto B8;

    B14:
        if (w8 != 0) goto B10;
        goto B9;

    B16:
        UnresolvedCall();
    }

}
