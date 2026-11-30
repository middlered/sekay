// Sekai.Core.Live.SekaiDofMixerBehaviour
namespace Sekai.Core.Live;

class SekaiDofMixerBehaviour
{
    public SekaiDofMixerBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Core.Live.PostEffectMixerBehaviourBase<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericStructType>..ctor);
    }

    protected override void DisablePostEffect(IPostEffect target, SekaiDofParamType paramType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w20, #2
        if (ArmCondition.EQ) goto B11;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B17;
        if (w20 != 0) goto B23;
        if (x19 == 0) goto B30;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B25;

    B11:
        if (x19 == 0) goto B30;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B27;

    B17:
        if (x19 == 0) goto B30;
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        goto B29;

    B23:
        return;

    B24:

    B25:
        TailJumpIndirect(x2);

    B26:

    B27:
        TailJumpIndirect(x3);

    B28:

    B29:
        TailJumpIndirect(x2);

    B30:
        UnresolvedCall();
    }

    protected override void OnSetupClip(TimelineClip[] clips)
    {
        // Generated implementations: 4, 112 bytes total.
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
        if (x20 == 0) goto B31;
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
        if (x23 != 0) goto B30;
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B30:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.Setup(/* … */);
        TailCall(Sekai.Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.Setup);

    B31:
        UnresolvedCall();
    }

    protected override void ProcessPostEffect(int currentClipIndex, double timelineTimeStamp, IPostEffect target, SekaiDofParamType paramType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B37;
        // cmp w9, w21
        if (ArmCondition.LS) goto B38;
        // cmp w20, #2
        if (ArmCondition.EQ) goto B15;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B21;
        if (w20 != 0) goto B36;
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.CalcBlend(/* … */);
        if (x19 == 0) goto B37;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B12;

    B14:
        goto B29;

    B15:
        if (x19 == 0) goto B37;
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        goto B31;

    B21:
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.CalcBlend(/* … */);
        if (x19 == 0) goto B37;
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B26;

    B28:

    B29:
        UnresolvedCall();
        goto B35;

    B30:

    B31:
        TailJumpIndirect(x3);

    B32:
        goto B34;

    B33:

    B34:

    B35:
        CallIndirect(x8);

    B36:
        return;

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
    }

}
