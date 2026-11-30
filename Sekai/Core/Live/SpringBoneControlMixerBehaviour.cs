// Sekai.Core.Live.SpringBoneControlMixerBehaviour
namespace Sekai.Core.Live;

class SpringBoneControlMixerBehaviour
{
    public SpringBoneControlMixerBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Core.Live.CharacterMixerBehaviour<__Il2CppFullySharedGenericType>..ctor);
    }

    private void ApplyGlobalOverrides(SpringBoneControlClip clip)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B41;
        if (w8 != 0) goto B6;
        if (w8 != 0) goto B6;
        if (w8 == 0) goto B40;

    B6:
        if (x0 == 0) goto B41;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (x0 == 0) goto B41;
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.CalcBlend(/* … */);
        // fcmp s0, s1
        if (ArmCondition.EQ) goto B40;
        if (x0 == 0) goto B41;
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.CalcBlend(/* … */);
        // fcmp s0, s1
        if (ArmCondition.EQ) goto B40;
        if (x0 == 0) goto B41;
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.CalcBlend(/* … */);
        // fcmp s0, s1
        if (ArmCondition.EQ) goto B40;
        if (x8 == 0) goto B41;
        if (x0 == 0) goto B41;
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.CalcBlend(/* … */);
        if (x0 == 0) goto B41;
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.CalcBlend(/* … */);
        if (x0 == 0) goto B41;
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.CalcBlend(/* … */);
        if (x22 == 0) goto B41;
        // cmp w8, #1
        if (ArmCondition.LT) goto B34;
        goto B21;

    B20:
        // cmp x23, x8
        if (ArmCondition.GE) goto B34;

    B21:
        if (w8 == 0) goto B24;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        goto B25;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;

    B25:
        if (w8 == 0) goto B28;
        if (x21 == 0) goto B41;

    B28:
        if (w8 == 0) goto B31;
        if (x21 == 0) goto B41;

    B31:
        if (w8 == 0) goto B20;
        if (x21 == 0) goto B41;
        goto B20;

    B34:
        if (w8 == 0) goto B36;

    B36:
        if (w8 == 0) goto B38;

    B38:
        if (w8 == 0) goto B40;

    B40:
        return;

    B41:
        UnresolvedCall();
    }

    public override void DisableProcess()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B6:
        if (x8 == 0) goto B21;
        if (x22 == 0) goto B10;
        if (x8 == 0) goto B10;
        // cmp w8, w9
        // ccmp w8, #1, #8, eq
        if (ArmCondition.GE) goto B11;

    B10:
        return;

    B11:
        goto B13;

    B12:
        // cmp x24, x8
        if (ArmCondition.GE) goto B10;

    B13:
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        goto B17;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B17:
        if (x8 == 0) goto B21;
        // cmp x24, x9
        if (ArmCondition.HS) goto B22;
        if (x20 == 0) goto B21;
        goto B12;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    public override void EnableProcess()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B6:
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        goto B16;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B14:
        if (x20 == 0) goto B18;
        if (w8 == 0) goto B17;

    B16:
        return;

    B17:
        TailCall(Sekai.Core.Live.SpringBoneControlMixerBehaviour.ApplyGlobalOverrides);

    B18:
        UnresolvedCall();
    }

    public void Initialize(CharacterTrackAsset<TClip>.State state, OriginalSpringParams[] originalSpringParams, SpringManager springManager, TimelineClip[] clips, PlayableDirector director)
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

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B6;
        // cmp x9, x1
        if (ArmCondition.NE) goto B10;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B7;
        goto B10;

    B6:

    B7:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B11;
        // cmp x9, x1
        if (ArmCondition.NE) goto B10;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B12;

    B10:
        UnresolvedCall();

    B11:

    B12:
        UnresolvedCall();
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        goto B48;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B48;

    B16:
        if (x8 == 0) goto B49;
        if (x8 == 0) goto B48;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Object.op_Equality(/* … */);
        if (x20 == 0) goto B48;
        if ((w0 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();
        if (x19 == 0) goto B48;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x20 != 0) goto B29;
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B29:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        if (x21 != 0) goto B35;
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B35:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        if (x22 != 0) goto B41;
        if (w9 != 0) goto B40;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B41:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        if (x23 != 0) goto B47;
        if (w9 != 0) goto B46;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B47:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.Setup(/* … */);
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.Setup(/* … */);
        TailCall(Sekai.Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.Setup);

    B48:
        return;

    B49:
        UnresolvedCall();
    }

    public void UnbindInitialize(CharacterTrackAsset<TClip>.State state)
    {
        TailCall(Unresolved);
    }

}
