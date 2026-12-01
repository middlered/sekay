// Sekai.Streaming.AvatarWarpToObject
namespace Sekai.Streaming;

class AvatarWarpToObject
{
    public AvatarWarpToObject()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.FindObjectOfType<object>(/* … */);
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B7:
        if (w8 == 0) goto B16;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(CP.LogUtility.LogError);

    B13:
        return;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B16:
        UnresolvedCall();
        goto B8;
    }

    private void OnEnable()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B23;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;

    B6:
        if (x0 == 0) goto B34;
        CallIndirect(x9);
        if (x0 == 0) goto B23;
        if (x0 == 0) goto B34;
        CallIndirect(x9);
        if (x0 == 0) goto B34;
        if (x9 == 0) goto B36;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B12;

    B36:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B23;

    B15:
        if (x0 == 0) goto B34;
        CallIndirect(x9);
        if (x0 == 0) goto B34;
        if (x9 == 0) goto B38;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B19;

    B38:
        UnresolvedCall();
        goto B40;

    B39:
        CallIndirect(x9);
        if (x0 != 0) goto B15;

    B23:
        return;

    B24:

    B40:
        CallIndirect(x9);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B34;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B34;
        if (x9 == 0) goto B42;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B42:
        UnresolvedCall();
        goto B43;

    B32:

    B43:
        TailJumpIndirect(x2);

    B34:
        UnresolvedCall();
    }

}
