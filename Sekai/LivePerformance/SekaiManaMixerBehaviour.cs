// Sekai.LivePerformance.SekaiManaMixerBehaviour
namespace Sekai.LivePerformance;

class SekaiManaMixerBehaviour
{
    public SekaiManaMixerBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    private void ChangeClipAssetOnPlayMovie(SekaiManaClip clipAsset, int startFrame)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = Core.Streaming.MovieMaterialPlayer.MovieMaterialContainer.IsReady;
        if (w0 == 0) goto B6;
        LivePerformance.SekaiManaMixerBehaviour.SeekStartFrame(/* … */);
        goto B7;

    B6:
        LivePerformance.SekaiManaMixerBehaviour.PrepareClip(/* … */);

    B7:
        if (x20 == 0) goto B9;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    private void ChangePlayingClip(double frameTime, TimelineClip activeClip, SekaiManaClip clipAsset)
    {
        // Generated implementations: 1, 84 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        LivePerformance.SekaiManaMixerBehaviour.SwapMovieMaterial(/* … */);
        if (w0 == 0) goto B4;
        TailCall(Sekai.LivePerformance.SekaiManaMixerBehaviour.OnSwapMovieMaterial);

    B4:
        if (x8 == 0) goto B24;
        if (w8 == 0) goto B9;
        if (x22 == 0) goto B10;

    B7:
        if (x21 != 0) goto B13;
        goto B24;

    B9:
        UnresolvedCall();
        if (x22 != 0) goto B7;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B24;

    B13:
        Core.Streaming.MovieMaterialPlayer.MovieMaterialContainer.Process(/* … */);
        if (x20 == 0) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x21 == 0) goto B24;
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        goto B23;

    B22:

    B23:
        CallIndirect(x8);
        return;

