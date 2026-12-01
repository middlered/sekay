// Sekai.Core.Live.LightOverlayMixerBehaviour
namespace Sekai.Core.Live;

class LightOverlayMixerBehaviour
{
    public LightOverlayMixerBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Core.Live.PostEffectMixerBehaviourBase<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericStructType>..ctor);
    }

    protected override void DisablePostEffect(IPostEffect target, LightOverlayParamType paramType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w20, #1
        if (ArmCondition.EQ) goto B10;
        if (w20 != 0) goto B17;
        if (x19 == 0) goto B22;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B7;

    B9:
        goto B16;

    B10:
        if (x19 == 0) goto B22;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B13;

    B15:

    B16:
        UnresolvedCall();
        goto B21;

    B17:
        return;

    B18:
        goto B20;

    B19:

    B20:

    B21:
        TailJumpIndirect(x2);

    B22:
        UnresolvedCall();
    }

    protected override void OnSetupClip(TimelineClip[] clips)
    {
        // Generated implementations: 5, 120 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B39;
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

    B39:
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
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x24 != 0) goto B40;
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B40:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        if (x24 != 0) goto B37;
        if (w9 != 0) goto B44;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B37:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.Setup(/* … */);
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.Setup(/* … */);
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.Setup(/* … */);
        TailCall(Sekai.Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.Setup);

    B38:
        UnresolvedCall();
    }

    protected override void ProcessPostEffect(int currentClipIndex, double timelineTimeStamp, IPostEffect target, LightOverlayParamType paramType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B49;
        // cmp w9, w21
        if (ArmCondition.LS) goto B50;
        // cmp w20, #1
        if (ArmCondition.GT) goto B61;
        if (w20 == 0) goto B14;
        // cmp w20, #1
        if (ArmCondition.NE) goto B48;
        if (x8 == 0) goto B49;
        if (x0 == 0) goto B49;
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.CalcBlend(/* … */);
        if (x19 == 0) goto B49;
        if (x9 == 0) goto B60;

    B58:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B58;

    B60:
        goto B22;

    B61:
        // cmp w20, #2
        if (ArmCondition.EQ) goto B23;
        // cmp w20, #3
        if (ArmCondition.NE) goto B48;
        if (x8 == 0) goto B49;
        if (x0 == 0) goto B49;
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.CalcBlend(/* … */);
        if (x19 == 0) goto B49;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B69;
        if (ArmCondition.NE) goto B11;

    B13:
        goto B39;

    B14:
        if (x8 == 0) goto B49;
        if (x0 == 0) goto B49;
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.CalcBlend(/* … */);
        if (x19 == 0) goto B49;
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B19;

    B21:

    B22:
        UnresolvedCall();
        goto B43;

    B23:
        if (x8 == 0) goto B49;
        if (x0 == 0) goto B49;
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.CalcBlend(/* … */);
        if (x19 == 0) goto B49;
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B36;

    B38:

    B39:
        UnresolvedCall();
        goto B47;

    B40:
        goto B42;

    B69:
        goto B46;

    B41:

    B42:

    B43:
        CallIndirect(x8);
        goto B48;

    B45:

    B46:

    B47:
        CallIndirect(x8);

    B48:
        return;

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
    }

}
