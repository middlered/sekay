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
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B6:
        if (x1 != 0) goto B12;

    B7:
        if (x8 != 0) goto B16;
        goto B14;

    B9:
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
        if (x8 != 0) goto B16;

    B14:
        if (x8 == 0) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B71;

    B16:
        goto B19;

    B17:
        UnresolvedCall();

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
        if (ArmCondition.HS) goto B38;
        if (x22 == 0) goto B71;
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B37;
        goto B71;

    B36:
        CallIndirect(x8);
        if (x8 == 0) goto B71;

    B37:
        // cmp x23, x9
        if (ArmCondition.LO) goto B17;

    B38:
        UnresolvedCall();

    B39:
        if (x8 == 0) goto B71;
        goto B44;

    B41:
        // cmp w23, w8
        if (ArmCondition.HS) goto B38;
        UnresolvedCall();

    B43:
        if (x8 == 0) goto B71;

    B44:
        // cmp x27, x9
        if (ArmCondition.GE) goto B56;
        if (x23 == 0) goto B43;
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        HonorUtility.TryFindUserHonorMissionProgress(/* … */);
        if (x8 == 0) goto B71;
        // cmp x27, x9
        if (ArmCondition.HS) goto B38;
        if (x9 == 0) goto B71;
        // cmp w23, w10
        if (ArmCondition.HS) goto B38;
        HonorUtility.Instantiate(/* … */);
        if (x24 == 0) goto B71;
        if (x0 == 0) goto B41;
        UnresolvedCall();
        if (x0 != 0) goto B41;

    B55:
        UnresolvedCall();
        UnresolvedCall();

    B56:
        if (x24 == 0) goto B71;
        goto B59;

    B58:
        if (x24 == 0) goto B71;

    B59:
        // cmp x27, x8
        if (ArmCondition.GE) goto B69;
        if (x8 != 0) goto B58;
        if (x8 == 0) goto B71;
        // cmp x27, x9
        if (ArmCondition.HS) goto B38;
        if (w8 != 0) goto B65;
        UnresolvedCall();

    B65:
        HonorUtility.InstantiateEmpty(/* … */);
        if (x0 == 0) goto B67;
        UnresolvedCall();
        if (x0 == 0) goto B55;

    B67:
        // cmp x27, x8
        if (ArmCondition.HS) goto B38;
        UnresolvedCall();
        goto B58;

    B69:
        if (x0 == 0) goto B71;
        TailCall(Sekai.PlayerFrameListCell.Setup);

    B71:
        UnresolvedCall();
    }

}
