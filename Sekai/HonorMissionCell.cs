// Sekai.HonorMissionCell
namespace Sekai;

class HonorMissionCell
{
    public HonorMissionCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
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

    B2:
        UnresolvedCall();
        if (x24 == 0) goto B44;
        if (x9 == 0) goto B7;
        if (x8 == 0) goto B44;
        // cmp w21, w22
        if (x9 != 0) goto B53;
        goto B44;

    B7:
        if (x8 == 0) goto B44;
        if (x9 == 0) goto B44;

    B53:
        CP.GameObjectUtility.DestroyInTransform(/* … */);
        if (x8 == 0) goto B44;
        if (x26 == 0) goto B44;
        // cmp w8, #1
        if (ArmCondition.LT) goto B65;
        goto B55;

    B13:
        // cmp w27, w8
        if (ArmCondition.GE) goto B65;

    B55:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B44;
        if (x0 == 0) goto B44;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B13;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B13;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (x23 == 0) goto B44;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;
        goto B24;

    B22:
        HonorMissionCell.SetupGachaTicketReward(/* … */);

    B57:
        // cmp x28, x8
        if (ArmCondition.GE) goto B13;

    B24:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x24 == 0) goto B44;
        _ = UserResource.ResourceType;
        // cmp w0, #0xf
        if (ArmCondition.EQ) goto B22;
        // cmp w0, #0x10
        if (ArmCondition.NE) goto B28;
        HonorMissionCell.SetupHonorReward(/* … */);
        goto B57;

    B28:
        _ = UserResource.ResourceType;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B34;
        if ((w8 & (1UL << 0)) == 0) goto B35;

    B30:
        if (w8 == 0) goto B63;

    B58:
        if ((w8 & (1UL << 0)) != 0) goto B60;

    B59:
        UnresolvedCall();

    B60:
        if (w8 != 0) goto B62;
        UnresolvedCall();

    B62:
        CP.LogUtility.LogError(/* … */);
        goto B57;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B30;

    B35:
        UnresolvedCall();
        if (w8 != 0) goto B58;

    B63:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B59;
        goto B60;

    B65:
        if (x0 == 0) goto B44;
        MissionCellView.SetProgress(/* … */);
        if (x8 == 0) goto B44;
        CP.Extensions.StringExtensions.ChangeNonBreakingSpace(/* … */);
        if (x21 == 0) goto B44;
        CallIndirect(x9);
        if (x0 == 0) goto B44;
        MissionCellView.SetCompleteLabel(/* … */);
        return;

    B44:
        UnresolvedCall();
    }

    private void SetupGachaTicketReward(UserResource ur)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B9;
        if (x0 == 0) goto B9;
        MasterDataManager.GetGachaTicket(/* … */);
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B9;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.UIPartsThumbnail.set_VisibleInnerText);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void SetupHonorReward(UserResource ur)
    {
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B24:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B11;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterHonor(/* … */);
        if (x0 == 0) goto B32;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B28;
        if (x8 != 0) goto B29;
        goto B11;

    B28:
        if (x8 == 0) goto B11;

    B29:
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        HonorUtility.CreateHonorImage(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.RectTransformExtensions.Stretch(/* … */);

    B32:
        return;

    B11:
        UnresolvedCall();
    }

    public HonorMissionCell.ViewData get_viewData()
    {
        return Result();
    }

    private void set_viewData(HonorMissionCell.ViewData value)
    {
        TailCall(Unresolved);
    }

}
