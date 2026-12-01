// Sekai.Live.MusicScore
namespace Sekai.Live;

class MusicScore
{
    public MusicScore()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public void AddEventArray(EventBase[] eventArray)
    {
        TailCall(Unresolved);
    }

    public void AddNoteArray(NoteBase[] noteArray)
    {
        TailCall(Unresolved);
    }

    public MusicScoreInfo GenerateNoteMusicScoreInfo(int bar, float barProgress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:

    B3:
        if (x25 == 0) goto B29;
        // cmp x9, w8, sxtw
        if (ArmCondition.GE) goto B13;
        // cmp w26, w8
        if (ArmCondition.EQ) goto B11;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        // cmp w8, w26
        if (ArmCondition.LS) goto B30;
        LiveUtility.GreaterEqual(/* … */);
        if (w0 == 0) goto B3;
        if (x25 == 0) goto B29;

    B11:
        // cmp w23, w8
        if (ArmCondition.HS) goto B30;
        goto B28;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B17:
        if (w8 == 0) goto B23;

    B18:
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B19:
        if (x22 != 0) goto B25;
        goto B29;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B24:
        UnresolvedCall();
        if (x22 == 0) goto B29;

    B25:
        CallIndirect(x8);
        if (x8 == 0) goto B29;
        if (w9 == 0) goto B30;

    B28:
        return Result();

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
    }

    private void GenerateScoreInfo(out MusicScoreInfo scoreInfo, ref int index, ref float time)
    {
        if (x8 == 0) goto B14;
        // cmp w9, w10
        if (ArmCondition.HS) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        // fcmp s0, s1
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x8 == 0) goto B14;
        // cmp w9, w10
        if (ArmCondition.HS) goto B15;
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public int GetCurrentBar(float currentTimeMs)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B19;
        if (x9 == 0) goto B10;
        // cmp w9, #1
        if (ArmCondition.LT) goto B8;

    B6:
        // fcmp s0, s8
        if (ArmCondition.LS) goto B28;
        if (ArmCondition.NE) goto B6;

    B8:
        if (w9 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        // fcmp s0, s1
        return Result();

    B10:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnityEngine.Debug.LogWarning(/* … */);
        return Result();

    B28:
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        if (w8 != 0) goto B26;
        goto B25;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
    }

    public void GetMusicScoreInfoFromTime(float time, out MusicScoreInfo scoreInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B15;
        if (x8 != 0) goto B16;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Debug.LogWarning(/* … */);
        if (x9 == 0) goto B15;

    B16:

    B8:
        if (ArmCondition.MI) goto B12;
        // cmp w12, w8
        if (ArmCondition.HS) goto B14;
        // fcmp s0, s8
        if (ArmCondition.GT) goto B8;
        goto B13;

    B12:

    B13:
        Live.MusicScore.GenerateScoreInfo(/* … */);
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public float GetTimeFromBar(int bar, float barProgress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B20;
        if (x8 != 0) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Debug.LogWarning(/* … */);

    B7:

    B8:
        if (x24 == 0) goto B20;
        // cmp x9, w8, sxtw
        if (ArmCondition.GE) goto B18;
        // cmp w25, w8
        if (ArmCondition.EQ) goto B16;
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        // cmp w8, w25
        if (ArmCondition.LS) goto B21;
        LiveUtility.GreaterEqual(/* … */);
        if (w0 == 0) goto B8;
        if (x24 == 0) goto B20;

    B16:
        // cmp w22, w8
        if (ArmCondition.HS) goto B21;
        goto B19;

    B18:

    B19:
        return Result();

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
    }

    public float GetTimeSignature(int barIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;

    B3:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B4:
        if ((w9 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B21:
        if ((w9 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        // cmp w23, w21
        if (ArmCondition.GE) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if (x8 == 0) goto B20;
        // cmp w23, w9
        if (ArmCondition.HS) goto B19;
        // cmp w10, w19
        if (ArmCondition.GT) goto B18;
        if (x8 != 0) goto B3;
        goto B4;

    B18:
        return Result();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
    }

    public void SetMusicScoreInfo(MusicScoreInfo[] musicScoreInfo)
    {
        TailCall(Unresolved);
    }

    public void Update(float time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Live.MusicScore.GetMusicScoreInfoFromTime);
    }

    public EventBase[] get_EventArray()
    {
        return Result();
    }

    public NoteBase[] get_NoteArray()
    {
        return Result();
    }

    public MusicScoreInfo[] get_musicScoreInfoArray()
    {
        return Result();
    }

    private void set_EventArray(EventBase[] value)
    {
        TailCall(Unresolved);
    }

    private void set_NoteArray(NoteBase[] value)
    {
        TailCall(Unresolved);
    }

    private void set_musicScoreInfoArray(MusicScoreInfo[] value)
    {
        TailCall(Unresolved);
    }

}