    B24:
        UnresolvedCall();
    }

    private SekaiManaMixerBehaviour.ClipState GetClipState(double frameTime)
    {
        if (x20 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;
        goto B4;

    B3:
        // cmp x21, w8, sxtw
        if (ArmCondition.GE) goto B8;

    B4:
        if (x0 == 0) goto B11;
        // fcmp d0, d8
        if (ArmCondition.PL) goto B3;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d8
        if (ArmCondition.GT) goto B9;
        goto B3;

    B8:
        return Result();

    B9:
        if (x0 == 0) goto B11;
        _ = UnityEngine.Playables.PlayableDirector.state;
        // cmp w0, #1
        return Result();

    B11:
        UnresolvedCall();
    }

    private TimelineClip GetCurrentClip(double frameTime)
    {
        if (x20 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;
        goto B4;

    B8:

    B3:
        // cmp w21, w8
        if (ArmCondition.GE) goto B12;

    B4:
        if (x19 == 0) goto B10;
        // fcmp d0, d8
        if (ArmCondition.PL) goto B3;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d8
        if (ArmCondition.LE) goto B8;
        return Result();

    B12:
        return Result();

    B10:
        UnresolvedCall();
    }

    private string[] GetMovieAssetFilePaths(SekaiManaClip sekaiManaClip)
    {
        if (x1 == 0) goto B6;
        LivePerformance.SekaiManaClip.GetFilePath(/* … */);
        if (x21 == 0) goto B6;
        if (w8 == 0) goto B7;
        UnresolvedCall();
        LivePerformance.SekaiManaClip.GetFilePathSecond(/* … */);
        if (x21 == 0) goto B6;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B7;
        UnresolvedCall();
        return Result();

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    private string[] GetMovieAssetNames(SekaiManaClip sekaiManaClip)
    {
        if (x1 == 0) goto B6;
        if (x0 == 0) goto B6;
        if (w8 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B7;
        UnresolvedCall();
        return Result();

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    private TimelineClip GetNextClip(double frameTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;
        goto B6;

    B5:
        // cmp x22, w8, sxtw
        if (ArmCondition.GE) goto B24;

    B6:
        if (x19 == 0) goto B26;
        // fcmp d0, d8
        if (ArmCondition.PL) goto B5;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d8
        if (ArmCondition.GT) goto B10;
        goto B5;

    B10:
        if (x21 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;
        goto B14;

    B13:
        // cmp x22, x8
        if (ArmCondition.GE) goto B25;

    B14:
        // cmp x19, x25
        if (ArmCondition.EQ) goto B13;
        if (x25 == 0) goto B26;
        // fcmp d0, d1
        if (ArmCondition.GT) goto B13;
        if (x26 == 0) goto B26;
        // cmp w11, w10
        if (ArmCondition.LO) goto B26;
        // cmp x9, x8
        if (ArmCondition.NE) goto B26;
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B22;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B22:
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d8, d0
        if (ArmCondition.LE) goto B13;
        goto B13;

    B24:

    B25:
        return Result();

    B26:
        UnresolvedCall();
    }

    private bool IsDifferentAssetName(SekaiManaClip clipAsset)
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<LivePerformance.SekaiManaMixerBehaviour.<>c__DisplayClass33_0>(/* … */);
        if (x19 == 0) goto B6;
        LivePerformance.SekaiManaMixerBehaviour.GetMovieAssetNames(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B6;
        Core.Streaming.MovieMaterialPlayer.MovieMaterialContainer.Process(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    private bool IsEmptyMovieClip(SekaiManaClip sekaiManaClip)
    {
        if (x1 == 0) goto B4;
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B3;
        TailCall(System.String.IsNullOrEmpty);

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

    private bool IsNoneWeight(Playable playable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x9 == 0) goto B8;

    B5:
        // cmp w22, w8
        if (ArmCondition.GE) goto B9;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x8 != 0) goto B5;
        UnresolvedCall();

    B8:
        goto B10;

    B9:
        // fcmp s8, #0.0

    B10:
        return Result();
    }

    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPause(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B6:
        if (x8 == 0) goto B15;
        if (w8 == 0) goto B11;
        if (x20 == 0) goto B12;

    B9:
        if (x19 == 0) goto B15;

    B10:
        Core.Streaming.MovieMaterialPlayer.MovieMaterialContainer.Process(/* … */);
        return;

    B11:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B10;

    B15:
        UnresolvedCall();
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPlay(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B6:
        if (x8 == 0) goto B15;
        if (w8 == 0) goto B11;
        if (x20 == 0) goto B12;

    B9:
        if (x19 == 0) goto B15;

    B10:
        Core.Streaming.MovieMaterialPlayer.MovieMaterialContainer.Process(/* … */);
        return;

    B11:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B10;

    B15:
        UnresolvedCall();
    }

    public override void OnGraphStart(Playable playable)
    {
        // Generated implementations: 1, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.Playables.PlayableBehaviour.OnGraphStart);
    }

    public override void OnGraphStop(Playable playable)
    {
        // Generated implementations: 2, 64 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.Playables.PlayableBehaviour.OnGraphStop);
    }

    public override void OnPlayableCreate(Playable playable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnityEngine.Playables.PlayableBehaviour.OnPlayableCreate(/* … */);
        return;
    }

    public override void OnPlayableDestroy(Playable playable)
    {
        UnityEngine.Playables.PlayableBehaviour.OnPlayableDestroy(/* … */);
        TailCall(Sekai.LivePerformance.SekaiManaMixerBehaviour.PauseMovie);
    }

    private void OnSwapMovieMaterial(double frameTime, TimelineClip activeClip, SekaiManaClip clipAsset)
    {
        // Generated implementations: 1, 132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        LivePerformance.SekaiManaMixerBehaviour.IsDifferentAssetName(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        if (x8 == 0) goto B34;
        if (w8 == 0) goto B15;
        if (x22 == 0) goto B16;

    B6:
        if (x21 != 0) goto B19;
        goto B34;

    B8:
        if (x21 == 0) goto B34;
        if (x20 == 0) goto B34;
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        if ((w21 & (1UL << 0)) == 0) goto B28;
        // fcmp d0, d1
        if (ArmCondition.LT) goto B40;
        UnresolvedCall();
        goto B40;

    B28:
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        System.Math.Min(/* … */);

    B40:
        // fcmp d0, d1
        TailCall(Sekai.LivePerformance.SekaiManaMixerBehaviour.PlayMovie);

    B15:
        UnresolvedCall();
        if (x22 != 0) goto B6;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B34;

    B19:
        Core.Streaming.MovieMaterialPlayer.MovieMaterialContainer.Process(/* … */);
        if (x20 == 0) goto B34;
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x21 == 0) goto B34;
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);
        return;

    B34:
        UnresolvedCall();
    }

    private bool PauseMovie()
    {
        // Generated implementations: 1, 80 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x8 == 0) goto B15;
        if (w8 == 0) goto B11;
        if (x22 == 0) goto B12;

    B9:
        if (x21 == 0) goto B15;

    B10:
        Core.Streaming.MovieMaterialPlayer.MovieMaterialContainer.Process(/* … */);
        return Result();

    B11:
        UnresolvedCall();
        if (x22 != 0) goto B9;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 != 0) goto B10;

    B15:
        UnresolvedCall();
    }

    private void PauseMovieIfNotPaused()
    {
        // Generated implementations: 1, 84 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (w8 == 0) goto B7;
        if (x20 == 0) goto B8;

    B5:
        if (x19 == 0) goto B11;

    B6:
        TailCall(Sekai.Core.Streaming.MovieMaterialPlayer.MovieMaterialContainer.Process);

    B7:
        UnresolvedCall();
        if (x20 != 0) goto B5;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B6;

    B11:
        UnresolvedCall();
    }

    private bool PlayMovie(SekaiManaClip clipAsset, int startFrame)
    {
        // Generated implementations: 3, 212 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B61:
        UnresolvedCall();
        CallConstructor<LivePerformance.SekaiManaMixerBehaviour.<>c__DisplayClass16_0>(/* … */);
        if (x23 == 0) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B5:

    B6:
        return Result();

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B8:
        if (x8 == 0) goto B60;
        if (x0 == 0) goto B60;
        _ = Core.Streaming.MovieMaterialPlayer.MovieMaterialContainer.CanPlay;
        if (w0 == 0) goto B6;
        if (w9 == 0) goto B64;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;

    B13:
        return Result();

    B64:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B15:
        LivePerformance.SekaiManaMixerBehaviour.PauseMovieIfNotPaused(/* … */);
        if (x8 == 0) goto B60;
        if ((w8 & (1UL << 0)) != 0) goto B65;
        UnresolvedCall();

    B65:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        if ((w9 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        goto B22;

    B21:

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        System.Guid.op_Inequality(/* … */);
        if (w0 == 0) goto B66;

    B25:
        LivePerformance.SekaiManaMixerBehaviour.ChangeClipAssetOnPlayMovie(/* … */);

    B66:
        // cmp w9, #1
        if (ArmCondition.NE) goto B32;
        if (x8 == 0) goto B60;
        if (w8 == 0) goto B37;
        if (x22 == 0) goto B38;

    B30:
        if (x21 != 0) goto B41;
        goto B60;

    B32:
        if (x8 == 0) goto B60;
        if (w8 == 0) goto B54;
        if (x20 == 0) goto B55;

    B35:
        if (x19 != 0) goto B67;
        goto B60;

    B37:
        UnresolvedCall();
        if (x22 != 0) goto B30;

    B38:
        if (w9 != 0) goto B40;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B60;

    B41:
        Core.Streaming.MovieMaterialPlayer.MovieMaterialContainer.Process(/* … */);
        if (x21 == 0) goto B60;
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:
        if (x20 == 0) goto B60;
        if (x9 == 0) goto B49;

    B47:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B51;
        if (ArmCondition.NE) goto B47;

    B49:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B68;
        goto B60;

    B54:
        UnresolvedCall();
        if (x20 != 0) goto B35;

    B55:
        if (w9 != 0) goto B57;
        UnresolvedCall();

    B57:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B60;

    B67:
        Core.Streaming.MovieMaterialPlayer.MovieMaterialContainer.Process(/* … */);
        goto B59;

    B51:
        CallIndirect(x8);
        if (x8 == 0) goto B60;

    B68:
        if (x0 == 0) goto B60;
        Core.Streaming.MovieMaterialPlayer.MovieMaterialContainer.Reset(/* … */);

    B59:
        return Result();

    B60:
        UnresolvedCall();
    }

    private void PlayMovieInPreparingClip(TimelineClip activeClip)
    {
        // Generated implementations: 1, 136 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<LivePerformance.SekaiManaMixerBehaviour.<>c__DisplayClass29_0>(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();
        if (x21 == 0) goto B15;
        if (x8 == 0) goto B9;
        // cmp w12, w10
        if (ArmCondition.HS) goto B11;
        // cmp w12, w10
        if (ArmCondition.LO) goto B12;

    B7:
        // cmp x10, x9
        UnresolvedCall();
        if (x8 != 0) goto B13;
        goto B15;

    B9:
        UnresolvedCall();
        if (x8 != 0) goto B13;
        goto B15;

    B11:
        // cmp x11, x9
        // cmp w12, w10
        if (ArmCondition.HS) goto B7;

    B12:
        UnresolvedCall();
        if (x8 == 0) goto B15;

    B13:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B15;
        Core.Streaming.MovieMaterialPlayer.MovieMaterialContainer.Process(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    private void PreloadNextClipMovie(double frameTime)
    {
        // Generated implementations: 1, 300 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<LivePerformance.SekaiManaMixerBehaviour.<>c__DisplayClass25_0>(/* … */);
        if (x20 == 0) goto B31;
        UnresolvedCall();
        LivePerformance.SekaiManaMixerBehaviour.GetNextClip(/* … */);
        if (x0 == 0) goto B30;
        if (x8 == 0) goto B9;
        // cmp w12, w10
        if (ArmCondition.HS) goto B11;
        // cmp w12, w10
        if (ArmCondition.LO) goto B12;

    B7:
        // cmp x10, x9
        UnresolvedCall();
        if (x8 != 0) goto B13;
        goto B31;

    B9:
        UnresolvedCall();
        if (x8 != 0) goto B13;
        goto B31;

    B11:
        // cmp x11, x9
        // cmp w12, w10
        if (ArmCondition.HS) goto B7;

    B12:
        UnresolvedCall();
        if (x8 == 0) goto B31;

    B13:
        if (x0 == 0) goto B31;
        _ = Core.Streaming.MovieMaterialPlayer.MovieMaterialContainer.IsEmpty;
        if (w0 == 0) goto B30;
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        _ = Core.Streaming.MovieMaterialPlayer.MovieMaterialContainer.IsStop;
        if (w0 == 0) goto B30;
        if (x8 == 0) goto B31;
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B26;
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();
        System.Guid.op_Inequality(/* … */);
        if (w0 == 0) goto B30;

    B26:
        LivePerformance.SekaiManaMixerBehaviour.GetMovieAssetFilePaths(/* … */);
        UnresolvedCall();
        LivePerformance.SekaiManaMixerBehaviour.GetMovieAssetNames(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B31;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x8 == 0) goto B31;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B31;
        Core.Streaming.MovieMaterialPlayer.MovieMaterialContainer.Process(/* … */);

    B30:
        return;

    B31:
        UnresolvedCall();
    }

    private void PrepareClip(SekaiManaClip clipAsset, int startFrame)
    {
        // Generated implementations: 1, 268 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<LivePerformance.SekaiManaMixerBehaviour.<>c__DisplayClass19_0>(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        LivePerformance.SekaiManaMixerBehaviour.GetMovieAssetFilePaths(/* … */);
        UnresolvedCall();
        LivePerformance.SekaiManaMixerBehaviour.GetMovieAssetNames(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        Core.Streaming.MovieMaterialPlayer.MovieMaterialContainer.Process(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B64;
        if (w9 == 0) goto B65;

    B63:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B19;

    B64:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w9 != 0) goto B63;

    B65:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B6:
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x22 == 0) goto B19;
        // cmp w0, #1
        if (ArmCondition.LT) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x8 == 0) goto B17;
        if (x9 == 0) goto B17;

    B13:
        // cmp w22, w8
        if (ArmCondition.GE) goto B16;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x8 != 0) goto B13;

    B15:
        UnresolvedCall();

    B16:
        // fcmp s8, #0.0
        if (ArmCondition.GT) goto B20;

    B17:
        if (x0 == 0) goto B15;
        LivePerformance.SekaiManaTrack.UnbindMovieMaterial(/* … */);

    B19:
        return;

    B20:
        if (x0 == 0) goto B15;
        Core.Streaming.MovieMaterialPlayer.UpdateMaterial(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (x21 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B31;
        goto B27;

    B25:

    B26:
        // cmp x22, w8, sxtw
        if (ArmCondition.GE) goto B31;

    B27:
        if (x20 == 0) goto B15;
        // fcmp d0, d8
        if (ArmCondition.PL) goto B26;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d8
        if (ArmCondition.LE) goto B25;
        goto B32;

    B31:

    B32:
        LivePerformance.SekaiManaMixerBehaviour.GetClipState(/* … */);
        if (w0 == 0) goto B67;
        if (x20 == 0) goto B42;
        if (x8 == 0) goto B36;
        // cmp w12, w11
        if (ArmCondition.HS) goto B38;

    B36:
        goto B39;

    B67:

    B53:
        if (w8 == 0) goto B69;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B68;
        // cmp w8, #1
        if (ArmCondition.NE) goto B70;
        LivePerformance.SekaiManaMixerBehaviour.StateProcessStopped(/* … */);
        goto B70;

    B68:
        LivePerformance.SekaiManaMixerBehaviour.StateProcessSeeking(/* … */);
        goto B70;

    B69:
        LivePerformance.SekaiManaMixerBehaviour.StateProcessPlaying(/* … */);

    B70:
        LivePerformance.SekaiManaMixerBehaviour.UpdateMovieMaterialInEditorMode(/* … */);
        goto B19;

    B38:
        // cmp x10, x9

    B39:
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B71;

    B42:
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        UnityEngine.Debug.LogWarning(/* … */);
        goto B19;

    B71:
        LivePerformance.SekaiManaMixerBehaviour.IsEmptyMovieClip(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B73;
        if ((w8 & (1UL << 0)) != 0) goto B50;
        if (x22 == 0) goto B15;
        LivePerformance.SekaiManaClip.ReleaseMovieMaterial(/* … */);
        goto B19;

    B73:
        if ((w8 & (1UL << 0)) == 0) goto B74;

    B50:

    B74:
        // cmp w8, #1
        if (ArmCondition.NE) goto B53;
        LivePerformance.SekaiManaMixerBehaviour.PreloadNextClipMovie(/* … */);
        goto B53;
    }

    private void ReplaceFirstMovieInfo(SekaiManaClip clipAsset)
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<LivePerformance.SekaiManaMixerBehaviour.<>c__DisplayClass34_0>(/* … */);
        if (x21 == 0) goto B6;
        UnresolvedCall();
        if (x8 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B6;
        TailCall(Sekai.Core.Streaming.MovieMaterialPlayer.MovieMaterialContainer.Process);

    B6:
        UnresolvedCall();
    }

    private void SeekStartFrame(SekaiManaClip clipAsset, int startFrame)
    {
        // Generated implementations: 1, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<LivePerformance.SekaiManaMixerBehaviour.<>c__DisplayClass20_0>(/* … */);
        if (x22 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B6;
        TailCall(Sekai.Core.Streaming.MovieMaterialPlayer.MovieMaterialContainer.Process);

    B6:
        UnresolvedCall();
    }

    public void SetUpManaMaterial(TimelineClip clip)
    {
        // Generated implementations: 1, 116 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<LivePerformance.SekaiManaMixerBehaviour.<>c__DisplayClass30_0>(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();
        if (x21 == 0) goto B18;
        if (x8 == 0) goto B9;
        // cmp w12, w10
        if (ArmCondition.HS) goto B12;
        // cmp w12, w10
        if (ArmCondition.LO) goto B13;

    B7:
        // cmp x10, x9
        UnresolvedCall();
        if (w8 != 0) goto B10;
        goto B14;

    B9:
        UnresolvedCall();
        if (w8 == 0) goto B14;

    B10:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;

    B11:
        return;

    B12:
        // cmp x11, x9
        // cmp w12, w10
        if (ArmCondition.HS) goto B7;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B15:
        if (x8 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B18;
        TailCall(Sekai.Core.Streaming.MovieMaterialPlayer.MovieMaterialContainer.Process);

    B18:
        UnresolvedCall();
    }

    private void StateProcessPlaying(double frameTime, SekaiManaMixerBehaviour.ClipState clipState, TimelineClip activeClip, SekaiManaClip clipAsset)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w22, #1
        if (ArmCondition.NE) goto B10;
        if (x19 == 0) goto B28;
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B10:
        TailCall(Sekai.LivePerformance.SekaiManaMixerBehaviour.PauseMovie);

    B30:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        System.Guid.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B14:
        LivePerformance.SekaiManaMixerBehaviour.PauseMovie(/* … */);
        if (w0 == 0) goto B27;
        LivePerformance.SekaiManaMixerBehaviour.ChangePlayingClip(/* … */);
        goto B27;

    B16:
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        _ = Core.Streaming.MovieMaterialPlayer.MovieMaterialContainer.IsReady;
        if (w0 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B34;
        if ((w8 & (1UL << 0)) == 0) goto B35;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B33;

    B24:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B27;
        LivePerformance.SekaiManaMixerBehaviour.ReplaceFirstMovieInfo(/* … */);

    B27:
        return;

    B34:
        LivePerformance.SekaiManaMixerBehaviour.PlayMovieInPreparingClip(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B24;
        goto B33;

    B28:
        UnresolvedCall();
    }

    private void StateProcessSeeking(double frameTime, SekaiManaMixerBehaviour.ClipState clipState, SekaiManaClip clipAsset)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #1
        if (ArmCondition.EQ) goto B11;
        // cmp w21, #2
        if (ArmCondition.NE) goto B33;
        if (x19 == 0) goto B35;
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B33;
        if ((w9 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B11:

    B12:
        return;

    B38:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        System.Guid.op_Equality(/* … */);
        if (w0 == 0) goto B33;
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        _ = Core.Streaming.MovieMaterialPlayer.MovieMaterialContainer.IsReady;
        if (w0 == 0) goto B12;
        if (x8 == 0) goto B35;
        if (x8 == 0) goto B35;
        if (x8 == 0) goto B35;
        if (w9 == 0) goto B36;
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        CriWare.CriMana.Player.HasRenderedNewFrame(/* … */);
        if (w0 == 0) goto B12;
        if (x8 == 0) goto B35;
        if (x8 == 0) goto B35;
        if (x8 == 0) goto B35;
        if (w9 == 0) goto B36;
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        _ = CriWare.CriMana.Player.movieInfo;
        LivePerformance.SekaiManaClip.ReplaceMovieInfo(/* … */);
        return;

    B33:
        LivePerformance.SekaiManaMixerBehaviour.PauseMovie(/* … */);
        if (w0 == 0) goto B12;
        return;

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
    }

    private void StateProcessStopped(double frameTime, SekaiManaMixerBehaviour.ClipState clipState, TimelineClip activeClip, SekaiManaClip clipAsset)
    {
        // Generated implementations: 2, 192 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B31;
        if (x8 == 0) goto B32;
        if (w8 == 0) goto B8;
        if (x24 == 0) goto B9;

    B6:
        if (x23 != 0) goto B12;
        goto B32;

    B8:
        UnresolvedCall();
        if (x24 != 0) goto B6;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B32;

    B12:
        Core.Streaming.MovieMaterialPlayer.MovieMaterialContainer.Process(/* … */);
        LivePerformance.SekaiManaMixerBehaviour.SwapMovieMaterial(/* … */);
        if (w0 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<LivePerformance.SekaiManaMixerBehaviour.<>c__DisplayClass27_0>(/* … */);
        LivePerformance.SekaiManaMixerBehaviour.GetMovieAssetNames(/* … */);
        if (x23 == 0) goto B32;
        UnresolvedCall();
        if (x8 == 0) goto B32;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B32;
        Core.Streaming.MovieMaterialPlayer.MovieMaterialContainer.Process(/* … */);

    B17:
        if (x21 == 0) goto B32;
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B20;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;

    B20:
        if (x22 == 0) goto B32;
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();

    B34:
        if ((w22 & (1UL << 0)) == 0) goto B26;
        // fcmp d0, d1
        if (ArmCondition.LT) goto B39;
        UnresolvedCall();
        goto B39;

    B26:
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        System.Math.Min(/* … */);

    B39:
        // fcmp d0, d1
        LivePerformance.SekaiManaMixerBehaviour.PlayMovie(/* … */);
        if (w0 == 0) goto B31;
        // cmp w20, #1

    B31:
        return;

    B32:
        UnresolvedCall();
    }

    private bool SwapMovieMaterial()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B3:

    B4:
        return Result();

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B7:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = Core.Streaming.MovieMaterialPlayer.MovieMaterialContainer.IsReady;
        if (w0 == 0) goto B4;
        if (x0 == 0) goto B12;
        Core.Streaming.MovieMaterialPlayer.SwapManaMovieMaterial(/* … */);
        return Result();

    B12:
        UnresolvedCall();
    }

    private void UpdateMovieMaterialInEditorMode()
    {
        // Generated implementations: 1, 260 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        TailCall(Sekai.LivePerformance.SekaiManaMixerBehaviour.<>c__DisplayClass26_0..ctor);
    }

    private static bool get_IsEditMode()
    {
        return Result();
    }

    private IEnumerator seekPlaybackEnumerator()
    {
        // Generated implementations: 7, 696 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<LivePerformance.SekaiManaMixerBehaviour.<seekPlaybackEnumerator>d__42>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

}
