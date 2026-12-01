// Sekai.Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>
namespace Sekai.Timeline.Common;

class BlendBase<__Il2CppFullySharedGenericType>
{
    protected BlendBase(T d)
    {
        CallConstructor<System.Object>(/* … */);
        // cmp w8, #0
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public T CalcBlend(double timelineTimeStamp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w9 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        // fcmp d9, d0
        if (ArmCondition.LS) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B6;
        UnityEngine.AnimationCurve.Evaluate(/* … */);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 31)) != 0) goto B8;

    B8:
        CallIndirect(x8);
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B12;
        return Result();

    B10:
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B12;
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

    public static bool Setup(BlendBase<T>[] blends, TimelineClip[] timelineClips)
    {
        if ((w8 & (1UL << 0)) == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B17:
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.SetupRuntimeTimeStamp(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;

    B18:
        return Result();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B20:
        UnresolvedCall();
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.SetupRuntimeTimeStamp(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;

    B21:
        if ((w8 & (1UL << 0)) == 0) goto B26;
        if (w8 == 0) goto B27;

    B9:
        System.Type.GetTypeFromHandle(/* … */);
        if (x0 == 0) goto B3;

    B23:
        CallIndirect(x9);
        System.String.Concat(/* … */);
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnityEngine.Debug.LogError(/* … */);
        return Result();

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B27:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (x0 != 0) goto B23;

    B3:
        UnresolvedCall();
    }

    private static bool SetupRuntimeTimeStamp(BlendBase<T>[] blends, TimelineClip[] timelineClips)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B108;
        if (x20 == 0) goto B108;
        // cmp w25, w8
        if (ArmCondition.NE) goto B84;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B7:
        if (w8 == 0) goto B22;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B10:
        if (x22 == 0) goto B25;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B15:
        if (w8 == 0) goto B37;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B38;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B39;

    B18:
        if (x23 != 0) goto B83;
        goto B40;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B24:
        UnresolvedCall();
        if (x22 != 0) goto B11;

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B47;

    B27:
        if (w8 == 0) goto B48;

    B28:
        if ((w8 & (1UL << 0)) != 0) goto B49;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B50;

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B51;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B52;

    B32:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B102;

    B33:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B54;
        goto B55;

    B35:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B38:
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B39:
        UnresolvedCall();
        if (x23 != 0) goto B83;

    B40:
        if ((w8 & (1UL << 0)) != 0) goto B60;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B61;

    B42:
        if (w8 == 0) goto B62;

    B43:
        if ((w8 & (1UL << 0)) != 0) goto B63;

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B64;
        goto B65;

    B46:
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B47:
        UnresolvedCall();
        if (w8 != 0) goto B28;

    B48:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B49:
        if ((w8 & (1UL << 0)) != 0) goto B30;

    B50:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B51:
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B52:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B33;

    B102:
        if ((w9 & (1UL << 0)) != 0) goto B55;

    B54:
        UnresolvedCall();

    B55:
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B72;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B73;

    B57:
        if ((w8 & (1UL << 0)) != 0) goto B74;

    B58:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B75;
        goto B76;

    B60:
        if ((w8 & (1UL << 0)) != 0) goto B42;

    B61:
        UnresolvedCall();
        if (w8 != 0) goto B43;

    B62:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B44;

    B63:
        if ((w8 & (1UL << 0)) != 0) goto B65;

    B64:
        UnresolvedCall();

    B65:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B67;
        UnresolvedCall();

    B67:
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B78;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B79;

    B69:
        if ((w8 & (1UL << 0)) != 0) goto B80;

    B70:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B81;
        goto B82;

    B72:
        if ((w8 & (1UL << 0)) != 0) goto B57;

    B73:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B58;

    B74:
        if ((w8 & (1UL << 0)) != 0) goto B76;

    B75:
        UnresolvedCall();

    B76:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B78:
        if ((w8 & (1UL << 0)) != 0) goto B69;

    B79:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B70;

    B80:
        if ((w8 & (1UL << 0)) != 0) goto B82;

    B81:
        UnresolvedCall();

    B82:
        UnresolvedCall();

    B83:
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B103;

    B84:
        goto B108;

    B103:
        // cmp w25, #1
        if (ArmCondition.LT) goto B96;
        goto B105;

    B104:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w25, w24
        if (ArmCondition.EQ) goto B96;

    B105:
        // cmp w24, w8
        if (ArmCondition.HS) goto B99;
        // cmp w24, w8
        if (ArmCondition.HS) goto B99;
        if (x23 == 0) goto B98;
        if (x22 == 0) goto B98;
        if ((w8 & (1UL << 0)) != 0) goto B107;
        UnresolvedCall();

    B107:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Timeline.TimelineClip.end;
        if ((w8 & (1UL << 0)) != 0) goto B104;
        UnresolvedCall();
        goto B104;

    B96:

    B108:
        return Result();

    B98:
        UnresolvedCall();

    B99:
        UnresolvedCall();
    }

    public T get_BeginValue()
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public AnimationCurve get_BlendCurve()
    {
        UnresolvedCall();
        return Result();
    }

    public InClipBlendType get_BlendType()
    {
        UnresolvedCall();
        return Result();
    }

    public T get_EndValue()
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public double get_RuntimeBeginTimeStamp()
    {
        UnresolvedCall();
        return Result();
    }

    public double get_RuntimeEndTimeStamp()
    {
        UnresolvedCall();
        return Result();
    }

    private void set_RuntimeBeginTimeStamp(double value)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void set_RuntimeEndTimeStamp(double value)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

}
