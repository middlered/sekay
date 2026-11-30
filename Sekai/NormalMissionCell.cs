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
        // cmp w10, w11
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

    B34:
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        goto B40;

    B39:

    B40:
        CallIndirect(x8);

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
        goto B50;

    B48:

    B49:
        // cmp w27, w8
        if (ArmCondition.GE) goto B65;

    B50:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B71;
        if (x0 == 0) goto B71;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B49;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B49;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B62;
        if (x21 == 0) goto B71;
        // cmp w8, #1
        if (ArmCondition.LT) goto B49;

    B58:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x8 == 0) goto B71;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B71;
        UIPartsThumbnail.Stretch(/* … */);
        // cmp x28, x8
        if (ArmCondition.LT) goto B58;
        goto B48;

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
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;

    B82:
        // cmp w1, #1
        if (ArmCondition.NE) goto B86;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B34;
        goto B41;

    B86:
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
