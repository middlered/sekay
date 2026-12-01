// Sekai.Live2D.Live2DVoice
namespace Sekai.Live2D;

class Live2DVoice
{
    static Live2DVoice()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public Live2DVoice()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(System.Object..ctor);
    }

    protected bool LipSync()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        CriWare.CriAtomExOutputAnalyzer.GetRms(/* … */);
        UnresolvedCall();
        // fcmp s0, s2
        if (ArmCondition.MI) goto B6;
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B7;
        // fcmp s0, s1
        // fcmp s0, s2

    B6:

    B7:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        CriWare.CriAtomExPlayback.GetStatus(/* … */);
        // cmp w0, #3
        if (ArmCondition.NE) goto B9;

    B9:
        // cmp w0, #3
        return Result();

    B10:
        UnresolvedCall();
    }

    public void Play(string voiceId, float volume, Action onFinished)
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B7;
        SoundManager.PlayVoice(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        SoundManager.GetPlayback(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        // cmp w8, #0
        return;

    B7:
        UnresolvedCall();
    }

    public void PlayReference(CriAtomExOutputAnalyzer refAnalyzer, Nullable<CriAtomExPlayback> refPlayback, Action onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B6;
        return;

    B6:
        TailCall(CP.SystemUtility.SafeCallback);
    }

    public void Reset(bool isBlend = false)
    {
        return;
    }

    public void SetLipSyncK(float targetValueScale, float powK)
    {
        return;
    }

    public void SetUp(CubismParameter targetParam)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        UnresolvedCall();
        if (x8 == 0) goto B8;
        return;

    B8:
        UnresolvedCall();
    }

    public void SetValue(float value)
    {
        return;
    }

    public void StopVoice()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B8;
        SoundManager.StopVoice(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void UpdateParam()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B29;
        goto B23;

    B9:
        // cmp w8, #3
        if (ArmCondition.EQ) goto B30;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B16;
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        CriWare.CriAtomExPlayback.GetStatus(/* … */);
        // cmp w0, #3
        if (ArmCondition.EQ) goto B18;
        // cmp w0, #2
        if (ArmCondition.NE) goto B19;
        goto B17;

    B16:

    B17:
        Live2D.Live2DVoice.LipSync(/* … */);
        if (w0 == 0) goto B19;

    B18:

    B19:
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B23;
        if (x8 == 0) goto B28;

    B23:
        // fcmp s2, s3
        if (ArmCondition.PL) goto B25;
        goto B26;

    B25:
        // fcmp s2, s3

    B26:
        if (x8 == 0) goto B28;
        return;

    B30:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B29;
        goto B23;

    B28:
        UnresolvedCall();
    }

    public CriAtomExOutputAnalyzer get_CurrentAnalyzer()
    {
        return Result();
    }

    public Live2DVoice.LipSyncStatus get_CurrentLipSuncStatus()
    {
        return Result();
    }

    public Nullable<CriAtomExPlayback> get_CurrentPlayback()
    {
        return Result();
    }

    public Live2DVoice.LipMode get_LipControlMode()
    {
        return Result();
    }

    public Live2DVoice.UseVoiceResourceType get_VoiceResourceType()
    {
        return Result();
    }

    public void set_LipControlMode(Live2DVoice.LipMode value)
    {
        return;
    }

}
