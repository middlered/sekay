// Sekai.StartDashMissionCell
namespace Sekai;

class StartDashMissionCell
{
    public StartDashMissionCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void Setup(StartDashMissionCell.ViewData viewData)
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
        if (x24 == 0) goto B69;
        if (x9 == 0) goto B7;
        if (x8 == 0) goto B69;
        // cmp w10, w11
        if (x9 != 0) goto B9;
        goto B69;

    B7:
        if (x8 == 0) goto B69;
        if (x9 == 0) goto B69;

    B9:
        if (x0 == 0) goto B69;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B69;
        UnityEngine.Transform.GetEnumerator(/* … */);
        goto B13;

    B12:
        UnityEngine.Object.Destroy(/* … */);

    B13:
        if (x25 == 0) goto B71;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        if (x25 == 0) goto B72;
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B28;

    B27:

    B28:
        CallIndirect(x8);
        if (x0 == 0) goto B73;
        // cmp w10, w9
        if (ArmCondition.LO) goto B70;
        // cmp x8, x1
        if (ArmCondition.NE) goto B70;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B12;
        UnresolvedCall();
        goto B12;

    B33:
        UnresolvedCall();
        if (x0 == 0) goto B41;

    B86:
        if (x9 == 0) goto B87;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B36;

    B87:
        UnresolvedCall();
        goto B88;

    B39:

    B88:
        CallIndirect(x9);

    B41:
        if (x25 != 0) goto B97;
        // cmp w20, #6
        if (ArmCondition.EQ) goto B44;
        if (w20 != 0) goto B68;

    B44:
        if (x8 == 0) goto B69;
        if (x20 == 0) goto B69;
        // cmp w8, #1
        if (ArmCondition.LT) goto B63;
        goto B91;

    B89:

    B90:

    B49:
        // cmp w27, w8
        if (ArmCondition.GE) goto B63;

    B91:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B69;
        if (x0 == 0) goto B69;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B49;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B49;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B61;
        if (x23 == 0) goto B69;
        // cmp w8, #1
        if (ArmCondition.LT) goto B90;

    B94:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x8 == 0) goto B69;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B94;
        goto B89;

    B61:
        if (x8 == 0) goto B69;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        goto B49;

    B63:
        if (x0 == 0) goto B69;
        MissionCellView.SetProgress(/* … */);
        if (x8 == 0) goto B69;
        CP.Extensions.StringExtensions.ChangeNonBreakingSpace(/* … */);
        if (x21 == 0) goto B69;
        CallIndirect(x9);
        if (x0 == 0) goto B69;
        MissionCellView.SetCompleteLabel(/* … */);

    B68:
        return;

    B69:
        UnresolvedCall();

    B70:
        UnresolvedCall();
        goto B74;

    B71:
        UnresolvedCall();
        goto B74;

    B72:
        UnresolvedCall();
        goto B74;

    B73:
        UnresolvedCall();

    B74:

    B97:
        UnresolvedCall();
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;

    B99:
        // cmp w1, #1
        if (ArmCondition.NE) goto B101;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B86;
        goto B41;

    B101:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public StartDashMissionCell.ViewData get_viewData()
    {
        return Result();
    }

    private void set_viewData(StartDashMissionCell.ViewData value)
    {
        TailCall(Unresolved);
    }

}
