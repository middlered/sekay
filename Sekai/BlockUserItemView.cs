// Sekai.BlockUserItemView
namespace Sekai;

class BlockUserItemView
{
    public BlockUserItemView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(BlockUserViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B71;
        if (x0 == 0) goto B71;
        UI.CustomTextMesh.SetText(/* … */);
        if (w8 == 0) goto B90;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B6:
        if (x1 != 0) goto B12;

    B7:
        if (x8 != 0) goto B16;
        goto B14;

    B90:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B10:
        if (x0 == 0) goto B71;
        UI.CustomTextMesh.SetText(/* … */);
        if (x1 == 0) goto B7;

    B12:
        if (x0 == 0) goto B71;
        CallIndirect(x9);
        if (x0 == 0) goto B71;
        UIPartsCardThumbnail.SetMemorialEffect(/* … */);
        if (x8 != 0) goto B16;

    B14:
        if (x8 == 0) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B71;

    B16:
        goto B19;

    B18:
        if (x8 == 0) goto B71;

    B19:
        // cmp x23, x9
        if (ArmCondition.GE) goto B39;
        if (x22 == 0) goto B18;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B28;
        goto B71;

    B27:
        CallIndirect(x8);
        if (x8 == 0) goto B71;

    B28:
        // cmp x23, x9
        if (ArmCondition.HS) goto B87;
        if (x22 == 0) goto B71;
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B75;
        goto B71;

    B36:
        CallIndirect(x8);
        if (x8 == 0) goto B71;

    B75:
        // cmp x23, x9
        if (ArmCondition.HS) goto B87;
        UnresolvedCall();
        goto B18;

    B39:
        if (x8 == 0) goto B71;
        goto B44;

    B41:
        // cmp w23, w8
        if (ArmCondition.HS) goto B87;
        UnresolvedCall();

    B43:
        if (x8 == 0) goto B71;

    B44:
        // cmp x27, x9
        if (ArmCondition.GE) goto B77;
        if (x23 == 0) goto B43;
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        HonorUtility.TryFindUserHonorMissionProgress(/* … */);
        if (x8 == 0) goto B71;
        // cmp x27, x9
        if (ArmCondition.HS) goto B87;
        if (x9 == 0) goto B71;
        // cmp w23, w10
        if (ArmCondition.HS) goto B87;
        HonorUtility.Instantiate(/* … */);
        if (x24 == 0) goto B71;
        if (x0 == 0) goto B41;
        UnresolvedCall();
        if (x0 != 0) goto B41;
        goto B55;

    B77:
        if (x26 == 0) goto B71;
        goto B81;

    B67:
        // cmp x27, x8
        if (ArmCondition.HS) goto B87;
        UnresolvedCall();

    B80:
        if (x26 == 0) goto B71;

    B81:
        // cmp x22, x8
        if (ArmCondition.GE) goto B69;
        if (x8 != 0) goto B80;
        if (x8 == 0) goto B71;
        // cmp x27, x9
        if (ArmCondition.HS) goto B87;
        if (w8 != 0) goto B85;
        UnresolvedCall();

    B85:
        HonorUtility.InstantiateEmpty(/* … */);
        if (x0 == 0) goto B67;
        UnresolvedCall();
        if (x0 != 0) goto B67;

    B55:
        UnresolvedCall();
        UnresolvedCall();

    B69:
        if (x0 == 0) goto B71;
        TailCall(Sekai.PlayerFrameListCell.Setup);

    B71:
        UnresolvedCall();

    B87:
        UnresolvedCall();
    }

}
