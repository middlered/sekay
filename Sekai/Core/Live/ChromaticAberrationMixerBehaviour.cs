// Sekai.Core.Live.ChromaticAberrationMixerBehaviour
namespace Sekai.Core.Live;

class ChromaticAberrationMixerBehaviour
{
    public ChromaticAberrationMixerBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Core.Live.PostEffectMixerBehaviourBase<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericStructType>..ctor);
    }

    protected override void DisablePostEffect(IPostEffect target, ChromaticAberrationParamType paramType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w20, #1
        if (ArmCondition.EQ) goto B10;
        if (w20 != 0) goto B55;
        if (x19 == 0) goto B53;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B56;

    B10:
        if (x19 == 0) goto B53;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B62;

    B55:
        return;

    B17:

    B56:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();

    B57:
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B58;

    B25:

    B58:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B60;
        UnresolvedCall();

    B60:
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B61;

    B33:

    B61:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        if (x9 == 0) goto B40;

    B38:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B38;

    B40:
        UnresolvedCall();
        goto B42;

    B41:

    B42:
        TailJumpIndirect(x2);

    B43:

    B62:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();

    B63:
        if (x9 == 0) goto B50;

    B48:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B51;
        if (ArmCondition.NE) goto B48;

    B50:
        UnresolvedCall();
        goto B64;

    B51:

    B64:
        TailJumpIndirect(x2);

    B53:
        UnresolvedCall();
    }

    protected override void OnSetupClip(TimelineClip[] clips)
    {
        // Generated implementations: 7, 168 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x21 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B50;
        UnresolvedCall();
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x22 != 0) goto B15;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B18;
        if (x23 != 0) goto B22;
        goto B19;

    B18:
        UnresolvedCall();
        if (x23 != 0) goto B22;

    B19:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B22:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B25;
        if (x24 != 0) goto B29;
        goto B26;

    B25:
        UnresolvedCall();
        if (x24 != 0) goto B29;

    B26:
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B29:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.Setup(/* … */);
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.Setup(/* … */);
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.Setup(/* … */);
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        if (x22 != 0) goto B35;
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B35:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B38;
        if (x23 != 0) goto B42;
        goto B39;

    B38:
        UnresolvedCall();
        if (x23 != 0) goto B42;

    B39:
        if (w9 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B42:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B45;
        if (x23 != 0) goto B49;
        goto B46;

    B45:
        UnresolvedCall();
        if (x23 != 0) goto B49;

    B46:
        if (w9 != 0) goto B48;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B49:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.Setup(/* … */);
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.Setup(/* … */);
        TailCall(Sekai.Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.Setup);

    B50:
        UnresolvedCall();
    }

    protected override void ProcessPostEffect(int currentClipIndex, double timelineTimeStamp, IPostEffect target, ChromaticAberrationParamType paramType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B97;
        // cmp w9, w21
        if (ArmCondition.LS) goto B85;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B13;
        if (w20 != 0) goto B84;
        if (x19 == 0) goto B97;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B20;
        goto B97;

    B13:
        if (x19 == 0) goto B97;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B89;

    B19:
        CallIndirect(x8);
        if (x21 == 0) goto B97;

    B20:
        if (x0 == 0) goto B97;
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.CalcBlend(/* … */);
        if (x9 == 0) goto B87;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B93;
        if (ArmCondition.NE) goto B23;

    B87:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B62;
        goto B97;

    B26:

    B89:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B90;
        UnresolvedCall();

    B90:
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        goto B91;

    B34:

    B91:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        goto B92;

    B42:

    B92:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();

    B45:
        if (x9 == 0) goto B49;

    B47:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B51;
        if (ArmCondition.NE) goto B47;

    B49:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B52;
        goto B97;

    B51:
        CallIndirect(x8);
        if (x21 == 0) goto B97;

    B52:
        if (x0 == 0) goto B97;
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.CalcBlend(/* … */);
        if (x0 == 0) goto B97;
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.CalcBlend(/* … */);
        if (x0 == 0) goto B97;
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.CalcBlend(/* … */);
        if (x9 == 0) goto B81;

    B57:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B82;
        if (ArmCondition.NE) goto B57;
        goto B81;

    B93:
        CallIndirect(x8);
        if (x0 == 0) goto B97;

    B62:
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.CalcBlend(/* … */);
        if (x9 == 0) goto B94;

    B64:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B96;
        if (ArmCondition.NE) goto B64;

    B94:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B97;

    B69:
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.CalcBlend(/* … */);
        if (x9 == 0) goto B95;

    B71:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B74;
        if (ArmCondition.NE) goto B71;

    B95:
        UnresolvedCall();
        goto B98;

    B96:
        CallIndirect(x8);
        if (x0 != 0) goto B69;

    B97:
        UnresolvedCall();

    B74:

    B98:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B99;
        UnresolvedCall();

    B99:
        if (x9 == 0) goto B81;

    B79:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B82;
        if (ArmCondition.NE) goto B79;

    B81:
        UnresolvedCall();
        goto B83;

    B82:

    B83:
        CallIndirect(x8);

    B84:
        return;

    B85:
        UnresolvedCall();
    }

}
