// Sekai.NormalMissionCell
namespace Sekai;

class NormalMissionCell
{
    public NormalMissionCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void Setup(NormalMissionCell.ViewData viewData)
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
        if (x24 == 0) goto B71;
        if (x9 == 0) goto B7;
        if (x8 == 0) goto B71;
        // cmp w22, w10
        if (x9 != 0) goto B9;
        goto B71;

    B7:
        if (x8 == 0) goto B71;
        if (x9 == 0) goto B71;

    B9:
        if (x0 == 0) goto B71;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B71;
        UnityEngine.Transform.GetEnumerator(/* … */);
        goto B13;

    B12:
        UnityEngine.Object.Destroy(/* … */);

    B13:
        if (x25 == 0) goto B73;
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
        if (x25 == 0) goto B74;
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
        if (x0 == 0) goto B75;
        // cmp w10, w9
        if (ArmCondition.LO) goto B72;
        // cmp x8, x1
        if (ArmCondition.NE) goto B72;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B12;
        UnresolvedCall();
        goto B12;

    B33:
        UnresolvedCall();
        if (x0 == 0) goto B41;

    B89:
        if (x9 == 0) goto B90;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B36;

    B90:
        UnresolvedCall();
        goto B91;

    B39:

    B91:
        CallIndirect(x9);

    B41:
        if (x25 != 0) goto B77;
        // cmp w20, #6
        if (ArmCondition.EQ) goto B44;
        if (w20 != 0) goto B70;

    B44:
        if (x8 == 0) goto B71;
        if (x20 == 0) goto B71;
        // cmp w8, #1
        if (ArmCondition.LT) goto B65;
        goto B95;

    B93:

    B94:

    B49:
        // cmp w27, w8
        if (ArmCondition.GE) goto B65;

    B95:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B71;
        if (x0 == 0) goto B71;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B49;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B49;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B62;
        if (x23 == 0) goto B71;
        // cmp w8, #1
        if (ArmCondition.LT) goto B94;

    B98:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x8 == 0) goto B71;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B71;
        UIPartsThumbnail.Stretch(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B98;
        goto B93;

    B62:
        if (x8 == 0) goto B71;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B71;
        UIPartsThumbnail.Stretch(/* … */);
        goto B49;

    B65:
        if (x0 == 0) goto B71;
        MissionCellView.SetProgress(/* … */);
        if (x8 == 0) goto B71;
        CP.Extensions.StringExtensions.ChangeNonBreakingSpace(/* … */);
        if (x21 == 0) goto B71;
        CallIndirect(x9);
        if (x0 == 0) goto B71;
        MissionCellView.SetCompleteLabel(/* … */);

    B70:
        return;

    B71:
        UnresolvedCall();

    B72:
        UnresolvedCall();
        goto B76;

    B73:
        UnresolvedCall();
        goto B76;

    B74:
        UnresolvedCall();
        goto B76;

    B75:
        UnresolvedCall();

    B76:

    B77:
        UnresolvedCall();
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;

    B101:
        // cmp w1, #1
        if (ArmCondition.NE) goto B103;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B89;
        goto B41;

    B103:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public NormalMissionCell.ViewData get_viewData()
    {
        return Result();
    }

    private void set_viewData(NormalMissionCell.ViewData value)
    {
        TailCall(Unresolved);
    }

}
