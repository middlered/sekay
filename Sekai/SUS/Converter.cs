// Sekai.SUS.Converter
namespace Sekai.SUS;

class Converter
{
    static Converter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Text.RegularExpressions.Regex>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Text.RegularExpressions.Regex>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Text.RegularExpressions.Regex>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Text.RegularExpressions.Regex>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Text.RegularExpressions.Regex>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Text.RegularExpressions.Regex>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Text.RegularExpressions.Regex>(/* … */);
        TailCall(Unresolved);
    }

    public Converter()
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    private static void AddComboNote(NoteInfo noteInfo, NoteBase note, bool isNeedCombo, LongNote longNote, int longNoteComboBeat, LiveBundleBuildData liveBundleBuildData, MusicScoreInfo[] musicScoreInfoArray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w25 == 0) goto B14;
        if (x22 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        // fcmp s0, s1
        if (x24 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        // fcmp s0, s1
        // cmp w26, w27
        if (ArmCondition.LE) goto B15;

    B14:
        return;

    B15:
        if (x23 == 0) goto B21;
        goto B18;

    B17:
        LiveUtility.GetLaneOffset(/* … */);
        UnresolvedCall();
        CallConstructor<Live.LongHoldCombo>(/* … */);
        Live.LongNote.AddHoldCombo(/* … */);
        // cmp w26, w27
        if (ArmCondition.GT) goto B14;

    B18:
        Live.MusicScore.GenerateNoteMusicScoreInfo(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();
        goto B17;

    B20:
        UnresolvedCall();

    B21:
        Live.MusicScore.GenerateNoteMusicScoreInfo(/* … */);
        UnresolvedCall();
    }

    private void AddEventInfo(int bar, float barProgress, EventType eventType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B6:
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        return;

    B9:
        UnresolvedCall();
    }

    private void AddGuideInfo(int bar, float barProgress, int lane, int width, NoteCategory category, float speedRatio, NoteType type = (NoteType)0, NoteDirection direction = (NoteDirection)0, NoteLineType lineType = (NoteLineType)0, int longNo = -1)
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

    B2:
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B93;
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B92;
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B77;
        // cmp w8, #1
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B77;
        if (w8 == 0) goto B18;
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B77;

    B18:
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B77;
        if (w8 == 0) goto B26;
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B77;

    B26:
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B77;
        if (w8 == 0) goto B103;
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B77;
        // cmp w8, #2
        if (ArmCondition.LS) goto B37;
        goto B47;

    B92:

    B93:
        // cmp w8, #2
        if (ArmCondition.HI) goto B47;

    B37:
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x27 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B41:
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B47;
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x27 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B47:
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B76;
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B76;
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B77;
        if (w19 == 0) goto B110;
        // cmp w19, #1
        if (ArmCondition.NE) goto B105;
        // cmp w8, #4
        if (ArmCondition.NE) goto B105;
        goto B109;

    B103:
        // cmp w8, #2
        if (ArmCondition.LS) goto B37;
        goto B47;

    B105:
        // cmp w19, #3
        if (ArmCondition.NE) goto B108;
        // cmp w8, #4
        if (ArmCondition.NE) goto B108;
        goto B109;

    B108:
        // cmp w8, #5
        // ccmp w19, #1, #0, eq

    B109:

    B110:
        if (w22 == 0) goto B112;

    B112:
        if (w21 == 0) goto B114;

    B114:
        if (w28 == 0) goto B116;

    B116:
        System.Single.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B118;

    B118:
        // cmn w8, #1
        if (ArmCondition.EQ) goto B76;

    B76:
        return;

    B77:
        UnresolvedCall();
    }

    private void AddNormalNoteInfo(int bar, float barProgress, int lane, int width, NoteCategory category, float speedRatio, NoteType type = (NoteType)0, NoteDirection direction = (NoteDirection)0, NoteLineType lineType = (NoteLineType)0, int longNo = -1)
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

    B2:
        if (x0 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x27 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B6:
        if (x0 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B16;
        if (x0 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B35;
        if (w22 == 0) goto B52;
        // cmp w22, #1
        if (ArmCondition.NE) goto B47;
        // cmp w8, #4
        if (ArmCondition.NE) goto B47;
        goto B51;

    B16:
        if (x0 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        // cmp w22, #0xe
        if (x26 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B34;

    B47:
        // cmp w22, #3
        if (ArmCondition.NE) goto B50;
        // cmp w8, #4
        if (ArmCondition.NE) goto B50;
        goto B51;

    B50:
        // cmp w8, #5
        // ccmp w22, #1, #0, eq

    B51:

    B52:
        if (w21 == 0) goto B54;

    B54:
        if (w20 == 0) goto B56;

    B56:
        if (w19 == 0) goto B58;

    B58:
        System.Single.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B60;

    B60:
        // cmn w28, #1
        if (ArmCondition.EQ) goto B34;

    B34:
        return;

    B35:
        UnresolvedCall();
    }

    private void AddNoteInfo(int bar, float barProgress, int lane, int width, NoteCategory category, float speedRatio, NoteType type = (NoteType)0, NoteDirection direction = (NoteDirection)0, NoteLineType lineType = (NoteLineType)0, int longNo = -1)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmn w24, #1
        if (ArmCondition.EQ) goto B8;
        if ((w25 & (1UL << 31)) != 0) goto B15;
        // cmp w8, #0xd
        if (ArmCondition.GE) goto B22;
        // cmp w8, #3
        if (ArmCondition.LO) goto B7;
        SUS.Converter.AddNormalNoteInfo(/* … */);

    B7:
        TailCall(Sekai.SUS.Converter.AddGuideInfo);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B30;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B32;

    B11:
        if (w8 == 0) goto B31;
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        goto B29;

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B30;
        if (x0 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B32;

    B18:
        if (w8 == 0) goto B31;
        UnresolvedCall();
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        goto B29;

    B22:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B30;
        if (x0 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B32;

    B25:
        if (w8 == 0) goto B31;
        UnresolvedCall();
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:

    B29:
        CP.LogUtility.LogError(/* … */);
        return;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void CalcTime(List<MusicScoreInfo> scoreInfoList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w8, #2
        if (ArmCondition.LT) goto B7;

    B6:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B6;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public MusicScore Convert(string musicScoreData, bool isNeedCombo = true, Nullable<bool> overrideMirror)
    {
        if ((w8 & (1UL << 0)) == 0) goto B24;
        if (w8 == 0) goto B25;

    B13:
        if (w8 == 0) goto B26;

    B14:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B27;

    B15:
        if (w8 == 0) goto B31;

    B16:
        UnresolvedCall();
        if (x8 == 0) goto B34;
        if (w8 == 0) goto B37;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B32;
        if ((w9 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B39;
        goto B40;

    B24:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B26:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B15;

    B27:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B31:
        UnresolvedCall();
        goto B16;

    B32:
        if (x23 == 0) goto B10;
        goto B41;

    B34:
        LiveSettingData.LoadFromStorage(/* … */);
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B37:
        UnresolvedCall();
        goto B18;

    B38:
        if ((w9 & (1UL << 0)) != 0) goto B40;

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B10;

    B41:
        UnresolvedCall();
        CallConstructor<Live.MusicScore>(/* … */);
        UnresolvedCall();
        SUS.Converter.Load(/* … */);
        SUS.Converter.ConvertMusicEventList(/* … */);
        SUS.Converter.ConvertMusicScoreNoteList(/* … */);
        SUS.Converter.ResettingNote(/* … */);
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x20 == 0) goto B10;
        Live.MusicScore.AddNoteArray(/* … */);
        SUS.Converter.ConvertEventList(/* … */);
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x19 == 0) goto B10;
        Live.MusicScore.AddEventArray(/* … */);
        return Result();

    B10:
        UnresolvedCall();
    }

    private void ConvertConnectionNote(ref int id, ref NoteInfo noteInfo, ref MusicScoreInfo info, ref int laneStart, ref int laneEnd, ref NoteCategory category)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B13;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B18;
        goto B23;

    B13:
        if (x8 == 0) goto B18;

    B23:
        if (x8 == 0) goto B18;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        LiveUtility.GetLaneOffset(/* … */);
        if (x8 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<Live.ConnectionNote>(/* … */);
        if (x8 == 0) goto B18;
        if (x25 == 0) goto B18;
        CallIndirect(x9);
        SUS.Converter.LongConnectionCheck(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    private void ConvertEventList()
    {
        // Generated implementations: 2, 144 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B236;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B236:
        if (x20 == 0) goto B331;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x0 == 0) goto B331;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B331;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B239:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B322;
        if ((w9 & (1UL << 0)) != 0) goto B214;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B47;
        goto B241;

    B214:
        if ((w9 & (1UL << 0)) != 0) goto B241;

    B47:
        UnresolvedCall();

    B241:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B179;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B332;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B243:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B320;
        if ((w9 & (1UL << 0)) != 0) goto B247;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B248;
        goto B249;

    B247:
        if ((w9 & (1UL << 0)) != 0) goto B249;

    B248:
        UnresolvedCall();

    B249:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B99;
        if (x8 == 0) goto B100;
        Live.MusicScore.GenerateNoteMusicScoreInfo(/* … */);
        if (w8 == 0) goto B272;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B60;
        // cmp w8, #2
        if (ArmCondition.NE) goto B243;
        if (x8 == 0) goto B243;
        UnresolvedCall();
        CallConstructor<Live.FeverStartEvent>(/* … */);
        if (x20 == 0) goto B103;
        if (x8 == 0) goto B102;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B300;
        goto B257;

    B256:
        if (x0 == 0) goto B300;

    B257:
        // cmp w22, w8
        if (ArmCondition.GE) goto B273;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B302;
        if (x23 == 0) goto B301;
        // cmp w8, #1
        if (x21 == 0) goto B267;
        if (ArmCondition.LT) goto B256;
        goto B264;

    B263:
        // cmp w24, w8
        if (ArmCondition.GE) goto B256;

    B264:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B186;
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) == 0) goto B263;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        goto B263;

    B267:
        if (ArmCondition.LT) goto B256;

    B269:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B186;
        CallIndirect(x9);
        if (w0 != 0) goto B299;
        // cmp w24, w8
        if (ArmCondition.LT) goto B269;
        goto B256;

    B60:
        UnresolvedCall();
        CallConstructor<Live.FeverBeginEvent>(/* … */);
        UnresolvedCall();
        goto B243;

    B272:
        UnresolvedCall();
        CallConstructor<Live.SkillEvent>(/* … */);
        if (x20 == 0) goto B101;
        UnresolvedCall();
        goto B243;

    B273:
        if (w8 == 0) goto B276;
        if (x22 != 0) goto B279;
        goto B64;

    B276:
        UnresolvedCall();
        if (x22 != 0) goto B279;

    B64:
        if (w9 != 0) goto B278;
        UnresolvedCall();

    B278:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B279:
        if (x21 == 0) goto B105;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        if (x0 == 0) goto B104;
        // cmp w25, #1
        if (ArmCondition.LT) goto B84;
        goto B284;

    B283:
        // cmp w25, w23
        if (ArmCondition.EQ) goto B169;

    B284:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B303;
        // fcmp s0, s9
        if (ArmCondition.PL) goto B283;
        CallIndirect(x9);
        goto B283;

    B169:
        if (x0 != 0) goto B287;
        goto B109;

    B84:

    B287:
        Live.FeverBeginEvent.Setup(/* … */);
        if (w8 != 0) goto B289;
        UnresolvedCall();

    B289:
        System.Math.Max(/* … */);
        if (ArmCondition.LT) goto B88;

    B291:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B98;
        // fcmp s0, s8
        if (ArmCondition.GE) goto B295;
        // cmp w25, w24
        if (ArmCondition.NE) goto B291;
        goto B88;

    B295:
        // cmp w23, w25
        if (ArmCondition.GE) goto B297;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B298;

    B297:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);

    B298:
        // cmp x8, #0

    B88:
        UnresolvedCall();
        CallConstructor<Live.FeverEndEvent>(/* … */);
        if (x0 == 0) goto B108;
        UnresolvedCall();
        if (x0 == 0) goto B107;
        UnresolvedCall();
        if (x0 == 0) goto B106;
        UnresolvedCall();
        UnresolvedCall();
        goto B243;

    B186:
        UnresolvedCall();
        goto B333;

    B299:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        goto B333;

    B300:
        UnresolvedCall();
        goto B333;

    B301:
        UnresolvedCall();
        goto B333;

    B302:
        UnresolvedCall();
        goto B333;

    B303:
        UnresolvedCall();
        goto B333;

    B98:
        UnresolvedCall();
        goto B333;

    B99:
        UnresolvedCall();
        goto B333;

    B100:
        UnresolvedCall();
        goto B333;

    B101:
        UnresolvedCall();
        goto B333;

    B102:
        UnresolvedCall();
        goto B333;

    B103:
        UnresolvedCall();
        goto B333;

    B104:
        UnresolvedCall();
        goto B333;

    B105:
        UnresolvedCall();
        goto B333;

    B106:
        UnresolvedCall();
        goto B333;

    B107:
        UnresolvedCall();
        goto B333;

    B108:
        UnresolvedCall();
        goto B333;

    B109:
        UnresolvedCall();
        goto B333;
        goto B318;
        goto B318;
        goto B318;
        goto B318;
        goto B318;
        goto B318;
        goto B318;
        goto B318;
        goto B318;
        goto B318;
        goto B318;
        goto B318;
        goto B318;
        goto B318;
        goto B318;
        goto B318;
        goto B318;
        goto B318;
        goto B318;
        goto B318;
        goto B318;
        goto B318;
        goto B318;
        goto B318;
        goto B318;
        goto B318;
        goto B318;
        goto B318;
        goto B318;
        goto B318;
        goto B318;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B319;
        goto B334;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B319;
        goto B334;
        goto B318;
        goto B318;
        goto B318;
        goto B318;
        goto B318;
        goto B318;
        goto B318;
        goto B318;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B319;
        goto B334;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B319;
        goto B334;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B319;
        goto B334;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B319;
        goto B334;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B319;
        goto B334;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B319;
        goto B334;

    B318:
        // cmp w20, #1
        if (ArmCondition.NE) goto B334;

    B319:
        UnresolvedCall();
        UnresolvedCall();

    B320:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 == 0) goto B239;
        UnresolvedCall();
        goto B333;

    B322:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B185;

    B323:
        // cmp w21, #0x1c
        if (ArmCondition.EQ) goto B325;
        if (w21 != 0) goto B328;

    B325:
        if (w8 == 0) goto B329;
        if (x20 == 0) goto B174;

    B326:
        if (x19 == 0) goto B331;

    B327:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);

    B328:
        return;

    B329:
        UnresolvedCall();
        if (x20 != 0) goto B326;

    B174:
        if (w9 != 0) goto B330;
        UnresolvedCall();

    B330:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B327;

    B331:
        UnresolvedCall();

    B179:
        UnresolvedCall();
        goto B333;

    B332:
        UnresolvedCall();

    B333:

    B334:
        UnresolvedCall();
        // cmp w20, #1
        if (ArmCondition.NE) goto B336;

    B335:
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B323;

    B185:
        UnresolvedCall();

    B336:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B337;
        goto B337;
        goto B337;
        goto B337;
        goto B337;
        goto B337;
        goto B337;

    B337:
        // cmp w20, #1
        if (ArmCondition.EQ) goto B335;
        goto B336;
    }

    private void ConvertFlickNote(ref int id, ref NoteInfo noteInfo, ref MusicScoreInfo info, ref int laneStart, ref int laneEnd, ref NoteCategory category, bool isNeedCombo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        if ((w9 & (1UL << 0)) == 0) goto B5;
        if (x8 == 0) goto B12;
        // cmp w9, #1
        // cmp w9, #2
        goto B16;

    B5:
        if (x8 == 0) goto B12;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        LiveUtility.GetLaneOffset(/* … */);
        if (x8 == 0) goto B12;
        LiveUtility.ScreenDpiToInch(/* … */);
        UnresolvedCall();
        CallConstructor<Live.FlickNote>(/* … */);
        SUS.Converter.LongJoinCheck(/* … */);
        if (x28 == 0) goto B12;
        if (x8 != 0) goto B20;
        if (x0 == 0) goto B12;
        UnresolvedCall();

    B20:
        return;

    B12:
        UnresolvedCall();
    }

    private void ConvertFrictionFlickNote(ref int id, ref NoteInfo noteInfo, ref MusicScoreInfo info, ref int laneStart, ref int laneEnd, ref NoteCategory category, bool isNeedCombo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        if ((w9 & (1UL << 0)) == 0) goto B5;
        if (x8 == 0) goto B12;
        // cmp w9, #1
        // cmp w9, #2
        goto B16;

    B5:
        if (x8 == 0) goto B12;

    B16:
        if (x9 == 0) goto B12;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        LiveUtility.ScreenDpiToInch(/* … */);
        LiveUtility.GetLaneOffset(/* … */);
        UnresolvedCall();
        CallConstructor<Live.FrictionFlickNote>(/* … */);
        SUS.Converter.LongJoinCheck(/* … */);
        if (x22 == 0) goto B12;
        if (x8 != 0) goto B20;
        if (x0 == 0) goto B12;
        UnresolvedCall();

    B20:
        return;

    B12:
        UnresolvedCall();
    }

    private void ConvertFrictionHideLongNote(ref int id, ref NoteInfo noteInfo, ref MusicScoreInfo info, ref int laneStart, ref int laneEnd, ref NoteCategory category, bool isNeedCombo)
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

    B2:
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<Live.FrictionHideLongNote>(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B25;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B20;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnityEngine.Debug.LogError(/* … */);

    B25:
        SUS.Converter.LongJoinCheck(/* … */);
        if (x9 == 0) goto B20;
        if (x0 == 0) goto B20;
        if (x22 == 0) goto B17;
        // cmp w13, w12
        if (ArmCondition.HS) goto B19;

    B17:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B20;

    B18:
        UnresolvedCall();
        return;

    B19:
        // cmp x11, x10
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 != 0) goto B18;

    B20:
        UnresolvedCall();
    }

    private void ConvertFrictionHideNote(ref int id, ref NoteInfo noteInfo, ref MusicScoreInfo info, ref int laneStart, ref int laneEnd, ref NoteCategory category, bool isNeedCombo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<Live.FrictionHideNote>(/* … */);
        SUS.Converter.LongJoinCheck(/* … */);
        if (x22 == 0) goto B8;
        if (x8 != 0) goto B7;
        if (x0 == 0) goto B8;
        UnresolvedCall();

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void ConvertFrictionLongNote(ref int id, ref NoteInfo noteInfo, ref MusicScoreInfo info, ref int laneStart, ref int laneEnd, ref NoteCategory category, bool isNeedCombo)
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

    B2:
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<Live.FrictionLongNote>(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B25;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B20;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnityEngine.Debug.LogError(/* … */);

    B25:
        SUS.Converter.LongJoinCheck(/* … */);
        if (x9 == 0) goto B20;
        if (x0 == 0) goto B20;
        if (x22 == 0) goto B17;
        // cmp w13, w12
        if (ArmCondition.HS) goto B19;

    B17:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B20;

    B18:
        UnresolvedCall();
        return;

    B19:
        // cmp x11, x10
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 != 0) goto B18;

    B20:
        UnresolvedCall();
    }

    private void ConvertFrictionNote(ref int id, ref NoteInfo noteInfo, ref MusicScoreInfo info, ref int laneStart, ref int laneEnd, ref NoteCategory category, bool isNeedCombo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<Live.FrictionNote>(/* … */);
        SUS.Converter.LongJoinCheck(/* … */);
        if (x22 == 0) goto B8;
        if (x8 != 0) goto B7;
        if (x0 == 0) goto B8;
        UnresolvedCall();

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void ConvertGuideEndNote(ref int id, ref NoteInfo noteInfo, ref MusicScoreInfo info, ref int laneStart, ref int laneEnd, ref NoteCategory category)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<Live.GuideEndNote>(/* … */);
        SUS.Converter.GuideJoinCheck(/* … */);
        if (x21 == 0) goto B8;
        if (x8 != 0) goto B7;
        if (x0 == 0) goto B8;
        UnresolvedCall();

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void ConvertGuideHiddenNote(ref int id, ref NoteInfo noteInfo, ref MusicScoreInfo info, ref int laneStart, ref int laneEnd, ref NoteCategory category)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B13;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x9 == 0) goto B18;
        if (x8 != 0) goto B15;
        goto B18;

    B13:
        if (x8 == 0) goto B18;

    B15:
        UnresolvedCall();
        CallConstructor<Live.GuideHiddenConnectionNote>(/* … */);
        if (x8 == 0) goto B18;
        if (x21 == 0) goto B18;
        CallIndirect(x9);
        SUS.Converter.GuideConnectionCheck(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    private void ConvertGuideNote(ref int id, ref NoteInfo noteInfo, ref MusicScoreInfo info, ref int laneStart, ref int laneEnd, ref NoteCategory category)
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

    B2:
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<Live.GuideNote>(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B13;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B20;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnityEngine.Debug.LogError(/* … */);

    B13:
        SUS.Converter.GuideJoinCheck(/* … */);
        if (x9 == 0) goto B20;
        if (x0 == 0) goto B20;
        if (x21 == 0) goto B17;
        // cmp w13, w12
        if (ArmCondition.HS) goto B19;

    B17:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B20;

    B18:
        UnresolvedCall();
        return;

    B19:
        // cmp x11, x10
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 != 0) goto B18;

    B20:
        UnresolvedCall();
    }

    private void ConvertHiddenNote(ref int id, ref NoteInfo noteInfo, ref MusicScoreInfo info, ref int laneStart, ref int laneEnd, ref NoteCategory category)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B13;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B18;
        goto B23;

    B13:
        if (x8 == 0) goto B18;

    B23:
        if (x8 == 0) goto B18;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        LiveUtility.GetLaneOffset(/* … */);
        if (x8 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<Live.HiddenConnectionNote>(/* … */);
        if (x8 == 0) goto B18;
        if (x25 == 0) goto B18;
        CallIndirect(x9);
        SUS.Converter.LongConnectionCheck(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    private void ConvertLongNote(ref int id, ref NoteInfo noteInfo, ref MusicScoreInfo info, ref int laneStart, ref int laneEnd, ref NoteCategory category, bool isNeedCombo)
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

    B2:
        if (x8 == 0) goto B20;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        LiveUtility.GetLaneOffset(/* … */);
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<Live.LongNote>(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B30;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B30;
        if (x8 == 0) goto B20;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnityEngine.Debug.LogError(/* … */);

    B30:
        SUS.Converter.LongJoinCheck(/* … */);
        if (x9 == 0) goto B20;
        if (x0 == 0) goto B20;
        if (x22 == 0) goto B17;
        // cmp w13, w12
        if (ArmCondition.HS) goto B19;

    B17:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B20;

    B18:
        UnresolvedCall();
        return;

    B19:
        // cmp x11, x10
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 != 0) goto B18;

    B20:
        UnresolvedCall();
    }

    private void ConvertMusicEventList()
    {
        // Generated implementations: 5, 532 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B193;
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

    B193:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x25 == 0) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B197;
        if (x23 == 0) goto B162;

    B196:
        if (x0 != 0) goto B199;
        goto B54;

    B197:
        UnresolvedCall();
        if (x23 != 0) goto B196;

    B162:
        if (w9 != 0) goto B198;
        UnresolvedCall();

    B198:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B54;

    B199:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B202;
        if (x25 == 0) goto B203;

    B201:
        if (x24 != 0) goto B206;
        goto B54;

    B202:
        UnresolvedCall();
        if (x25 != 0) goto B201;

    B203:
        if (w9 != 0) goto B205;
        UnresolvedCall();

    B205:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x24 == 0) goto B54;

    B206:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B210;
        if (x25 == 0) goto B211;

    B208:
        if (x24 != 0) goto B214;
        goto B54;

    B210:
        UnresolvedCall();
        if (x25 != 0) goto B208;

    B211:
        if (w9 != 0) goto B213;
        UnresolvedCall();

    B213:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x24 == 0) goto B54;

    B214:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B218;
        if (x26 == 0) goto B26;

    B216:
        if (x25 != 0) goto B220;
        goto B54;

    B218:
        UnresolvedCall();
        if (x26 != 0) goto B216;

    B26:
        if (w9 != 0) goto B219;
        UnresolvedCall();

    B219:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x25 == 0) goto B54;

    B220:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        if (x0 == 0) goto B54;
        if (x21 == 0) goto B63;

    B51:
        // cmp w26, w8
        if (ArmCondition.GE) goto B70;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B54;
        UnresolvedCall();
        CallConstructor<Live.TimeSignatureEventData>(/* … */);
        UnresolvedCall();
        if (x0 != 0) goto B51;

    B54:
        UnresolvedCall();

    B70:
        // cmp w8, #0
        if (ArmCondition.LE) goto B226;
        if (x21 == 0) goto B190;

    B173:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B54;
        UnresolvedCall();
        CallConstructor<Live.HighSpeedEventData>(/* … */);
        UnresolvedCall();
        // cmp w23, w8
        if (ArmCondition.LT) goto B173;

    B226:
        // cmp w8, #0
        if (ArmCondition.LE) goto B231;
        if (x21 == 0) goto B152;

    B229:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B54;
        UnresolvedCall();
        CallConstructor<Live.VolumeEventData>(/* … */);
        UnresolvedCall();
        // cmp w23, w8
        if (ArmCondition.LT) goto B229;

    B231:
        // cmp w8, #0
        if (ArmCondition.LE) goto B238;
        if (x21 == 0) goto B241;

    B234:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B54;
        UnresolvedCall();
        CallConstructor<Live.BpmEventData>(/* … */);
        UnresolvedCall();
        // cmp w23, w8
        if (ArmCondition.LT) goto B234;
        goto B238;

    B63:
        // cmp w8, #1
        if (ArmCondition.GE) goto B154;
        // cmp w8, #0
        if (ArmCondition.GT) goto B190;
        // cmp w8, #0
        if (ArmCondition.GT) goto B152;
        // cmp w8, #0
        if (ArmCondition.GT) goto B241;

    B238:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B54;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        SUS.Converter.ConvertMusicInfo(/* … */);
        if (x0 == 0) goto B54;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x19 == 0) goto B54;
        Live.MusicScore.SetMusicScoreInfo(/* … */);
        return;

    B190:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B54;
        UnresolvedCall();
        CallConstructor<Live.HighSpeedEventData>(/* … */);
        UnresolvedCall();

    B152:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B54;
        UnresolvedCall();
        CallConstructor<Live.VolumeEventData>(/* … */);
        UnresolvedCall();

    B241:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B54;
        UnresolvedCall();
        CallConstructor<Live.BpmEventData>(/* … */);
        UnresolvedCall();

    B154:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B54;
        UnresolvedCall();
        CallConstructor<Live.TimeSignatureEventData>(/* … */);
        UnresolvedCall();
    }

    private List<MusicScoreInfo> ConvertMusicInfo(MusicBaseEventData[] array, MusicScoreInfo scoreInfo)
    {
        // Generated implementations: 1, 60 bytes total.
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

    B2:
        if (x20 == 0) goto B56;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B53;
        goto B7;

    B5:

    B6:
        CallConstructor<Live.MusicScoreInfo>(/* … */);
        UnresolvedCall();
        // cmp x26, x8
        if (ArmCondition.GE) goto B53;

    B7:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        // cmp x26, x8
        if (ArmCondition.HS) goto B57;
        if (x24 == 0) goto B56;
        UnresolvedCall();
        if (x8 == 0) goto B18;
        // cmp w10, w12
        if (ArmCondition.LO) goto B12;
        // cmp x12, x11
        if (ArmCondition.EQ) goto B32;

    B12:
        // cmp w10, w12
        if (ArmCondition.LO) goto B14;
        // cmp x12, x11
        if (ArmCondition.EQ) goto B31;

    B14:
        // cmp w10, w12
        if (ArmCondition.LO) goto B16;
        // cmp x12, x11
        if (ArmCondition.EQ) goto B31;

    B16:
        // cmp w10, w12
        if (ArmCondition.LO) goto B18;
        // cmp x9, x11
        if (ArmCondition.EQ) goto B33;

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x8 == 0) goto B26;
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B28;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B24:
        if (x27 != 0) goto B30;
        goto B56;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B27:
        if (w8 == 0) goto B23;

    B28:
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B29:
        UnresolvedCall();
        if (x27 == 0) goto B56;

    B30:
        CallIndirect(x8);
        goto B35;

    B31:
        goto B34;

    B32:
        goto B35;

    B33:

    B34:

    B35:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B41;
        if (x8 == 0) goto B56;
        System.Int32.Equals(/* … */);
        if (w0 == 0) goto B41;
        System.Single.Equals(/* … */);
        if (w0 == 0) goto B41;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B41:
        if (x8 == 0) goto B6;
        // cmp w10, w12
        if (ArmCondition.LO) goto B44;
        // cmp x12, x11
        if (ArmCondition.EQ) goto B5;

    B44:
        // cmp w10, w12
        if (ArmCondition.LO) goto B46;
        // cmp x12, x11
        if (ArmCondition.EQ) goto B51;

    B46:
        // cmp w10, w12
        if (ArmCondition.LO) goto B48;
        // cmp x12, x11
        if (ArmCondition.EQ) goto B52;

    B48:
        // cmp w10, w12
        if (ArmCondition.LO) goto B6;
        // cmp x9, x11
        if (ArmCondition.NE) goto B6;
        goto B6;

    B51:
        goto B6;

    B52:
        goto B6;

    B53:
        if (w8 != 0) goto B55;
        UnresolvedCall();

    B55:
        SUS.Converter.CalcTime(/* … */);
        return Result();

    B56:
        UnresolvedCall();

    B57:
        UnresolvedCall();
    }

    private void ConvertMusicScoreNoteList(bool isNeedCombo)
    {
        // Generated implementations: 1, 72 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        if (x21 == 0) goto B14;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B18;
        System.Array.Clear(/* … */);
        goto B18;

    B6:

    B18:
        SUS.Converter.ConvertNoteInfoDictionary(/* … */);
        SUS.Converter.ConvertNoteInfoDictionary(/* … */);
        if (w8 == 0) goto B22;
        if (x20 == 0) goto B10;

    B20:
        if (x19 == 0) goto B14;

    B21:
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort);

    B22:
        UnresolvedCall();
        if (x20 != 0) goto B20;

    B10:
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B21;

    B14:
        UnresolvedCall();
    }

    private void ConvertNormalNote(ref int id, ref NoteInfo noteInfo, ref MusicScoreInfo info, ref int laneStart, ref int laneEnd, ref NoteCategory category, bool isNeedCombo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        LiveUtility.GetLaneOffset(/* … */);
        UnresolvedCall();
        CallConstructor<Live.NormalNote>(/* … */);
        SUS.Converter.LongJoinCheck(/* … */);
        if (x23 == 0) goto B8;
        if (x8 != 0) goto B7;
        if (x0 == 0) goto B8;
        UnresolvedCall();

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void ConvertNoteInfoDictionary(ref Dictionary<float, Dictionary<int, NoteInfo>> noteInfoDict, bool isNeedCombo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B125;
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

    B125:
        if (x0 == 0) goto B158;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B158;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B128:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B151;
        if ((w9 & (1UL << 0)) != 0) goto B131;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B132;

    B131:
        if ((w9 & (1UL << 0)) != 0) goto B132;

    B15:
        UnresolvedCall();

    B132:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B153;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B154;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B155;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B40;
        SUS.Converter.ConvertGuideEndNote(/* … */);

    B39:

    B40:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B145;
        if ((w9 & (1UL << 0)) != 0) goto B118;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B45;
        goto B134;

    B118:
        if ((w9 & (1UL << 0)) != 0) goto B134;

    B45:
        UnresolvedCall();

    B134:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B70;
        if (x8 == 0) goto B71;
        Live.MusicScore.GenerateNoteMusicScoreInfo(/* … */);
        if ((w10 & (1UL << 0)) == 0) goto B51;
        // cmp w8, #0xd
        if (ArmCondition.LS) goto B52;
        goto B39;

    B51:
        // cmp w8, #0xd
        if (ArmCondition.HI) goto B39;

    B52:
        TailJumpIndirect(x9);
        SUS.Converter.ConvertNormalNote(/* … */);
        goto B39;
        SUS.Converter.ConvertFrictionNote(/* … */);
        goto B39;
        SUS.Converter.ConvertHiddenNote(/* … */);
        goto B39;
        SUS.Converter.ConvertFrictionHideNote(/* … */);
        goto B39;
        SUS.Converter.ConvertGuideHiddenNote(/* … */);
        goto B39;
        SUS.Converter.ConvertFlickNote(/* … */);
        goto B39;
        SUS.Converter.ConvertConnectionNote(/* … */);
        goto B39;
        SUS.Converter.ConvertLongNote(/* … */);
        goto B39;
        SUS.Converter.ConvertFrictionLongNote(/* … */);
        goto B39;
        SUS.Converter.ConvertFrictionHideLongNote(/* … */);
        goto B39;
        SUS.Converter.ConvertGuideNote(/* … */);
        goto B39;
        SUS.Converter.ConvertFrictionFlickNote(/* … */);
        goto B39;

    B145:

    B146:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B128;
        goto B156;

    B70:
        UnresolvedCall();
        goto B157;

    B71:
        UnresolvedCall();
        goto B157;
        goto B149;
        goto B149;
        goto B149;
        goto B149;
        goto B149;
        goto B149;
        goto B149;
        goto B149;
        goto B149;
        goto B149;
        goto B149;
        goto B149;
        goto B149;

    B149:
        // cmp w22, #1
        if (ArmCondition.NE) goto B86;
        UnresolvedCall();
        UnresolvedCall();
        goto B146;

    B151:

    B152:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B159;
        return;

    B153:
        UnresolvedCall();
        goto B157;

    B154:
        UnresolvedCall();
        goto B157;

    B155:
        UnresolvedCall();
        goto B157;

    B156:
        UnresolvedCall();

    B157:

    B158:
        UnresolvedCall();

    B159:
        UnresolvedCall();

    B86:
        UnresolvedCall();
        goto B169;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;

    B98:

    B169:
        // cmp w22, #1
        if (ArmCondition.NE) goto B112;
        UnresolvedCall();
        UnresolvedCall();
        goto B152;

    B112:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void CreateBarData(int bar, int laneType, int lane, string[] values, float[] speedRatios, int longNo = -1)
    {
        // cmp w2, #9
        if (ArmCondition.HI) goto B3;
        // tst w8, w9
        if (ArmCondition.EQ) goto B3;
        TailCall(Sekai.SUS.Converter.CreateNoteBarData);

    B3:
        return;
    }

    private void CreateBpmEventBarData(int bar, string[] values)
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

    B2:
        if (x19 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;
        goto B7;

    B5:
        CP.LogUtility.LogError(/* … */);

    B6:
        // cmp x24, x8
        if (ArmCondition.GE) goto B22;

    B7:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x0 == 0) goto B23;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B13;
        if (x0 == 0) goto B23;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B23;
        UnresolvedCall();
        goto B6;

    B13:
        UnresolvedCall();
        if (x0 == 0) goto B23;
        if (x23 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B16:
        if (w8 == 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B19:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B24;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B22:
        return;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void CreateNoteBarData(int bar, int laneType, int lane, string[] values, float[] speedRatios, int longNo = -1)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x20 == 0) goto B61;
        // cmp w9, #0xd
        if (ArmCondition.NE) goto B75;
        // cmp w23, #1
        if (ArmCondition.NE) goto B91;
        // cmp w8, #1
        if (ArmCondition.LT) goto B60;
        goto B8;

    B67:
        // cmp x21, x8
        if (ArmCondition.GE) goto B60;

    B8:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B67;
        if (x19 == 0) goto B70;
        // cmp x21, x8
        if (ArmCondition.HS) goto B101;

    B70:
        CP.TextUtility.SubstringAtCount(/* … */);
        if (x0 == 0) goto B61;
        if (w8 == 0) goto B101;
        System.Int32.Parse(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B101;
        SUS.Converter.GetNoteWidth(/* … */);
        // cmp w8, #1
        if (ArmCondition.HI) goto B67;
        SUS.Converter.AddEventInfo(/* … */);
        goto B67;

    B75:
        // cmn w25, #1
        if (ArmCondition.EQ) goto B102;
        // cmp w8, #1
        if (ArmCondition.LT) goto B60;
        goto B80;

    B78:
        SUS.Converter.AddNoteInfo(/* … */);

    B79:
        // cmp x22, x8
        if (ArmCondition.GE) goto B60;

    B80:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B79;
        if (x19 == 0) goto B13;
        // cmp x22, x8
        if (ArmCondition.HS) goto B101;
        CP.TextUtility.SubstringAtCount(/* … */);
        if (x0 != 0) goto B14;
        goto B61;

    B13:
        CP.TextUtility.SubstringAtCount(/* … */);
        if (x0 == 0) goto B61;

    B14:
        if (w8 == 0) goto B101;
        System.Int32.Parse(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B101;
        SUS.Converter.GetNoteWidth(/* … */);
        // cmp w23, #9
        if (ArmCondition.EQ) goto B88;
        // cmp w23, #3
        if (ArmCondition.NE) goto B79;
        // cmp w8, #5
        if (ArmCondition.HS) goto B79;
        if ((w9 & (1UL << 0)) == 0) goto B79;
        goto B78;

    B88:
        // cmp w8, #5
        if (ArmCondition.HS) goto B79;
        if ((w9 & (1UL << 0)) == 0) goto B79;
        goto B78;

    B91:
        // cmp w8, #1
        if (ArmCondition.LT) goto B60;
        goto B95;

    B93:
        SUS.Converter.GetNoteWidth(/* … */);

    B94:
        // cmp x22, x8
        if (ArmCondition.GE) goto B60;

    B95:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B94;
        if (x19 == 0) goto B98;
        // cmp x22, x8
        if (ArmCondition.HS) goto B101;

    B98:
        CP.TextUtility.SubstringAtCount(/* … */);
        if (x0 == 0) goto B61;
        if (w8 == 0) goto B101;
        System.Int32.Parse(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.NE) goto B93;

    B101:
        UnresolvedCall();

    B102:
        // cmp w8, #1
        if (ArmCondition.LT) goto B60;
        goto B108;

    B103:

    B54:

    B104:

    B105:

    B106:
        SUS.Converter.AddNoteInfo(/* … */);

    B107:
        // cmp x27, x8
        if (ArmCondition.GE) goto B60;

    B108:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B107;
        if (x19 == 0) goto B113;
        // cmp x27, x8
        if (ArmCondition.HS) goto B101;
        CP.TextUtility.SubstringAtCount(/* … */);
        if (x0 != 0) goto B114;
        goto B61;

    B113:
        CP.TextUtility.SubstringAtCount(/* … */);
        if (x0 == 0) goto B61;

    B114:
        if (w8 == 0) goto B101;
        System.Int32.Parse(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B101;
        SUS.Converter.GetNoteWidth(/* … */);
        // cmp w23, #1
        if (ArmCondition.EQ) goto B123;
        // cmp w23, #5
        if (ArmCondition.NE) goto B107;
        // cmp w25, #3
        if (ArmCondition.GT) goto B127;
        // cmp w25, #1
        if (ArmCondition.EQ) goto B103;
        // cmp w25, #2
        if (ArmCondition.EQ) goto B141;
        // cmp w25, #3
        if (ArmCondition.NE) goto B107;
        goto B105;

    B123:
        // cmp w25, #4
        if (ArmCondition.GT) goto B129;
        // cmp w25, #2
        if (ArmCondition.GT) goto B133;
        // cmp w25, #1
        if (ArmCondition.EQ) goto B40;
        // cmp w25, #2
        if (ArmCondition.NE) goto B107;
        goto B31;

    B127:
        // cmp w8, #2
        if (ArmCondition.HS) goto B139;
        goto B106;

    B129:
        // cmp w25, #6
        if (ArmCondition.GT) goto B136;
        // cmp w25, #5
        if (ArmCondition.EQ) goto B41;
        // cmp w25, #6
        if (ArmCondition.NE) goto B107;
        goto B31;

    B133:
        // cmp w25, #3
        if (ArmCondition.EQ) goto B42;
        // cmp w25, #4
        if (ArmCondition.NE) goto B107;
        SUS.Converter.AddEventInfo(/* … */);
        goto B107;

    B136:
        // cmp w25, #7
        if (ArmCondition.EQ) goto B43;
        // cmp w25, #8
        if (ArmCondition.NE) goto B107;

    B31:
        goto B104;

    B139:
        // cmp w25, #4
        if (ArmCondition.NE) goto B107;
        goto B105;

    B141:
        goto B106;

    B40:
        goto B54;

    B41:
        goto B54;

    B42:
        goto B54;

    B43:
        goto B54;

    B60:
        return;

    B61:
        UnresolvedCall();
    }

    private void CreateTimeSignaturesEventBarData(int bar, string data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B15;
        if (x20 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B17;

    B6:
        if (w8 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B17;

    B9:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B16;
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        return;

    B19:
        System.Single.Parse(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B15;
        TailCall(Unresolved);

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
    }

    private float GetBarProgress(MusicBaseEventData musicBaseEventData, List<TimeSignatureInfo> timeSignatureList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B19;
        // cmp w9, w11
        if (ArmCondition.LO) goto B5;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B26;

    B5:
        // cmp w9, w11
        if (ArmCondition.LO) goto B7;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B27;

    B7:
        // cmp w9, w11
        if (ArmCondition.LO) goto B23;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B36;

    B23:
        // cmp w9, w11
        if (ArmCondition.LO) goto B19;
        // cmp x8, x10
        if (ArmCondition.NE) goto B19;
        goto B19;

    B26:
        goto B19;

    B27:
        if (x21 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B20;
        // cmp w8, #2
        if (ArmCondition.LT) goto B44;

    B31:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B20;
        // cmp w8, w9
        if (ArmCondition.GT) goto B44;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B20;
        // cmp w22, w8
        if (ArmCondition.LT) goto B31;
        goto B44;

    B36:
        if (x21 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B20;
        // cmp w8, #2
        if (ArmCondition.LT) goto B44;

    B40:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B20;
        // cmp w8, w9
        if (ArmCondition.GT) goto B44;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B20;
        // cmp w22, w8
        if (ArmCondition.LT) goto B40;

    B44:

    B19:
        return Result();

    B20:
        UnresolvedCall();
    }

    private int GetNoteLine(string lineNo)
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

    B2:
        <PrivateImplementationDetails>.ComputeStringHash(/* … */);
        // cmp w0, w8
        if (ArmCondition.HI) goto B9;
        // cmp w0, w8
        if (ArmCondition.HI) goto B15;
        // cmp w0, w8
        if (ArmCondition.HI) goto B24;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B40;
        // cmp w0, w8
        if (ArmCondition.NE) goto B46;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        return Result();

    B9:
        // cmp w0, w8
        if (ArmCondition.HI) goto B19;
        // cmp w0, w8
        if (ArmCondition.HI) goto B28;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B42;
        // cmp w0, w8
        if (ArmCondition.NE) goto B46;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        return Result();

    B15:
        // cmp w0, w8
        if (ArmCondition.HI) goto B32;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B44;
        // cmp w0, w8
        if (ArmCondition.NE) goto B46;
        goto B45;

    B19:
        // cmp w0, w8
        if (ArmCondition.HI) goto B36;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B47;
        // cmp w0, w8
        if (ArmCondition.NE) goto B46;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        return Result();

    B24:
        // cmp w0, w8
        if (ArmCondition.EQ) goto B49;
        // cmp w0, w8
        if (ArmCondition.NE) goto B46;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        return Result();

    B28:
        // cmp w0, w8
        if (ArmCondition.EQ) goto B51;
        // cmp w0, w8
        if (ArmCondition.NE) goto B46;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        return Result();

    B32:
        // cmp w0, w8
        if (ArmCondition.EQ) goto B53;
        // cmp w0, w8
        if (ArmCondition.NE) goto B46;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        return Result();

    B36:
        // cmp w0, w8
        if (ArmCondition.EQ) goto B55;
        // cmp w0, w8
        if (ArmCondition.NE) goto B46;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        return Result();

    B40:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        return Result();

    B42:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        return Result();

    B44:

    B45:
        System.String.op_Equality(/* … */);

    B46:
        return Result();

    B47:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        return Result();

    B49:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        return Result();

    B51:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        return Result();

    B53:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        return Result();

    B55:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        return Result();
    }

    private int GetNoteWidth(string noteWidth)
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

    B2:
        <PrivateImplementationDetails>.ComputeStringHash(/* … */);
        // cmp w0, w8
        if (ArmCondition.HI) goto B9;
        // cmp w0, w8
        if (ArmCondition.HI) goto B15;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B37;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B33;
        // cmp w0, w8
        if (ArmCondition.NE) goto B49;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B49;
        return Result();

    B9:
        // cmp w0, w8
        if (ArmCondition.HI) goto B20;
        if (ArmCondition.EQ) goto B39;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B35;
        // cmp w0, w8
        if (ArmCondition.NE) goto B49;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B49;
        return Result();

    B15:
        // cmp w0, w8
        if (ArmCondition.HI) goto B25;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B41;
        // cmp w0, w8
        if (ArmCondition.NE) goto B49;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B49;
        return Result();

    B20:
        // cmp w0, w8
        if (ArmCondition.HI) goto B29;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B43;
        // cmp w0, w8
        if (ArmCondition.NE) goto B49;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B49;
        return Result();

    B25:
        // cmp w0, w8
        if (ArmCondition.EQ) goto B45;
        // cmp w0, w8
        if (ArmCondition.NE) goto B49;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B49;
        return Result();

    B29:
        // cmp w0, w8
        if (ArmCondition.EQ) goto B47;
        // cmp w0, w8
        if (ArmCondition.NE) goto B49;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B49;
        return Result();

    B33:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B49;
        return Result();

    B35:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B49;
        return Result();

    B37:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B49;
        return Result();

    B39:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B49;
        return Result();

    B41:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B49;
        return Result();

    B43:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B49;
        return Result();

    B45:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B49;
        return Result();

    B47:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B49;
        return Result();

    B49:
        return Result();
    }

    private void GetSkipData(INote startNote, INote endNote, ref NoteBase data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B207;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 != 0) goto B10;
        goto B207;

    B9:
        CallIndirect(x8);
        if (x20 == 0) goto B207;

    B10:
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B17;
        goto B207;

    B16:
        CallIndirect(x8);
        if (x8 == 0) goto B207;

    B17:
        goto B208;

    B18:
        UnresolvedCall();

    B19:
        CallIndirect(x8);

    B50:
        if (x8 == 0) goto B207;

    B208:
        if (x0 == 0) goto B207;
        // cmp w25, w8
        if (ArmCondition.GE) goto B206;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x27 == 0) goto B207;
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, w23
        if (ArmCondition.EQ) goto B50;
        goto B30;

    B29:
        CallIndirect(x8);
        // cmp w0, w23
        if (ArmCondition.EQ) goto B50;

    B30:
        if (x8 == 0) goto B207;
        if (x0 == 0) goto B207;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x27 == 0) goto B207;
        if (x9 == 0) goto B37;

    B35:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B35;

    B37:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, w24
        if (ArmCondition.NE) goto B210;
        goto B206;

    B39:
        CallIndirect(x8);
        // cmp w0, w24
        if (ArmCondition.EQ) goto B206;

    B210:
        if ((w26 & (1UL << 0)) == 0) goto B20;
        if (x8 == 0) goto B207;
        if (x0 == 0) goto B207;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x27 == 0) goto B207;
        if (x9 == 0) goto B48;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B54;
        if (ArmCondition.NE) goto B46;

    B48:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 == 0) goto B50;
        goto B55;

    B20:
        if (x8 != 0) goto B208;
        goto B207;

    B54:
        CallIndirect(x8);
        if (w0 == 0) goto B50;

    B55:
        if (x9 == 0) goto B59;

    B57:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B61;
        if (ArmCondition.NE) goto B57;

    B59:
        UnresolvedCall();
        CallIndirect(x9);
        if (x8 != 0) goto B62;
        goto B207;

    B61:
        CallIndirect(x9);
        if (x8 == 0) goto B207;

    B62:
        if (x0 == 0) goto B207;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x27 == 0) goto B207;
        if (x9 == 0) goto B68;

    B66:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B69;
        if (ArmCondition.NE) goto B66;

    B68:
        UnresolvedCall();
        goto B70;

    B69:

    B70:
        CallIndirect(x9);
        if (x9 == 0) goto B74;

    B72:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B75;
        if (ArmCondition.NE) goto B72;

    B74:
        UnresolvedCall();
        goto B76;

    B75:

    B76:
        CallIndirect(x9);
        if (x9 == 0) goto B80;

    B78:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B81;
        if (ArmCondition.NE) goto B78;

    B80:
        UnresolvedCall();
        goto B82;

    B81:

    B82:
        CallIndirect(x9);
        // fcmp s0, s13
        // fcmp s0, #0.0
        if (x8 == 0) goto B207;
        if (x0 == 0) goto B207;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x27 == 0) goto B207;
        if (x9 == 0) goto B89;

    B87:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B90;
        if (ArmCondition.NE) goto B87;

    B89:
        UnresolvedCall();
        goto B91;

    B90:

    B91:
        CallIndirect(x9);
        if (w8 != 0) goto B212;
        UnresolvedCall();

    B212:
        Live.LiveConfig.GetNoteLineParentProgress(/* … */);
        if (x9 == 0) goto B97;

    B95:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B98;
        if (ArmCondition.NE) goto B95;

    B97:
        UnresolvedCall();
        goto B99;

    B98:

    B99:
        CallIndirect(x8);
        if (x9 == 0) goto B103;

    B101:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B104;
        if (ArmCondition.NE) goto B101;

    B103:
        UnresolvedCall();
        goto B105;

    B104:

    B105:
        CallIndirect(x8);
        if (x9 == 0) goto B109;

    B107:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B110;
        if (ArmCondition.NE) goto B107;

    B109:
        UnresolvedCall();
        goto B111;

    B110:

    B111:
        CallIndirect(x8);
        if (x9 == 0) goto B115;

    B113:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B116;
        if (ArmCondition.NE) goto B113;

    B115:
        UnresolvedCall();
        goto B117;

    B116:

    B117:
        CallIndirect(x8);
        // fcmp s11, s13
        // fcmp s11, #0.0
        if (x9 == 0) goto B121;

    B119:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B122;
        if (ArmCondition.NE) goto B119;

    B121:
        UnresolvedCall();
        goto B123;

    B122:

    B123:
        CallIndirect(x8);
        if (x9 == 0) goto B127;

    B125:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B128;
        if (ArmCondition.NE) goto B125;

    B127:
        UnresolvedCall();
        goto B129;

    B128:

    B129:
        CallIndirect(x8);
        if (x9 == 0) goto B133;

    B131:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B134;
        if (ArmCondition.NE) goto B131;

    B133:
        UnresolvedCall();
        goto B135;

    B134:

    B135:
        CallIndirect(x8);
        if (x9 == 0) goto B139;

    B137:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B140;
        if (ArmCondition.NE) goto B137;

    B139:
        UnresolvedCall();
        goto B141;

    B140:

    B141:
        CallIndirect(x8);
        // fcmp s15, s13
        // fcmp s15, #0.0
        // fcmp s1, s3
        // fcmp s1, #0.0
        // fcmp s0, s3
        // fcmp s0, #0.0
        if (x8 == 0) goto B207;
        if (x0 == 0) goto B207;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B216;
        if (w8 == 0) goto B217;

    B214:
        if (x27 != 0) goto B146;
        goto B207;

    B216:
        UnresolvedCall();
        if (w8 != 0) goto B214;

    B217:
        UnresolvedCall();
        if (x27 == 0) goto B207;

    B146:
        if (x9 == 0) goto B150;

    B148:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B154;
        if (ArmCondition.NE) goto B148;

    B150:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B155;
        goto B207;

    B154:
        CallIndirect(x8);
        if (x8 == 0) goto B207;

    B155:
        if (x0 == 0) goto B207;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B221;
        if (w8 == 0) goto B222;

    B219:
        if (x27 != 0) goto B159;
        goto B207;

    B221:
        UnresolvedCall();
        if (w8 != 0) goto B219;

    B222:
        UnresolvedCall();
        if (x27 == 0) goto B207;

    B159:
        if (x9 == 0) goto B163;

    B161:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B167;
        if (ArmCondition.NE) goto B161;

    B163:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B168;
        goto B207;

    B167:
        CallIndirect(x8);
        if (x8 == 0) goto B207;

    B168:
        if (x0 == 0) goto B207;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x27 == 0) goto B207;
        if (x9 == 0) goto B174;

    B172:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B176;
        if (ArmCondition.NE) goto B172;

    B174:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B177;
        goto B207;

    B176:
        CallIndirect(x8);
        if (x8 == 0) goto B207;

    B177:
        if (x0 == 0) goto B207;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x27 == 0) goto B207;
        if (x9 == 0) goto B183;

    B181:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B185;
        if (ArmCondition.NE) goto B181;

    B183:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B223;
        goto B207;

    B185:
        CallIndirect(x8);
        if (x0 == 0) goto B207;

    B223:
        CallIndirect(x9);
        if (w9 != 0) goto B225;
        UnresolvedCall();

    B225:
        LiveUtility.GetLaneOffset(/* … */);
        if (x8 == 0) goto B207;
        if (x0 == 0) goto B207;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x27 == 0) goto B207;
        if (x9 == 0) goto B195;

    B193:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B197;
        if (ArmCondition.NE) goto B193;

    B195:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B198;
        goto B207;

    B197:
        CallIndirect(x8);
        if (x8 == 0) goto B207;

    B198:
        if (x0 == 0) goto B207;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x27 == 0) goto B207;
        if (x9 == 0) goto B18;

    B202:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B205;
        if (ArmCondition.NE) goto B202;
        goto B18;

    B205:
        goto B19;

    B206:
        return;

    B207:
        UnresolvedCall();
    }

    private void GuideConnectionCheck(NoteInfo noteInfo, NoteBase note)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B13;
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B10;
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B13;
        Live.LongNote.AddConnectionNote(/* … */);
        return;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Debug.LogError(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    private void GuideJoinCheck(ref NoteInfo noteInfo, ref NoteBase note)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B15;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B16;
        Live.LongNote.AddNoteListAndSetupChildNote(/* … */);
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public static void InvalidateLiveSettingCache()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Unresolved);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private bool LeadHeader(string line)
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

    B2:
        if (x20 == 0) goto B18;
        System.String.Contains(/* … */);
        if (w0 == 0) goto B12;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.String.Replace(/* … */);
        if (x21 == 0) goto B18;
        System.Text.RegularExpressions.Regex.Match(/* … */);
        if (x0 == 0) goto B18;
        CallIndirect(x9);
        if (x0 == 0) goto B18;
        System.Text.RegularExpressions.GroupCollection.get_Item(/* … */);
        if (x0 == 0) goto B18;
        _ = System.Text.RegularExpressions.Capture.Value;
        System.Int32.Parse(/* … */);

    B11:
        return Result();

    B12:
        System.String.Contains(/* … */);
        if (w0 == 0) goto B14;
        SUS.Converter.LoadHighSpeedInfo(/* … */);
        return Result();

    B14:
        System.String.Contains(/* … */);
        if (w0 == 0) goto B16;
        SUS.Converter.LoadVolumeInfo(/* … */);
        return Result();

    B16:
        System.String.Contains(/* … */);
        if (w0 == 0) goto B11;
        SUS.Converter.LoadBpmInfo(/* … */);
        return Result();

    B18:
        UnresolvedCall();
    }

    private void Load(string musicScoreData)
    {
        if (x1 == 0) goto B10;
        System.String.Split(/* … */);
        if (x0 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;
        goto B5;

    B4:
        // cmp x21, x8
        if (ArmCondition.GE) goto B8;

    B5:
        SUS.Converter.LeadHeader(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        // cmp x21, x8
        if (ArmCondition.HS) goto B9;
        SUS.Converter.LoadEvent(/* … */);
        goto B4;

    B8:
        return;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    private void LoadBpmInfo(string lineStr)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B15;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B15;

    B6:
        System.Text.RegularExpressions.Regex.Match(/* … */);
        if (x0 == 0) goto B15;
        _ = System.Text.RegularExpressions.Group.Success;
        if (w0 == 0) goto B14;
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        System.Text.RegularExpressions.GroupCollection.get_Item(/* … */);
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        System.Text.RegularExpressions.GroupCollection.get_Item(/* … */);
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        System.Single.Parse(/* … */);
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void LoadEvent(string lineStr)
    {
        // Generated implementations: 4, 32 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B130;

    B4:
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B130;

    B6:
        System.Text.RegularExpressions.Regex.Match(/* … */);
        if (x0 == 0) goto B130;
        _ = System.Text.RegularExpressions.Group.Success;
        if (w0 == 0) goto B63;
        CallIndirect(x9);
        if (x0 == 0) goto B130;
        System.Text.RegularExpressions.GroupCollection.get_Item(/* … */);
        if (x0 == 0) goto B130;
        CallIndirect(x9);
        System.Int32.Parse(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B130;
        System.Text.RegularExpressions.GroupCollection.get_Item(/* … */);
        if (x0 == 0) goto B130;
        CallIndirect(x9);
        CallIndirect(x9);
        if (x0 == 0) goto B130;
        System.Text.RegularExpressions.GroupCollection.get_Item(/* … */);
        if (x0 == 0) goto B130;
        CallIndirect(x9);
        if (x0 == 0) goto B130;
        System.String.Replace(/* … */);
        if (x0 == 0) goto B130;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B37;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x0 == 0) goto B130;
        System.Text.RegularExpressions.Regex.Matches(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B63;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B63;
        CP.TextUtility.SubstringAtCount(/* … */);
        if (x0 == 0) goto B130;
        if (w8 == 0) goto B118;
        System.Int32.Parse(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B118;
        SUS.Converter.GetNoteLine(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B130;
        _ = System.Text.RegularExpressions.MatchCollection.Count;
        // cmp w0, #1
        if (ArmCondition.LT) goto B46;
        goto B29;

    B122:
        UnresolvedCall();

    B28:
        _ = System.Text.RegularExpressions.MatchCollection.Count;
        // cmp w26, w0
        if (ArmCondition.GE) goto B46;

    B29:
        CallIndirect(x9);
        if (x0 == 0) goto B130;
        _ = System.Text.RegularExpressions.Group.Success;
        if (w0 == 0) goto B28;
        CallIndirect(x9);
        if (x0 == 0) goto B130;
        System.Text.RegularExpressions.GroupCollection.get_Item(/* … */);
        if (x0 == 0) goto B130;
        CallIndirect(x9);
        CallIndirect(x9);
        if (x0 == 0) goto B130;
        System.Text.RegularExpressions.GroupCollection.get_Item(/* … */);
        if (x0 == 0) goto B130;
        CallIndirect(x9);
        System.Single.Parse(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x24 != 0) goto B122;
        goto B130;

    B37:
        System.String.Replace(/* … */);
        CP.TextUtility.SubstringAtCount(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        SUS.Converter.CreateTimeSignaturesEventBarData(/* … */);
        goto B63;

    B39:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B41;
        SUS.Converter.CreateBpmEventBarData(/* … */);
        goto B63;

    B41:
        CP.TextUtility.SubstringAtCount(/* … */);
        if (x0 == 0) goto B130;
        if (w8 == 0) goto B118;
        System.Int32.Parse(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B118;
        SUS.Converter.GetNoteLine(/* … */);
        // cmp w22, #9
        // ccmp w8, #0, #4, ls
        if (ArmCondition.EQ) goto B63;
        goto B62;

    B46:
        if (w8 != 0) goto B125;
        UnresolvedCall();

    B125:
        if (x25 != 0) goto B52;
        if (w9 != 0) goto B51;
        UnresolvedCall();

    B51:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B52:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        if (x26 != 0) goto B58;
        if (w9 != 0) goto B57;
        UnresolvedCall();

    B57:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B58:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x26 == 0) goto B130;
        // cmp w19, #9
        if (ArmCondition.HI) goto B63;
        // tst w8, w9
        if (ArmCondition.EQ) goto B63;

    B62:
        SUS.Converter.CreateNoteBarData(/* … */);

    B63:
        if (w8 != 0) goto B65;
        UnresolvedCall();

    B65:
        if (x0 == 0) goto B130;
        System.Text.RegularExpressions.Regex.Match(/* … */);
        if (x0 == 0) goto B130;
        _ = System.Text.RegularExpressions.Group.Success;
        if (w0 == 0) goto B117;
        CallIndirect(x9);
        if (x0 == 0) goto B130;
        System.Text.RegularExpressions.GroupCollection.get_Item(/* … */);
        if (x0 == 0) goto B130;
        CallIndirect(x9);
        System.Int32.Parse(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B130;
        System.Text.RegularExpressions.GroupCollection.get_Item(/* … */);
        if (x0 == 0) goto B130;
        CallIndirect(x9);
        System.Int32.Parse(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B130;
        System.Text.RegularExpressions.GroupCollection.get_Item(/* … */);
        if (x0 == 0) goto B130;
        CallIndirect(x9);
        SUS.Converter.GetNoteLine(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B130;
        System.Text.RegularExpressions.GroupCollection.get_Item(/* … */);
        if (x0 == 0) goto B130;
        CallIndirect(x9);
        System.Int32.Parse(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B130;
        System.Text.RegularExpressions.GroupCollection.get_Item(/* … */);
        if (x0 == 0) goto B130;
        CallIndirect(x9);
        if (x0 == 0) goto B130;
        System.String.Replace(/* … */);
        if (x0 == 0) goto B130;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B96;
        if (w8 != 0) goto B83;
        UnresolvedCall();

    B83:
        if (x0 == 0) goto B130;
        System.Text.RegularExpressions.Regex.Matches(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B130;
        _ = System.Text.RegularExpressions.MatchCollection.Count;
        // cmp w0, #1
        if (ArmCondition.LT) goto B98;
        goto B88;

    B128:
        UnresolvedCall();

    B87:
        _ = System.Text.RegularExpressions.MatchCollection.Count;
        // cmp w26, w0
        if (ArmCondition.GE) goto B98;

    B88:
        CallIndirect(x9);
        if (x0 == 0) goto B130;
        _ = System.Text.RegularExpressions.Group.Success;
        if (w0 == 0) goto B87;
        CallIndirect(x9);
        if (x0 == 0) goto B130;
        System.Text.RegularExpressions.GroupCollection.get_Item(/* … */);
        if (x0 == 0) goto B130;
        CallIndirect(x9);
        CallIndirect(x9);
        if (x0 == 0) goto B130;
        System.Text.RegularExpressions.GroupCollection.get_Item(/* … */);
        if (x0 == 0) goto B130;
        CallIndirect(x9);
        System.Single.Parse(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x24 != 0) goto B128;

    B130:
        UnresolvedCall();

    B96:
        CP.TextUtility.SubstringAtCount(/* … */);
        // cmp w21, #9
        // ccmp w8, #0, #4, ls
        if (ArmCondition.EQ) goto B117;
        goto B116;

    B98:
        if (w8 == 0) goto B101;
        if (x25 != 0) goto B105;
        goto B102;

    B101:
        UnresolvedCall();
        if (x25 != 0) goto B105;

    B102:
        if (w9 != 0) goto B104;
        UnresolvedCall();

    B104:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B105:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B108;
        if (x26 != 0) goto B112;
        goto B109;

    B108:
        UnresolvedCall();
        if (x26 != 0) goto B112;

    B109:
        if (w9 != 0) goto B111;
        UnresolvedCall();

    B111:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B112:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B130;
        // cmp w21, #9
        if (ArmCondition.HI) goto B117;
        // tst w8, w9
        if (ArmCondition.EQ) goto B117;

    B116:
        SUS.Converter.CreateNoteBarData(/* … */);

    B117:
        return;

    B118:
        UnresolvedCall();
    }

    private void LoadHighSpeedInfo(string lineStr)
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

    B2:
        if (x20 == 0) goto B26;
        System.String.Replace(/* … */);
        if (x0 == 0) goto B26;
        System.String.Replace(/* … */);
        if (x0 == 0) goto B26;
        System.String.Replace(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B26;
        System.Text.RegularExpressions.Regex.Matches(/* … */);
        if (x0 == 0) goto B26;
        _ = System.Text.RegularExpressions.MatchCollection.Count;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = System.Text.RegularExpressions.MatchCollection.Count;
        // cmp w0, #1
        if (ArmCondition.LT) goto B25;
        goto B12;

    B11:
        _ = System.Text.RegularExpressions.MatchCollection.Count;
        // cmp w22, w0
        if (ArmCondition.GE) goto B25;

    B12:
        CallIndirect(x9);
        if (x0 == 0) goto B26;
        _ = System.Text.RegularExpressions.Group.Success;
        if (w0 == 0) goto B11;
        CallIndirect(x9);
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        if (x0 == 0) goto B26;
        System.Text.RegularExpressions.GroupCollection.get_Item(/* … */);
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        System.Int32.Parse(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        if (x0 == 0) goto B26;
        System.Text.RegularExpressions.GroupCollection.get_Item(/* … */);
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        System.Int32.Parse(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        if (x0 == 0) goto B26;
        System.Text.RegularExpressions.GroupCollection.get_Item(/* … */);
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        System.Single.Parse(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B26;
        UnresolvedCall();
        goto B11;

    B25:
        TailCall(Unresolved);

    B26:
        UnresolvedCall();
    }

    private void LoadVolumeInfo(string lineStr)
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

    B2:
        if (x20 == 0) goto B26;
        System.String.Replace(/* … */);
        if (x0 == 0) goto B26;
        System.String.Replace(/* … */);
        if (x0 == 0) goto B26;
        System.String.Replace(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B26;
        System.Text.RegularExpressions.Regex.Matches(/* … */);
        if (x0 == 0) goto B26;
        _ = System.Text.RegularExpressions.MatchCollection.Count;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = System.Text.RegularExpressions.MatchCollection.Count;
        // cmp w0, #1
        if (ArmCondition.LT) goto B25;
        goto B12;

    B11:
        _ = System.Text.RegularExpressions.MatchCollection.Count;
        // cmp w22, w0
        if (ArmCondition.GE) goto B25;

    B12:
        CallIndirect(x9);
        if (x0 == 0) goto B26;
        _ = System.Text.RegularExpressions.Group.Success;
        if (w0 == 0) goto B11;
        CallIndirect(x9);
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        if (x0 == 0) goto B26;
        System.Text.RegularExpressions.GroupCollection.get_Item(/* … */);
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        System.Int32.Parse(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        if (x0 == 0) goto B26;
        System.Text.RegularExpressions.GroupCollection.get_Item(/* … */);
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        System.Int32.Parse(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        if (x0 == 0) goto B26;
        System.Text.RegularExpressions.GroupCollection.get_Item(/* … */);
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        System.Single.Parse(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B26;
        UnresolvedCall();
        goto B11;

    B25:
        TailCall(Unresolved);

    B26:
        UnresolvedCall();
    }

    private void LongConnectionCheck(NoteInfo noteInfo, NoteBase note)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B13;
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B10;
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B13;
        Live.LongNote.AddConnectionNote(/* … */);
        return;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Debug.LogError(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    private void LongJoinCheck(ref NoteInfo noteInfo, ref NoteBase note, bool isNeedCombo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B42;
        if (x9 == 0) goto B42;
        if (x0 == 0) goto B42;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B35;
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B42;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B35;
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B42;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B42;
        if (w9 != 0) goto B56;
        UnresolvedCall();

    B56:
        SUS.Converter.AddComboNote(/* … */);
        if (x24 == 0) goto B42;
        Live.LongNote.AddNoteListAndSetupChildNote(/* … */);
        if (x0 == 0) goto B42;
        CallIndirect(x9);
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B42;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B35:
        if (x8 == 0) goto B40;
        // cmp w9, w11
        if (ArmCondition.LO) goto B38;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B59;

    B38:
        // cmp w9, w11
        if (ArmCondition.LO) goto B40;
        // cmp x8, x10
        if (ArmCondition.EQ) goto B59;

    B40:
        SUS.Converter.SameTimingCheck(/* … */);

    B59:
        return;

    B42:
        UnresolvedCall();
    }

    private void Resetting(ref NoteBase data)
    {
        // Generated implementations: 1, 172 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x22 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;

    B12:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        SUS.Converter.GetSkipData(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B12;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void ResettingNote()
    {
        // Generated implementations: 1, 240 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);
    }

    private void SameTimingCheck(ref NoteBase note)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x1 == 0) goto B20;
        System.Single.Equals(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if (x1 == 0) goto B20;
        if (x8 == 0) goto B10;
        // cmp w12, w11
        if (ArmCondition.LO) goto B13;
        // cmp x10, x9
        goto B19;

    B9:
        TailCall(Unresolved);

    B10:
        if (x8 == 0) goto B20;
        if (x9 == 0) goto B21;
        // cmp w12, w11
        if (ArmCondition.HS) goto B18;

    B13:
        goto B19;

    B21:
        // cmp w9, #1
        if (ArmCondition.NE) goto B17;
        Live.NoteBase.SetPairNote(/* … */);
        if (x0 == 0) goto B20;
        Live.NoteBase.SetPairNote(/* … */);

    B17:
        UnresolvedCall();
        return;

    B18:
        // cmp x10, x8

    B19:
        SUS.Converter.SameTimingCheck(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

    private void SameTimingCheck(ref NoteBase note, ref NoteBase usedNote)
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

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B36;
        if (x22 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B38;

    B5:
        if (w8 == 0) goto B37;
        UnresolvedCall();
        if (x20 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B38;

    B8:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B37;
        UnresolvedCall();
        if (x22 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B38;

    B11:
        // cmp w8, #2
        if (ArmCondition.LS) goto B37;
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x22 != 0) goto B18;
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B18:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B36;
        // cmp w8, #1
        if (ArmCondition.LT) goto B43;
        goto B22;

    B41:
        // cmp w24, w8
        if (ArmCondition.GE) goto B43;

    B22:
        if (x0 == 0) goto B36;
        if (x22 == 0) goto B41;
        // cmp w11, w10
        if (ArmCondition.LO) goto B35;
        // cmp x9, x1
        if (ArmCondition.NE) goto B35;
        // cmp w9, #1
        if (ArmCondition.NE) goto B41;
        Live.NoteBase.SetPairNote(/* … */);
        Live.NoteBase.SetPairNote(/* … */);
        goto B41;

    B43:
        ImprovedLinq.Last<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B34;
        if (w8 == 0) goto B37;
        if (x0 == 0) goto B36;
        Live.NoteBase.SetPairNote(/* … */);
        if (w8 == 0) goto B37;
        if (x22 == 0) goto B36;
        Live.NoteBase.SetPairNote(/* … */);

    B34:
        UnresolvedCall();
        return;

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 1.
}
