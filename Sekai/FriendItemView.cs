// Sekai.FriendItemView
namespace Sekai;

class FriendItemView
{
    public FriendItemView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.PlayerFrameListCell.Dispose);

    B5:
        UnresolvedCall();
    }

    public void Setup(FriendViewData data, bool isInviteDialog)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B102;
        if (x0 == 0) goto B102;
        UI.CustomTextMesh.SetText(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B10;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B8:
        if (x0 == 0) goto B102;
        UnityEngine.UI.Toggle.set_isOn(/* … */);

    B10:
        if (x0 == 0) goto B102;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (w8 == 0) goto B121;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;

    B13:
        if (x1 != 0) goto B19;
        goto B136;

    B121:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B17:
        if (x0 == 0) goto B102;
        UI.CustomTextMesh.SetText(/* … */);
        if (x1 == 0) goto B136;

    B19:
        if (x0 == 0) goto B102;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B124;
        UnresolvedCall();

    B124:
        if ((w8 & (1UL << 0)) != 0) goto B126;
        UnresolvedCall();

    B126:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B136;
        if ((w8 & (1UL << 0)) != 0) goto B129;
        UnresolvedCall();

    B129:
        if ((w9 & (1UL << 0)) != 0) goto B132;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B133;
        goto B134;

    B132:
        if ((w9 & (1UL << 0)) != 0) goto B134;

    B133:
        UnresolvedCall();

    B134:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B102;
        UIPartsCardThumbnail.SetMemorialEffect(/* … */);

    B136:
        if (x8 != 0) goto B23;
        if (x8 == 0) goto B102;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B102;

    B23:
        goto B26;

    B25:
        if (x8 == 0) goto B102;

    B26:
        // cmp x23, x9
        if (ArmCondition.GE) goto B46;
        if (x22 == 0) goto B25;
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B35;
        goto B102;

    B34:
        CallIndirect(x8);
        if (x8 == 0) goto B102;

    B35:
        // cmp x23, x9
        if (ArmCondition.HS) goto B118;
        if (x22 == 0) goto B102;
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B106;
        goto B102;

    B43:
        CallIndirect(x8);
        if (x8 == 0) goto B102;

    B106:
        // cmp x23, x9
        if (ArmCondition.HS) goto B118;
        UnresolvedCall();
        goto B25;

    B46:
        if (x8 == 0) goto B102;
        goto B51;

    B50:
        if (x8 == 0) goto B102;

    B51:
        // cmp w27, w9
        if (ArmCondition.GE) goto B110;
        if (x0 == 0) goto B102;
        _ = Honor.HonorInfo.IsValid;
        if (w0 == 0) goto B50;
        if (x8 == 0) goto B102;
        // cmp w27, w9
        if (ArmCondition.HS) goto B118;
        if (x8 == 0) goto B102;
        if (x22 == 0) goto B102;
        if (x8 == 0) goto B61;
        if (x8 != 0) goto B62;
        goto B102;

    B61:
        if (x8 == 0) goto B102;

    B62:
        // cmp w28, w9
        if (ArmCondition.HS) goto B118;
        if (w8 != 0) goto B65;
        UnresolvedCall();

    B65:
        HonorUtility.Instantiate(/* … */);
        if (x26 == 0) goto B102;
        if (x0 == 0) goto B48;
        UnresolvedCall();
        if (x0 == 0) goto B82;

    B48:
        // cmp w28, w8
        if (ArmCondition.HS) goto B118;
        UnresolvedCall();
        goto B50;

    B110:
        if (x25 == 0) goto B102;
        goto B113;

    B71:
        // cmp x27, x8
        if (ArmCondition.HS) goto B118;
        UnresolvedCall();

    B112:
        if (x25 == 0) goto B102;

    B113:
        // cmp x22, x8
        if (ArmCondition.GE) goto B83;
        if (x8 != 0) goto B112;
        if (x8 == 0) goto B102;
        // cmp x27, x9
        if (ArmCondition.HS) goto B118;
        if (w8 != 0) goto B117;
        UnresolvedCall();

    B117:
        HonorUtility.InstantiateEmpty(/* … */);
        if (x0 == 0) goto B71;
        UnresolvedCall();
        if (x0 != 0) goto B71;

    B82:
        UnresolvedCall();
        UnresolvedCall();

    B83:
        if (x21 == 0) goto B93;
        // cmp w8, #1
        if (ArmCondition.LT) goto B89;

    B86:
        if (x0 == 0) goto B102;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B86;
        if (x21 == 0) goto B102;

    B89:
        // cmp w8, w9
        if (ArmCondition.GE) goto B93;
        // cmp w8, w9
        if (ArmCondition.HS) goto B118;
        if (x0 == 0) goto B102;
        UnityEngine.GameObject.SetActive(/* … */);

    B93:
        if (x0 == 0) goto B99;
        _ = PlayerFrameModel.ExistPlayerFrame;
        if (w0 == 0) goto B99;
        if (x0 == 0) goto B102;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B102;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B102;
        TailCall(Sekai.PlayerFrameListCell.Setup);

    B99:
        if (x0 == 0) goto B102;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B102;
        TailCall(UnityEngine.GameObject.SetActive);

    B102:
        UnresolvedCall();

    B118:
        UnresolvedCall();
    }

    public CustomToggle get_FavoriteToggle()
    {
        return Result();
    }

}
