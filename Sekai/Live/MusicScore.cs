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

    public MusicScore(MusicScoreInfo[] musicScoreInfoArray, EventBase[] eventArray, NoteBase[] noteArray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void AddEventArray(EventBase[] eventArray)
    {
        TailCall(Unresolved);
    }

    public void AddNoteArray(NoteBase[] noteArray)
    {
        TailCall(Unresolved);
    }

    private List<string> CompareMusicScoreInfo(MusicScoreInfo thisInfo, MusicScoreInfo otherInfo, float tolerance, string prefix)
    {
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // fcmp s1, s8
        if (ArmCondition.LE) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B21;
        UnresolvedCall();

    B5:
        // fcmp s1, s8
        if (ArmCondition.LE) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B21;
        UnresolvedCall();

    B8:
        // fcmp s1, s8
        if (ArmCondition.LE) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B21;
        UnresolvedCall();

    B11:
        // fcmp s1, s8
        if (ArmCondition.LE) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B21;
        UnresolvedCall();

    B14:
        // fcmp s1, s8
        if (ArmCondition.LE) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B21;
        UnresolvedCall();

    B17:
        // fcmp s1, s8
        if (ArmCondition.LE) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B21;
        UnresolvedCall();

    B20:
        return Result();

    B21:
        UnresolvedCall();
    }

    public List<string> CompareWith(MusicScore other, float tolerance = 0.001)
    {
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
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B67;
        if (x9 == 0) goto B67;
        if (x9 == 0) goto B67;
        // cmp w11, w10
        if (ArmCondition.NE) goto B13;
        if (x12 == 0) goto B16;

    B8:
        // cmp x22, x9
        if (ArmCondition.GE) goto B17;
        if (x8 == 0) goto B67;
        // cmp x22, x9
        if (ArmCondition.HS) goto B84;
        UnresolvedCall();
        System.String.Format(/* … */);
        Live.MusicScore.CompareMusicScoreInfo(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x8 != 0) goto B8;
        goto B67;

    B13:
        UnresolvedCall();
        if (x8 == 0) goto B67;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B67;
        UnresolvedCall();
        goto B17;

    B16:
        // cmp w11, #1
        if (ArmCondition.GE) goto B83;

    B17:
        if (x8 == 0) goto B67;
        if (x9 == 0) goto B67;
        // cmp w10, w9
        if (ArmCondition.NE) goto B41;
        goto B24;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        System.String.Format(/* … */);
        Live.MusicScore.CompareMusicScoreInfo(/* … */);
        if (x8 == 0) goto B67;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x8 == 0) goto B67;

    B24:
        // cmp w27, w9
        if (ArmCondition.GE) goto B44;
        if (x9 == 0) goto B67;
        // cmp w27, w10
        if (ArmCondition.HS) goto B84;
        if (x23 == 0) goto B67;
        System.Object.GetType(/* … */);
        if (x22 == 0) goto B67;
        System.Object.GetType(/* … */);
        if (w8 == 0) goto B34;
        System.Type.op_Inequality(/* … */);
        if (w0 == 0) goto B35;

    B31:
        UnresolvedCall();
        System.Object.GetType(/* … */);
        System.Object.GetType(/* … */);
        System.String.Format(/* … */);
        if (x8 == 0) goto B67;
        UnresolvedCall();
        if (x8 != 0) goto B24;
        goto B67;

    B34:
        UnresolvedCall();
        System.Type.op_Inequality(/* … */);
        if (w0 != 0) goto B31;

    B35:
        // cmp w8, w9
        if (ArmCondition.EQ) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B67;
        UnresolvedCall();

    B38:
        // fcmp s0, s8
        if (ArmCondition.LE) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 != 0) goto B21;
        goto B67;

    B41:
        UnresolvedCall();
        if (x8 == 0) goto B67;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B67;
        UnresolvedCall();

    B44:
        if (x8 == 0) goto B67;
        if (x9 == 0) goto B67;
        // cmp w10, w9
        if (ArmCondition.NE) goto B68;
        goto B51;

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
        System.String.Format(/* … */);
        Live.MusicScore.CompareMusicScoreInfo(/* … */);
        if (x8 == 0) goto B67;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x8 == 0) goto B67;

    B51:
        // cmp w27, w9
        if (ArmCondition.GE) goto B71;
        if (x9 == 0) goto B67;
        // cmp w27, w10
        if (ArmCondition.HS) goto B84;
        if (x23 == 0) goto B67;
        System.Object.GetType(/* … */);
        if (x22 == 0) goto B67;
        System.Object.GetType(/* … */);
        if (w8 == 0) goto B61;
        System.Type.op_Inequality(/* … */);
        if (w0 == 0) goto B62;

    B58:
        UnresolvedCall();
        System.Object.GetType(/* … */);
        System.Object.GetType(/* … */);
        System.String.Format(/* … */);
        if (x8 == 0) goto B67;
        UnresolvedCall();
        if (x8 != 0) goto B51;
        goto B67;

    B61:
        UnresolvedCall();
        System.Type.op_Inequality(/* … */);
        if (w0 != 0) goto B58;

    B62:
        CallIndirect(x9);
        CallIndirect(x9);
        // cmp w24, w0
        if (ArmCondition.EQ) goto B65;
        UnresolvedCall();
        CallIndirect(x9);
        UnresolvedCall();
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B67;
        UnresolvedCall();

    B65:
        // fcmp s0, s8
        if (ArmCondition.LE) goto B49;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x19 != 0) goto B48;

    B67:
        UnresolvedCall();

    B68:
        UnresolvedCall();
        if (x8 == 0) goto B67;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B67;
        UnresolvedCall();
        goto B72;

    B71:
        if (x8 == 0) goto B67;

    B72:
        UnresolvedCall();
        System.String.Join(/* … */);
        System.String.Format(/* … */);
        if (x8 == 0) goto B80;
        if ((w8 & (1UL << 0)) == 0) goto B81;

    B74:
        if (w8 == 0) goto B82;

    B75:
        if ((w8 & (1UL << 0)) != 0) goto B77;
        UnresolvedCall();

    B77:
        if (w8 != 0) goto B79;
        UnresolvedCall();

    B79:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B80:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B74;

    B81:
        UnresolvedCall();
        if (w8 != 0) goto B75;

    B82:
        UnresolvedCall();
        goto B75;

    B83:
        if (x8 != 0) goto B85;

    B84:
        UnresolvedCall();

    B85:
        UnresolvedCall();
        System.String.Format(/* … */);
        Live.MusicScore.CompareMusicScoreInfo(/* … */);
        UnresolvedCall();
    }

    public static MusicScoreInfo GenerateNoteMusicScoreInfo(int bar, float barProgress, MusicScoreInfo[] musicScoreInfos)
    {
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B31:
        if (x20 == 0) goto B29;

    B32:
        // cmp x9, w8, sxtw
        if (ArmCondition.GE) goto B13;
        // cmp x25, x8
        if (ArmCondition.EQ) goto B37;
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        // cmp x25, x8
        if (ArmCondition.HS) goto B30;
        LiveUtility.GreaterEqual(/* … */);
        if (w0 == 0) goto B32;

    B37:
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
        if ((w8 & (1UL << 0)) == 0) goto B42;

    B39:
        if (x22 == 0) goto B29;

    B40:
        CallIndirect(x8);
        if (w8 == 0) goto B30;

    B28:
        return Result();

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B39;

    B42:
        UnresolvedCall();
        if (x22 != 0) goto B40;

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

    public void InjectSkillFeverForCreatorScore(int musicId)
    {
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

    B2:
        // cmp w20, #1
        if (ArmCondition.LT) goto B52;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (w9 != 0) goto B54;
        UnresolvedCall();

    B54:
        AssetBundleNames.GetLiveMusicScoreName(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B56:
        if (w8 == 0) goto B60;
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x0 == 0) goto B61;

    B58:
        _ = UnityEngine.TextAsset.text;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B10;

    B60:
        UnresolvedCall();
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x0 != 0) goto B58;

    B61:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B6:
        UnresolvedCall();
        CallConstructor<SUS.Converter>(/* … */);
        if (x21 == 0) goto B75;
        SUS.Converter.Convert(/* … */);
        if (x0 == 0) goto B10;
        if (x9 != 0) goto B66;
        goto B70;

    B10:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B12:
        if (w8 == 0) goto B34;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        CP.LogUtility.LogError(/* … */);
        Live.MusicScoreFactory.Create(/* … */);
        if (x0 == 0) goto B52;
        if (x9 == 0) goto B70;

    B66:
        // cmp w10, #1
        if (ArmCondition.LT) goto B70;

    B68:
        if (x11 == 0) goto B75;
        if (ArmCondition.NE) goto B68;

    B70:
        if (w8 == 0) goto B72;
        if (w9 != 0) goto B74;
        goto B73;

    B72:
        if (w9 != 0) goto B74;

    B73:
        UnresolvedCall();

    B74:
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.BuildCreatorScoreSkillFeverEvents(/* … */);
        if (x0 == 0) goto B52;
        if (x8 == 0) goto B52;
        UnresolvedCall();

    B52:
        return;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B75:
        UnresolvedCall();
    }

    public void ResetEvent()
    {
        if (x9 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;

    B16:
        if (x10 == 0) goto B6;
        if (ArmCondition.NE) goto B16;

    B18:
        return;

    B6:
        UnresolvedCall();
    }

    public void ResetNote()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B26;

    B4:
        // cmp w21, w9
        if (ArmCondition.GE) goto B25;
        if (x20 == 0) goto B26;
        CallIndirect(x9);
        if (x0 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B12:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        goto B8;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        if (x8 != 0) goto B4;
        goto B26;

    B19:
        UnresolvedCall();
        goto B27;
        goto B22;
        goto B22;

    B22:
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();

    B25:
        return;

    B26:
        UnresolvedCall();

    B27:

    B28:
        UnresolvedCall();
        UnresolvedCall();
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

    public Nullable<float> get_FilterBeforeTimeSec()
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

    public void set_FilterBeforeTimeSec(Nullable<float> value)
    {
        return;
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
