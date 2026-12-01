// Sekai.MusicRewardDialog
namespace Sekai;

class MusicRewardDialog
{
    public MusicRewardDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public void Setup(IReadOnlyList<UserResource> userResources)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        if (x8 == 0) goto B77;
        if (x20 == 0) goto B76;
        goto B13;

    B12:
        if (x8 == 0) goto B77;

    B13:
        // cmp x21, x8
        if (ArmCondition.GE) goto B47;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp x21, w0, sxtw
        if (ArmCondition.GE) goto B29;

    B19:
        if (x8 == 0) goto B77;
        // cmp x21, x9
        if (ArmCondition.HS) goto B75;
        if (x0 == 0) goto B77;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B34;
        goto B77;

    B28:
        CallIndirect(x8);
        // cmp x21, w0, sxtw
        if (ArmCondition.LT) goto B19;

    B29:
        if (x8 == 0) goto B77;
        // cmp x21, x9
        if (ArmCondition.HS) goto B75;
        if (x0 == 0) goto B77;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B12;

    B33:
        CallIndirect(x8);
        if (x8 == 0) goto B77;

    B34:
        // cmp x21, x9
        if (ArmCondition.HS) goto B75;
        if (x0 == 0) goto B77;
        _ = UnityEngine.GameObject.transform;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x8 == 0) goto B77;
        // cmp x21, x9
        if (ArmCondition.HS) goto B75;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x9 == 0) goto B42;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B44;
        if (ArmCondition.NE) goto B40;

    B42:
        UnresolvedCall();
        CallIndirect(x8);
        if (x24 != 0) goto B45;
        goto B77;

    B44:
        CallIndirect(x8);
        if (x24 == 0) goto B77;

    B45:
        UnresolvedCall();
        RewardUtility.GetDialogRewardMessage(/* … */);
        if (x23 == 0) goto B77;
        UI.CustomTextMesh.SetText(/* … */);
        goto B12;

    B47:
        if (x20 == 0) goto B77;
        if (x9 == 0) goto B52;

    B50:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B54;
        if (ArmCondition.NE) goto B50;

    B52:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B55;
        goto B77;

    B54:
        CallIndirect(x8);
        if (x8 == 0) goto B77;

    B55:
        // cmp w0, w8
        if (ArmCondition.LE) goto B70;
        if (x9 == 0) goto B60;

    B58:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B61;
        if (ArmCondition.NE) goto B58;

    B60:
        UnresolvedCall();
        goto B62;

    B61:

    B62:
        CallIndirect(x8);
        UnresolvedCall();
        if (x8 == 0) goto B77;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B71;
        if ((w8 & (1UL << 0)) == 0) goto B72;

    B65:
        if (w8 == 0) goto B73;

    B66:
        if ((w8 & (1UL << 0)) != 0) goto B67;

    B6:
        UnresolvedCall();

    B67:
        if (w8 != 0) goto B69;
        UnresolvedCall();

    B69:
        CP.LogUtility.LogError(/* … */);

    B70:
        return;

    B71:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B65;

    B72:
        UnresolvedCall();
        if (w8 != 0) goto B66;

    B73:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B6;
        goto B67;

    B75:
        UnresolvedCall();

    B76:
        // cmp w8, #0

    B77:
        UnresolvedCall();
    }

}
