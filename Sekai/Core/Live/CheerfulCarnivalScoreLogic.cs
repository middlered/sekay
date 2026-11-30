// Sekai.Core.Live.CheerfulCarnivalScoreLogic
namespace Sekai.Core.Live;

class CheerfulCarnivalScoreLogic
{
    public CheerfulCarnivalScoreLogic(LiveBundleBuildData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Multiplay.MultiLiveUtility.GetFeverModeParameter);
    }

    private static LiveScore[] BuildLiveScores(ref MultiLivePartyMember[] members, out Dictionary<string, int> indexMap, out List<int> lotteryPraiseMembers, int life)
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
        if (x8 == 0) goto B23;
        UnresolvedCall();
        if (x25 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x25 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B23;

    B7:
        // cmp x24, x9
        if (ArmCondition.GE) goto B24;
        if (x0 == 0) goto B23;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        if (x8 == 0) goto B23;
        // cmp x24, x9
        if (ArmCondition.HS) goto B25;
        if (x0 == 0) goto B23;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B14:
        if (x8 == 0) goto B23;
        // cmp x24, x9
        if (ArmCondition.HS) goto B25;
        // cmp w9, #1
        if (ArmCondition.LT) goto B19;
        if (x0 == 0) goto B23;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B19:
        if (x23 == 0) goto B23;
        // cmp x24, x8
        if (ArmCondition.HS) goto B25;
        if (x0 == 0) goto B23;
        UnresolvedCall();
        if (x8 != 0) goto B7;

    B23:
        UnresolvedCall();

    B24:
        return Result();

    B25:
        UnresolvedCall();
    }

    protected override float CalculateAddScore(INote note, bool dropOut = false)
    {
        Core.Live.ScoreLogic.CalculateAddScore(/* … */);
        if (w8 == 0) goto B2;
        TailCall(Sekai.Multiplay.MultiLiveUtility.CalcAddScore);

    B2:
        return Result();
    }

    public override void CalculateScore(INote note, bool dropOut = false)
    {
        CallIndirect(x9);
        if (w8 == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        // fcmp s0, s1
        if (w8 != 0) goto B8;
        goto B7;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        // fcmp s0, s1
        if (w8 == 0) goto B14;
        if (w8 != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        // fcmp s0, s1
        Core.Live.CheerfulCarnivalScoreLogic.UpdateLiveScore(/* … */);
        if (x21 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;

    B11:
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        // cmp x22, x8
        if (ArmCondition.LT) goto B11;

    B13:
        return;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B8;
        goto B7;

    B16:
        UnresolvedCall();
    }

    public override void Damage(INote noteInfo)
    {
        Core.Live.ScoreLogic.Damage(/* … */);
        TailCall(Sekai.Core.Live.CheerfulCarnivalScoreLogic.UpdateLiveScore);
    }

    public override void ExcuteEvent(EventBase eventInfo)
    {
        TailCall(Sekai.Multiplay.MultiLiveUtility.ExecuteFeverEventProcess);
    }

    public LiveScore GetOpponentPartyLiveScoreOf(string userId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B6;
        // cmp w8, w9
        if (ArmCondition.HS) goto B7;
        return Result();

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    public LiveScore GetOwnPartyLiveScoreOf(string userId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B6;
        // cmp w8, w9
        if (ArmCondition.HS) goto B7;
        return Result();

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    public override void LifeRecovery(int recoveryValue)
    {
        if (x8 == 0) goto B12;
        if (w8 == 0) goto B3;

    B2:
        TailCall(Sekai.Core.Live.CheerfulCarnivalScoreLogic.UpdateLiveScore);

    B3:
        // cmp w20, #1
        if (ArmCondition.LT) goto B6;
        if (x8 == 0) goto B12;
        // cmp w9, w8

    B6:
        if (x21 == 0) goto B2;
        // cmp w8, #1
        if (ArmCondition.LT) goto B2;

    B9:
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        // cmp x22, x8
        if (ArmCondition.LT) goto B9;
        goto B2;

    B12:
        UnresolvedCall();
    }

    public void LotteryPraiseTarget(float time, Action<string, int, int, float> callback)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        // cmp w8, w9
        if (ArmCondition.GT) goto B6;
        goto B43;

    B4:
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
        // cmp w8, w9
        if (ArmCondition.LE) goto B43;

    B6:
        // fcmp s0, s8
        if (ArmCondition.GT) goto B43;
        if (x21 == 0) goto B31;
        UnresolvedCall();
        if (w0 == 0) goto B11;
        // cmp w2, #1
        if (ArmCondition.LT) goto B12;
        System.Array.Clear(/* … */);
        goto B12;

    B11:

    B12:
        if (x8 == 0) goto B31;
        goto B16;

    B14:
        UnresolvedCall();

    B15:
        if (x8 == 0) goto B31;

    B16:
        // cmp x22, x9
        if (ArmCondition.GE) goto B23;
        // cmp w25, #1
        if (ArmCondition.LT) goto B15;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        // fcmp s1, s0
        if (ArmCondition.PL) goto B15;
        if (x0 != 0) goto B14;
        goto B31;

    B23:
        if (x8 == 0) goto B31;
        if (w8 == 0) goto B43;
        if (x0 == 0) goto B31;

    B27:
        // cmp w21, w8
        if (ArmCondition.GE) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 != 0) goto B32;
        if (x0 != 0) goto B27;

    B31:
        UnresolvedCall();

    B32:
        if (x0 == 0) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        if (x0 == 0) goto B31;
        UnresolvedCall();
        if (w8 == 0) goto B44;
        if (w8 == 0) goto B45;

    B37:
        if (w8 == 0) goto B46;

    B38:
        // fcmp s0, s1
        if (x9 == 0) goto B31;
        if (x9 == 0) goto B31;
        if (x9 == 0) goto B31;
        // cmp w22, w10
        if (ArmCondition.HS) goto B47;
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B43:
        return;

    B44:
        UnresolvedCall();
        if (w8 != 0) goto B37;

    B45:
        UnresolvedCall();
        if (w8 != 0) goto B38;

    B46:
        UnresolvedCall();
        goto B38;

    B47:
        UnresolvedCall();
    }

    public void OtherPlayerLeftRoom(string userId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B5;
        if (w8 == 0) goto B6;

    B5:
        return;

    B6:
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public override void Setup(LiveBootDataBase bootData, NoteBase[] noteBases, EventBase[] eventBases, SkillLogic skillLogic, LiveViewBase[] liveViews)
    {
        // Generated implementations: 7, 968 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B64;
        if (x8 == 0) goto B64;
        if (x8 == 0) goto B64;
        System.Int64.ToString(/* … */);
        UnresolvedCall();
        if (x24 == 0) goto B10;
        // cmp w11, w9
        if (ArmCondition.HS) goto B12;
        // cmp w11, w9
        if (ArmCondition.LO) goto B13;

    B8:
        // cmp x9, x8
        UnresolvedCall();
        if (x8 != 0) goto B14;
        goto B64;

    B10:
        UnresolvedCall();
        if (x8 != 0) goto B14;
        goto B64;

    B12:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B8;

    B13:
        UnresolvedCall();
        if (x8 == 0) goto B64;

    B14:
        if (x8 == 0) goto B64;
        if (x8 == 0) goto B64;
        Core.Live.CheerfulCarnivalScoreLogic.BuildLiveScores(/* … */);
        UnresolvedCall();
        CheerfulCarnival.LiveMultiplayController.GetOrCreateInstance(/* … */);
        if (x20 == 0) goto B64;
        // cmp w8, #1
        if (x0 == 0) goto B28;
        if (ArmCondition.LT) goto B33;
        goto B21;

    B20:
        // cmp x28, x8
        if (ArmCondition.GE) goto B33;

    B21:
        if (x0 == 0) goto B64;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        // cmp x28, x8
        if (ArmCondition.HS) goto B65;
        if (x0 == 0) goto B64;
        CP.Realtime.Room.GetPlayer(/* … */);
        // cmp x28, x9
        if (ArmCondition.HS) goto B65;
        if (x0 == 0) goto B64;
        // cmp x8, #0
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B20;

    B28:
        if (ArmCondition.LT) goto B33;

    B30:
        if (x0 == 0) goto B64;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B64;
        // cmp x21, x8
        if (ArmCondition.LT) goto B30;

    B33:
        if (x8 == 0) goto B64;
        if (x8 == 0) goto B64;
        if (x8 == 0) goto B64;
        Core.Live.CheerfulCarnivalScoreLogic.BuildLiveScores(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B39;
        if (x26 != 0) goto B43;
        goto B40;

    B39:
        UnresolvedCall();
        if (x26 != 0) goto B43;

    B40:
        if (w9 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B43:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        if (x27 != 0) goto B49;
        if (w9 != 0) goto B48;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B49:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.LastOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        Multiplay.MultiLiveUtility.CalcComboCountWhileFeverBegin(/* … */);
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        if (x26 != 0) goto B55;
        if (w9 != 0) goto B54;
        UnresolvedCall();

    B54:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B55:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        if (x24 != 0) goto B61;
        if (w9 != 0) goto B60;
        UnresolvedCall();

    B60:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B61:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Max(/* … */);
        System.Linq.Enumerable.Min(/* … */);
        if (w8 != 0) goto B63;
        UnresolvedCall();

    B63:
        Core.Live.ScoreLogic.Setup(/* … */);
        Core.Live.CheerfulCarnivalScoreLogic.UpdateLiveScore(/* … */);
        return;

    B64:
        UnresolvedCall();

    B65:
        UnresolvedCall();
    }

    public override void UpdateCombo(NoteBase note)
    {
        if (x1 == 0) goto B5;
        CallIndirect(x9);
        if (w0 == 0) goto B4;
        _ = Live.NoteBase.Result;
        // cmp w0, #6
        if (ArmCondition.LT) goto B4;

    B4:
        Core.Live.ScoreLogic.UpdateCombo(/* … */);
        TailCall(Sekai.Core.Live.CheerfulCarnivalScoreLogic.UpdateLiveScore);

    B5:
        UnresolvedCall();
    }

    private void UpdateFever()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B26;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        _ = Multiplay.MultiLivePartyInfo.MemberCount;
        if (x8 == 0) goto B27;
        if (x9 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (x24 == 0) goto B19;
        goto B11;

    B10:
        if (x8 == 0) goto B27;

    B11:
        // cmp x26, x8
        if (ArmCondition.GE) goto B21;
        // cmp x26, x8
        if (ArmCondition.HS) goto B28;
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0
        // ccmp w9, #0, #4, ne
        if (ArmCondition.EQ) goto B10;
        if (x8 == 0) goto B27;
        // cmp x26, x9
        if (ArmCondition.HS) goto B28;
        if (w10 == 0) goto B10;
        goto B10;

    B19:
        // cmp w8, #1
        if (ArmCondition.GE) goto B27;

    B21:
        Multiplay.MultiLiveUtility.GetFeverModeFrom(/* … */);
        if (x19 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LT) goto B26;

    B24:
        if (x0 == 0) goto B27;
        CallIndirect(x9);
        // cmp x23, x8
        if (ArmCondition.LT) goto B24;

    B26:
        return;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
    }

    private void UpdateLiveScore(int addScore = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B11;
        // cmp w8, w9
        if (ArmCondition.HS) goto B12;
        UnresolvedCall();
        CallIndirect(x9);
        Core.Live.CheerfulCarnivalScoreLogic.UpdateFever(/* … */);
        if (x23 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B8:
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        // cmp x24, x8
        if (ArmCondition.LT) goto B8;

    B10:
        return;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    public override void UpdateNoteResult(NoteBase note)
    {
        Core.Live.ScoreLogic.UpdateNoteResult(/* … */);
        if (x20 == 0) goto B6;
        if (x8 == 0) goto B6;
        // cmp w10, w11
        if (ArmCondition.NE) goto B5;
        System.Single.Equals(/* … */);
        if (w0 == 0) goto B5;
        CP.SystemUtility.SafeCallback(/* … */);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void UpdatePlayerLiveInfo(string userId, PlayerLiveInfoPayload playerLiveInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B14;
        if (x8 == 0) goto B29;
        // cmp w10, w9
        if (ArmCondition.HS) goto B28;
        // cmp w10, w9
        if (ArmCondition.HS) goto B28;
        // cmp w11, w12
        // cmp w10, w9
        if (ArmCondition.HS) goto B28;
        // cmp w10, w9
        if (ArmCondition.HS) goto B28;
        // cmp w11, w12
        // cmp w10, w9
        if (ArmCondition.HS) goto B28;
        // fcmp s0, s1
        // cmp w11, w12
        // cmp w10, w9
        if (ArmCondition.HS) goto B28;
        // cmp w11, w12
        // cmp w10, w9
        if (ArmCondition.HS) goto B28;
        if (w11 == 0) goto B25;

    B13:
        goto B26;

    B14:
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B27;
        if (x8 == 0) goto B29;
        // cmp w10, w9
        if (ArmCondition.HS) goto B28;
        // cmp w10, w9
        if (ArmCondition.HS) goto B28;
        // cmp w11, w12
        // cmp w10, w9
        if (ArmCondition.HS) goto B28;
        // cmp w10, w9
        if (ArmCondition.HS) goto B28;
        // cmp w11, w12
        // cmp w10, w9
        if (ArmCondition.HS) goto B28;
        // fcmp s0, s1
        // cmp w11, w12
        // cmp w10, w9
        if (ArmCondition.HS) goto B28;
        // cmp w11, w12
        // cmp w10, w9
        if (ArmCondition.HS) goto B28;
        if (w11 != 0) goto B13;

    B25:
        // cmp w11, #1

    B26:

    B27:
        Core.Live.CheerfulCarnivalScoreLogic.UpdateLiveScore(/* … */);
        return;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
    }

    public void UpdatePraiseScore(string userId, int addScore, int count, float time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B10;
        Core.Live.CheerfulCarnivalScoreLogic.UpdateLiveScore(/* … */);
        if (x21 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;

    B7:
        if (x0 == 0) goto B18;
        CallIndirect(x9);
        // cmp x22, x8
        if (ArmCondition.LT) goto B7;
        goto B17;

    B10:
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B17;
        if (x21 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;

    B15:
        if (x0 == 0) goto B18;
        CallIndirect(x9);
        // cmp x22, x8
        if (ArmCondition.LT) goto B15;

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    protected override void UpdateScoreRank()
    {
        if (x8 == 0) goto B21;
        // cmp w9, #1
        if (ArmCondition.LT) goto B4;
        // cmp x10, #2
        if (ArmCondition.HS) goto B5;
        goto B8;

    B4:
        goto B10;

    B5:

    B6:
        if (ArmCondition.NE) goto B6;
        if (x12 == 0) goto B10;

    B8:

    B9:
        if (ArmCondition.NE) goto B9;

    B10:
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        // cmp w9, w10
        if (ArmCondition.GE) goto B17;
        // cmp w9, w10
        if (ArmCondition.GE) goto B18;
        // cmp w9, w10
        if (ArmCondition.GE) goto B19;
        // cmp w9, w8
        if (ArmCondition.GE) goto B20;
        return;

    B17:
        return;

    B18:
        return;

    B19:
        return;

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    public FeverMode get_FeverMode()
    {
        return Result();
    }

    public LiveScore[] get_OpponentPartyScores()
    {
        return Result();
    }

    public LiveScore[] get_OwnPartyScores()
    {
        return Result();
    }

    private void set_FeverMode(FeverMode value)
    {
        return;
    }

}
