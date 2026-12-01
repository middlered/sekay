// Sekai.Streaming.ReceiveSoundAccepter.PlayInfo
namespace Sekai.Streaming;

class ReceiveSoundAccepter.PlayInfo
{
    public PlayInfo(ReceiveSoundAccepter owner, SoundData sound, float volume = 1)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        UnityEngine.AudioSource.set_volume(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x20 == 0) goto B10;
        UnityEngine.AudioClip.Create(/* … */);
        if (x21 == 0) goto B10;
        UnityEngine.AudioSource.set_clip(/* … */);
        UnresolvedCall();
        CallConstructor<CP.ExpandableFloatBuffer>(/* … */);
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

    private int CalcLengthSamples(SoundData sound)
    {
        if (x1 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool CheckEndTime(double dspTime)
    {
        // fcmp d0, d1
        return Result();
    }

    private AudioClip CreateClip(SoundData sound)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        TailCall(UnityEngine.AudioClip.Create);

    B4:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B5:
        if (x0 == 0) goto B10;
        UnityEngine.AudioSource.Stop(/* … */);
        if (w8 == 0) goto B11;

    B7:
        TailCall(UnityEngine.Object.Destroy);

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B9:
        return;

    B10:
        if (w8 != 0) goto B7;

    B11:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B12:
        UnresolvedCall();
    }

    public void SetSchedule(double startTime, double endTime)
    {
        if (x0 == 0) goto B3;
        UnityEngine.AudioSource.PlayScheduled(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.AudioSource.SetScheduledEndTime);

    B3:
        UnresolvedCall();
    }

    public void SetSound(SoundData sound, double startTime, double endTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = UnityEngine.AudioSource.clip;
        if (x0 == 0) goto B18;
        _ = UnityEngine.AudioClip.samples;
        // cmp w21, w0
        if (ArmCondition.LE) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.AudioClip.Create(/* … */);
        if (x21 == 0) goto B18;
        UnityEngine.AudioSource.set_clip(/* … */);

    B10:
        if (x0 == 0) goto B18;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.Rewind(/* … */);
        _ = Streaming.SoundData.SamplingDatas;
        if (x21 == 0) goto B18;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.CopyFrom(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.AudioSource.clip;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        UnityEngine.AudioClip.SetData(/* … */);
        if (x0 == 0) goto B18;
        UnityEngine.AudioSource.PlayScheduled(/* … */);
        if (x0 == 0) goto B18;
        TailCall(UnityEngine.AudioSource.SetScheduledEndTime);

    B18:
        UnresolvedCall();
    }

    public void Stop()
    {
        if (x0 == 0) goto B2;
        UnityEngine.AudioSource.Stop(/* … */);

    B2:
        return;
    }

    public bool get_IsPlaying()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.AudioSource.get_isPlaying);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

}
