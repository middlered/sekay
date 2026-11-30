// Sekai.HonorMissionCell
namespace Sekai;

class HonorMissionCell
{
    public HonorMissionCell()
    {
        TailCall(Sekai.MissionCellBase..ctor);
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
        goto B47;

    B7:
        if (x8 == 0) goto B44;

    B47:
        _ = MissionCellBase.RewardThumbnailRoot;
        CP.GameObjectUtility.DestroyInTransform(/* … */);
        if (x8 == 0) goto B44;
        if (x26 == 0) goto B44;
        // cmp w8, #1
        if (ArmCondition.LT) goto B49;
        goto B14;

    B13:
        // cmp w27, w8
        if (ArmCondition.GE) goto B49;

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B44;
        if (x0 == 0) goto B44;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B13;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B13;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (x22 == 0) goto B44;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;
        goto B24;

    B22:
        HonorMissionCell.SetupGachaTicketReward(/* … */);

    B23:
        // cmp x23, x8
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
        goto B23;

    B28:
        _ = UserResource.ResourceType;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B34;
        if ((w8 & (1UL << 0)) == 0) goto B35;

    B30:
        if (w8 == 0) goto B36;

    B31:
        if ((w8 & (1UL << 0)) == 0) goto B37;

    B32:
        if (w8 == 0) goto B38;

    B33:
        CP.LogUtility.LogError(/* … */);
        goto B23;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B30;

    B35:
        UnresolvedCall();
        if (w8 != 0) goto B31;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B37:
        UnresolvedCall();
        if (w8 != 0) goto B33;

    B38:
        UnresolvedCall();
        goto B33;

    B49:
        MissionCellBase.SetProgress(/* … */);
        MissionCellBase.SetMissionContent(/* … */);
        MissionCellBase.SetCompleteLabel(/* … */);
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
        _ = MissionCellBase.RewardThumbnailRoot;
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
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B15;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterHonor(/* … */);
        if (x0 == 0) goto B22;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B20;
        goto B21;

    B20:

    B21:
        _ = MissionCellBase.RewardThumbnailRoot;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        HonorUtility.CreateHonorImage(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.RectTransformExtensions.Stretch(/* … */);

    B22:
        return;

    B15:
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
