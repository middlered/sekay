// Sekai.Core.Streaming.SoundVolumeDucker
namespace Sekai.Core.Streaming;

class SoundVolumeDucker
{
    public SoundVolumeDucker(Action<float> setVolumeAction)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        _ = ClientConfig.StreamingLive.DuckingThresholdDB;
        _ = ClientConfig.StreamingLive.DuckingReleaseCalcTime;
        _ = ClientConfig.StreamingLive.DuckingStartFadeTime;
        _ = ClientConfig.StreamingLive.DuckingReleaseFadeTime;
        _ = ClientConfig.StreamingLive.DuckingAfterVolume;
        return Result();
    }

    public void AnalyzeVolume()
    {
        UnityEngine.AudioListener.GetOutputData(/* … */);
        if (x21 == 0) goto B10;
        // cmp w8, #0x80
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;
        // cmp w22, #1
        goto B4;

    B3:
        // fcmp s12, #0.0
        // fcmp s0, s1
        // fcmp s1, s0
        if (ArmCondition.EQ) goto B8;

    B4:
        // cmp w23, w8
        if (ArmCondition.HS) goto B9;
        if (w8 != 0) goto B3;
        UnresolvedCall();
        goto B3;

    B7:

    B8:
        UnresolvedCall();
        TailCall(Sekai.Core.Streaming.SoundVolumeDucker.UpdateDucking);

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    private static float ComputeDb(float[] buffer, int offset, int length)
    {
        Core.Streaming.SoundVolumeDucker.ComputeRms(/* … */);
        UnresolvedCall();
        return Result();
    }

    private static float ComputeRms(float[] buffer, int offset, int length)
    {
        if (x0 == 0) goto B10;
        // cmp w8, w9
        // cmp w22, #1
        if (ArmCondition.LT) goto B7;
        goto B4;

    B3:
        // fcmp s12, #0.0
        // fcmp s0, s1
        // fcmp s1, s0
        // cmp w23, w22
        if (ArmCondition.GE) goto B8;

    B4:
        // cmp w19, w8
        if (ArmCondition.HS) goto B9;
        if (w8 != 0) goto B3;
        UnresolvedCall();
        goto B3;

    B7:

    B8:
        return Result();

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B2:
        TailCall(Unresolved);
    }

    private void FadeVolumeTween(float targetVolume, float fadeTime)
    {
        // Generated implementations: 1, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    private void UpdateDucking(float db)
    {
        // fcmp s1, s0
        if (ArmCondition.PL) goto B5;
        if (w8 == 0) goto B9;
        if (w8 == 0) goto B4;

    B4:
        return;

    B5:
        if (w8 == 0) goto B4;
        if (w8 == 0) goto B10;
        _ = UnityEngine.Time.realtimeSinceStartup;
        // fcmp s0, s2
        if (ArmCondition.LE) goto B4;
        Core.Streaming.SoundVolumeDucker.FadeVolumeTween(/* … */);
        return;

    B9:
        Core.Streaming.SoundVolumeDucker.FadeVolumeTween(/* … */);
        return;

    B10:
        _ = UnityEngine.Time.realtimeSinceStartup;
        return;
    }

}
