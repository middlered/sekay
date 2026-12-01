// Sekai.Core.Live.CutInMixerBehaviour
namespace Sekai.Core.Live;

class CutInMixerBehaviour
{
    public CutInMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    private int GetCurrentClipIndex(Func<CutInClip, bool> contains)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B24;
        if (x20 == 0) goto B29;
        goto B27;

    B4:
        if (x8 == 0) goto B24;

    B27:
        // cmp w26, w9
        if (ArmCondition.GE) goto B23;
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B9;
        // cmp w12, w11
        if (ArmCondition.HS) goto B15;

    B9:
        if (w8 != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        if (w8 == 0) goto B17;
        Core.Live.CutInFlags.IsCutInActive(/* … */);
        if (w0 == 0) goto B4;
        goto B28;

    B15:
        // cmp x10, x9
        if (w8 != 0) goto B11;
        goto B10;

    B17:
        UnresolvedCall();
        Core.Live.CutInFlags.IsCutInActive(/* … */);
        if (w0 == 0) goto B4;

    B28:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (x22 == 0) goto B24;
        // fcmp d8, d0
        if (ArmCondition.PL) goto B4;
        goto B4;

    B29:
        goto B32;

    B30:
        Core.Live.CutInFlags.IsCutInActive(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;

    B31:
        if (x8 == 0) goto B24;

    B32:
        // cmp w21, w9
        if (ArmCondition.GE) goto B43;
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B36;
        // cmp w12, w11
        if (ArmCondition.HS) goto B41;

    B36:
        if (w8 != 0) goto B38;

    B37:
        UnresolvedCall();

    B38:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;
        if (w8 != 0) goto B30;
        UnresolvedCall();
        goto B30;

    B41:
        // cmp x10, x9
        if (w8 != 0) goto B38;
        goto B37;

    B43:

    B23:
        return Result();

    B24:
        UnresolvedCall();
    }

    private int GetCutInOffScreenSimulateIndex(double time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B24;
        goto B5;

    B4:
        if (x8 == 0) goto B24;

    B5:
        // cmp w20, w9
        if (ArmCondition.GE) goto B22;
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B9;
        // cmp w12, w11
        if (ArmCondition.HS) goto B15;

    B9:
        if (w8 != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        if (w8 == 0) goto B17;
        Core.Live.CutInFlags.IsCutInActive(/* … */);
        if (w0 == 0) goto B4;
        goto B18;

    B15:
        // cmp x10, x9
        if (w8 != 0) goto B11;
        goto B10;

    B17:
        UnresolvedCall();
        Core.Live.CutInFlags.IsCutInActive(/* … */);
        if (w0 == 0) goto B4;

    B18:
        if (x21 == 0) goto B24;
        // fcmp d0, d8
        if (ArmCondition.LT) goto B4;
        // fcmp d0, d8
        if (ArmCondition.HI) goto B4;
        goto B23;

    B22:

    B23:
        return Result();

    B24:
        UnresolvedCall();
    }

    private int GetMainOffScreenSimulateIndex(double time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B24;
        goto B5;

    B4:
        if (x8 == 0) goto B24;

    B5:
        // cmp w20, w9
        if (ArmCondition.GE) goto B22;
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B9;
        // cmp w12, w11
        if (ArmCondition.HS) goto B15;

    B9:
        if (w8 != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        if (w8 == 0) goto B17;
        Core.Live.CutInFlags.IsCutInActive(/* … */);
        if (w0 == 0) goto B4;
        goto B18;

    B15:
        // cmp x10, x9
        if (w8 != 0) goto B11;
        goto B10;

    B17:
        UnresolvedCall();
        Core.Live.CutInFlags.IsCutInActive(/* … */);
        if (w0 == 0) goto B4;

    B18:
        if (x21 == 0) goto B24;
        // fcmp d0, d8
        if (ArmCondition.LT) goto B4;
        // fcmp d0, d8
        if (ArmCondition.HI) goto B4;
        goto B23;

    B22:

    B23:
        return Result();

    B24:
        UnresolvedCall();
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if (x0 == 0) goto B2;
        _ = UnityEngine.Playables.PlayableDirector.time;
        Core.Live.CutInMixerBehaviour.SwitchCutIn(/* … */);
        TailCall(Sekai.Core.Live.CutInMixerBehaviour.TransitionCutIn);

    B2:
        UnresolvedCall();
    }

    public void Setup(CutInController controller)
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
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
        TailCall(Unresolved);
    }

    private void SwitchCutIn(double time)
    {
        // Generated implementations: 1, 64 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        Core.Live.CutInMixerBehaviour.GetCurrentClipIndex(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B13;
        // cmp w8, w0
        if (ArmCondition.EQ) goto B12;
        // cmn w8, #1
        if (ArmCondition.EQ) goto B8;
        if (x0 == 0) goto B19;
        Core.Live.Component.CutInController.EndCutIn(/* … */);

    B8:
        if (x8 == 0) goto B19;
        // cmp w21, w9
        if (ArmCondition.HS) goto B20;
        if (w8 == 0) goto B16;
        Core.Live.CutInFlags.IsCutInActive(/* … */);
        if (w0 != 0) goto B17;

    B12:
        return;

    B13:
        // cmn w8, #1
        if (ArmCondition.EQ) goto B12;
        if (x0 == 0) goto B19;
        TailCall(Sekai.Core.Live.Component.CutInController.EndCutIn);

    B16:
        UnresolvedCall();
        Core.Live.CutInFlags.IsCutInActive(/* … */);
        if (w0 == 0) goto B12;

    B17:
        if (x0 == 0) goto B19;
        Core.Live.Component.CutInController.BeginCutIn(/* … */);
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
    }

    private void TransitionCutIn(double time)
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B18;
        Core.Live.CutInMixerBehaviour.GetCutInOffScreenSimulateIndex(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B6;
        if (x0 == 0) goto B18;
        Core.Live.Component.CutInController.OnSuppressSpringBoneUpdate(/* … */);

    B6:
        Core.Live.CutInMixerBehaviour.GetMainOffScreenSimulateIndex(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B9;
        if (x0 == 0) goto B18;
        Core.Live.Component.CutInController.OnSuppressSpringBoneUpdate(/* … */);

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        Core.Live.CutInMixerBehaviour.GetCurrentClipIndex(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B17;
        if (x8 == 0) goto B18;
        // cmp w0, w9
        if (ArmCondition.HS) goto B19;
        if (w8 == 0) goto B16;
        Core.Live.CutInFlags.IsCutInActive(/* … */);
        if (w0 == 0) goto B17;

    B24:
        if (x0 == 0) goto B18;
        TailCall(Sekai.Core.Live.Component.CutInController.OnUpdateCutIn);

    B16:
        UnresolvedCall();
        Core.Live.CutInFlags.IsCutInActive(/* … */);
        if (w0 != 0) goto B24;

    B17:
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
    }

    public TimelineClip[] get_Clips()
    {
        return Result();
    }

    public PlayableDirector get_Director()
    {
        return Result();
    }

    public void set_Clips(TimelineClip[] value)
    {
        TailCall(Unresolved);
    }

    public void set_Director(PlayableDirector value)
    {
        TailCall(Unresolved);
    }

}
