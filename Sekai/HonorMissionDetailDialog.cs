// Sekai.HonorMissionDetailDialog
namespace Sekai;

class HonorMissionDetailDialog
{
    public HonorMissionDetailDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    protected override void OnClickOK()
    {
        if (x9 == 0) goto B5;
        CallIndirect(x10);

    B5:
        TailJumpIndirect(x2);
    }

    public void SetTransition()
    {
        // Generated implementations: 2, 320 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B6:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B17;
        UI.CustomTextMesh.SetText(/* … */);

    B21:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Unresolved);

    B11:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B17;
        UI.CustomTextMesh.SetText(/* … */);
        goto B21;

    B23:
        return;

    B17:
        UnresolvedCall();
    }

    private void SetTransitionType(MenuScreenType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        ScreenManager.PushUIScreen(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public void Setup(HonorMissionCell.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B41;
        if (x8 == 0) goto B5;

    B5:
        if (x9 == 0) goto B41;
        if (x0 == 0) goto B41;
        // cmp w8, w23
        // cmp w8, #0
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B41;
        UI.CustomTextMesh.SetText(/* … */);
        CP.Extensions.StringExtensions.ChangeNonBreakingSpace(/* … */);
        if (x22 == 0) goto B41;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B41;
        if (x22 == 0) goto B41;
        // cmp w8, #1
        if (ArmCondition.LT) goto B38;
        goto B15;

    B13:
        HonorMissionDetailDialog.SetupGachaTicketReward(/* … */);

    B14:
        // cmp w23, w8
        if (ArmCondition.GE) goto B38;

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B41;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B14;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B14;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        if (x8 == 0) goto B41;
        // cmp w9, #1
        if (ArmCondition.LT) goto B14;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x20 == 0) goto B41;
        _ = UserResource.ResourceType;
        // cmp w0, #0xf
        if (ArmCondition.EQ) goto B13;
        // cmp w0, #0x10
        if (ArmCondition.NE) goto B26;
        HonorMissionDetailDialog.SetupHonorReward(/* … */);
        goto B14;

    B26:
        _ = UserResource.ResourceType;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B34;
        if ((w8 & (1UL << 0)) == 0) goto B35;

    B28:
        if (w8 == 0) goto B36;

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        CP.LogUtility.LogError(/* … */);
        goto B14;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B35:
        UnresolvedCall();
        if (w8 != 0) goto B29;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B30;
        goto B31;

    B38:
        HonorMissionDetailDialog.SetTransition(/* … */);
        if (x0 == 0) goto B41;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B41;
        // cmp x8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B41:
        UnresolvedCall();
    }

    private void SetupGachaTicketReward(UserResource ur)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B10;
        if (x0 == 0) goto B10;
        MasterDataManager.GetGachaTicket(/* … */);
        if (x0 == 0) goto B9;
        if (x0 == 0) goto B10;
        _ = UnityEngine.GameObject.transform;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B10;
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void SetupHonorReward(UserResource ur)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B19;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterHonor(/* … */);
        if (x0 == 0) goto B9;
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B10;
        if (x0 != 0) goto B11;
        goto B19;

    B9:
        return;

    B10:
        if (x0 == 0) goto B19;

    B11:
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        HonorUtility.CreateHonorImage(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        WordingManager.Get(/* … */);
        System.String.Format(/* … */);
        if (x22 == 0) goto B19;
        UI.CustomTextMesh.SetText(/* … */);
        if (x22 == 0) goto B19;
        CallIndirect(x9);
        HonorUtility.GetHonorLevelStr(/* … */);
        System.String.Concat(/* … */);
        CallIndirect(x9);
        if (x19 == 0) goto B19;
        CallIndirect(x9);
        CP.Extensions.StringExtensions.ChangeNonBreakingSpace(/* … */);
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B19:
        UnresolvedCall();
    }

    public Action<MenuScreenType> get_OnPreTransitionMethod()
    {
        return Result();
    }

    public HonorMissionCell.ViewData get_viewData()
    {
        return Result();
    }

    public void set_OnPreTransitionMethod(Action<MenuScreenType> value)
    {
        TailCall(Unresolved);
    }

    private void set_viewData(HonorMissionCell.ViewData value)
    {
        TailCall(Unresolved);
    }

}
