// Sekai.Core.Live.DirectionalBlurMixerBehaviour
namespace Sekai.Core.Live;

class DirectionalBlurMixerBehaviour
{
    public DirectionalBlurMixerBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Core.Live.PostEffectMixerBehaviourBase<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericStructType>..ctor);
    }

    protected override void DisablePostEffect(IPostEffect target, DirectionalBlurParamType paramType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w20, #1
        if (ArmCondition.EQ) goto B10;
        if (w20 != 0) goto B16;
        if (x19 == 0) goto B47;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B18;

    B10:
        if (x19 == 0) goto B47;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B48;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B30;

    B16:
        return;

    B17:

    B18:
        CallIndirect(x8);
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        goto B24;

    B23:

    B24:
        CallIndirect(x8);
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B44;

    B29:

    B44:
        TailJumpIndirect(x2);

    B48:

    B30:
        CallIndirect(x8);
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B49;

    B35:

    B49:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();

    B50:
        if (x9 == 0) goto B42;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B40;

    B42:
        UnresolvedCall();
        goto B46;

    B43:

    B46:
        TailJumpIndirect(x2);

    B47:
        UnresolvedCall();
    }

    protected override void OnSetupClip(TimelineClip[] clips)
    {
        // Generated implementations: 5, 120 bytes total.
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

    B2:
        if (x19 == 0) goto B19;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B38;
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x22 != 0) goto B16;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B20;
        if (x23 != 0) goto B24;
        goto B21;

    B19:
        return;

    B20:
        UnresolvedCall();
        if (x23 != 0) goto B24;

    B21:
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B24:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.Setup(/* … */);
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.Setup(/* … */);
        if (w8 == 0) goto B27;
        if (x22 != 0) goto B31;
        goto B28;

    B27:
        UnresolvedCall();
        if (x22 != 0) goto B31;

    B28:
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B31:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        if (x22 != 0) goto B37;
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B37:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.Setup(/* … */);
        TailCall(Sekai.Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.Setup);

    B38:
        UnresolvedCall();
    }

    protected override void ProcessPostEffect(int currentClipIndex, double timelineTimeStamp, IPostEffect target, DirectionalBlurParamType paramType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B53;
        // cmp w9, w21
        if (ArmCondition.LS) goto B54;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B13;
        if (w20 != 0) goto B52;
        if (x19 == 0) goto B53;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B21;
        goto B53;

    B13:
        if (x19 == 0) goto B53;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B29;
        goto B53;

    B20:
        CallIndirect(x8);
        if (x21 == 0) goto B53;

    B21:
        if (x0 == 0) goto B53;
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.CalcBlend(/* … */);
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B37;
        goto B53;

    B28:
        CallIndirect(x8);
        if (x21 == 0) goto B53;

    B29:
        if (x0 == 0) goto B53;
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.CalcBlend(/* … */);
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B43;
        goto B53;

    B36:
        CallIndirect(x8);
        if (x0 == 0) goto B53;

    B37:
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.CalcBlend(/* … */);
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B48;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        goto B49;

    B42:
        CallIndirect(x8);
        if (x0 == 0) goto B53;

    B43:
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.CalcBlend(/* … */);
        if (x9 == 0) goto B47;

    B45:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B45;

    B47:
        UnresolvedCall();
        goto B51;

    B48:

    B49:
        CallIndirect(x8);
        goto B52;

    B50:

    B51:
        CallIndirect(x8);

    B52:
        return;

    B53:
        UnresolvedCall();

    B54:
        UnresolvedCall();
    }

}
