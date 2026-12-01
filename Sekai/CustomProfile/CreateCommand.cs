// Sekai.CustomProfile.CreateCommand
namespace Sekai.CustomProfile;

class CreateCommand
{
    public CreateCommand(IContentAccesable accesable, int layer)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public override void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B35;
        if (x9 == 0) goto B36;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B5;

    B36:
        UnresolvedCall();
        CallIndirect(x8);
        if (w9 == 0) goto B39;

    B37:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        goto B23;

    B38:
        CallIndirect(x8);
        if (w9 != 0) goto B37;

    B39:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;

    B13:
        if (x20 == 0) goto B35;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B40;
        goto B35;

    B20:
        CallIndirect(x8);
        if (x0 == 0) goto B35;

    B40:
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B42;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;

    B23:
        return;

    B42:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;

    B25:
        if (x19 == 0) goto B35;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B35;

    B43:
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B45;
        TailCall(UnityEngine.Object.Destroy);

    B45:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B34:
        CallIndirect(x8);
        if (x0 != 0) goto B43;

    B35:
        UnresolvedCall();
    }

    public override void Execute()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B69;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 != 0) goto B10;
        goto B69;

    B9:
        CallIndirect(x8);
        if (x20 == 0) goto B69;

    B10:
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B17;
        goto B69;

    B16:
        CallIndirect(x8);
        if (x0 == 0) goto B69;

    B17:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B69;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B29;
        if (x20 == 0) goto B69;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B27;
        goto B69;

    B26:
        CallIndirect(x8);
        if (x0 == 0) goto B69;

    B27:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B69;
        UnityEngine.GameObject.SetActive(/* … */);

    B29:
        if (x20 == 0) goto B69;
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B72;
        goto B69;

    B36:
        CallIndirect(x8);
        if (x0 == 0) goto B69;

    B72:
        _ = UnityEngine.Transform.localPosition;
        if (x9 == 0) goto B73;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B75;
        if (ArmCondition.NE) goto B39;

    B73:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 != 0) goto B44;
        goto B69;

    B75:
        CallIndirect(x8);
        if (x20 == 0) goto B69;

    B44:
        if (x9 == 0) goto B48;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B46;

    B48:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B76;
        goto B69;

    B50:
        CallIndirect(x8);
        if (x0 == 0) goto B69;

    B76:
        _ = UnityEngine.Transform.localScale;
        if (x9 == 0) goto B77;

    B53:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B79;
        if (ArmCondition.NE) goto B53;

    B77:
        UnresolvedCall();
        CallIndirect(x8);
        if (x19 != 0) goto B58;
        goto B69;

    B79:
        CallIndirect(x8);
        if (x19 == 0) goto B69;

    B58:
        if (x9 == 0) goto B62;

    B60:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B68;
        if (ArmCondition.NE) goto B60;

    B62:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B69;

    B80:
        _ = UnityEngine.Transform.rotation;
        if (x9 == 0) goto B81;

    B65:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B70;
        if (ArmCondition.NE) goto B65;

    B81:
        UnresolvedCall();
        goto B82;

    B68:
        CallIndirect(x8);
        if (x0 != 0) goto B80;

    B69:
        UnresolvedCall();

    B70:

    B82:
        TailJumpIndirect(x2);
    }

    public override void Redo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B12;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B10;
        goto B12;

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B12;

    B10:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.GameObject.SetActive);

    B12:
        UnresolvedCall();
    }

    public override void Undo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B12;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B10;
        goto B12;

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B12;

    B10:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.GameObject.SetActive);

    B12:
        UnresolvedCall();
    }

}
