// Sekai.Core.Live.MultiScoreLogic
namespace Sekai.Core.Live;

class MultiScoreLogic
{
    public MultiScoreLogic(LiveBundleBuildData data, bool isTournamentScoreCalculate)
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
        Multiplay.MultiLiveUtility.GetFeverModeParameter(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return Result();

    B7:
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
        Core.Live.MultiScoreLogic.CalculateTechnicalAddScore(/* … */);
        if (w8 == 0) goto B18;
        if (w8 == 0) goto B19;

    B3:
        // fcmp s0, s1

    B4:
        if (w8 == 0) goto B8;
        if (w8 == 0) goto B9;

    B6:
        // fcmp s0, s1
        if (w8 != 0) goto B12;
        goto B11;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        // fcmp s0, s1
        if (w8 == 0) goto B20;
        if (w8 != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        // fcmp s0, s1
        Core.Live.MultiScoreLogic.UpdateMultiLiveScore(/* … */);
        if (x21 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;

    B15:
        if (x0 == 0) goto B22;
        CallIndirect(x9);
        // cmp x22, x8
        if (ArmCondition.LT) goto B15;

    B17:
        return;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B19:
        UnresolvedCall();
        goto B3;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B12;
        goto B11;

    B22:
        UnresolvedCall();
    }

    private float CalculateTechnicalAddScore(INote note)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B13;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0
        return Result();

    B13:
        UnresolvedCall();
    }

    public override void Damage(INote noteInfo)
    {
        Core.Live.ScoreLogic.Damage(/* … */);
        TailCall(Sekai.Core.Live.MultiScoreLogic.UpdateMultiLiveScore);
    }

    public override void ExcuteEvent(EventBase eventInfo)
    {
        if (w8 == 0) goto B2;
        return;

    B2:
        TailCall(Sekai.Multiplay.MultiLiveUtility.ExecuteFeverEventProcess);
    }

    private int GetScoreValueFrom(NoteResult result)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0
        return Result();

    B4:
        UnresolvedCall();
    }

    public override void LifeRecovery(int recoveryValue)
    {
        if (x8 == 0) goto B12;
        if (w8 == 0) goto B3;

    B2:
        TailCall(Sekai.Core.Live.MultiScoreLogic.UpdateMultiLiveScore);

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
        if (w8 != 0) goto B43;
        if (w8 == 0) goto B6;
        // cmp w8, w9
        if (ArmCondition.GT) goto B7;
        goto B43;

    B6:
        UnresolvedCall();
        // cmp w8, w9
        if (ArmCondition.LE) goto B43;

    B7:
        // fcmp s0, s8
        if (ArmCondition.GT) goto B43;
        if (x21 == 0) goto B32;
        UnresolvedCall();
        if (w0 == 0) goto B12;
        // cmp w2, #1
        if (ArmCondition.LT) goto B13;
        System.Array.Clear(/* … */);
        goto B13;

    B12:

    B13:
        if (x8 == 0) goto B32;
        goto B17;

    B15:
        UnresolvedCall();

    B16:
        if (x8 == 0) goto B32;

    B17:
        // cmp x22, x9
        if (ArmCondition.GE) goto B24;
        // cmp w25, #1
        if (ArmCondition.LT) goto B16;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        // fcmp s1, s0
        if (ArmCondition.PL) goto B16;
        if (x0 != 0) goto B15;
        goto B32;

    B24:
        if (x8 == 0) goto B32;
        if (w8 == 0) goto B43;
        if (x0 == 0) goto B32;

    B28:
        // cmp w21, w8
        if (ArmCondition.GE) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 != 0) goto B33;
        if (x0 != 0) goto B28;

    B32:
        UnresolvedCall();

    B33:
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        if (x0 == 0) goto B32;
        UnresolvedCall();
        if (w8 == 0) goto B44;
        if (w8 == 0) goto B45;

    B38:
        if (w8 == 0) goto B46;

    B39:
        // fcmp s0, s1
        if (x9 == 0) goto B32;
        if (x9 == 0) goto B32;
        // cmp w22, w10
        if (ArmCondition.HS) goto B47;
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B43:
        return;

    B44:
        UnresolvedCall();
        if (w8 != 0) goto B38;

    B45:
        UnresolvedCall();
        if (w8 != 0) goto B39;

    B46:
        UnresolvedCall();
        goto B39;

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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B63;
        if (x8 == 0) goto B63;
        if (x8 == 0) goto B63;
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
        goto B63;

    B10:
        UnresolvedCall();
        if (x8 != 0) goto B14;
        goto B63;

    B12:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B8;

    B13:
        UnresolvedCall();
        if (x8 == 0) goto B63;

    B14:
        UnresolvedCall();
        if (x8 == 0) goto B63;
        UnresolvedCall();
        if (x8 == 0) goto B63;
        _ = MultiLive.LiveMultiLiveController.Instance;
        if (x27 == 0) goto B63;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B35;
        goto B20;

    B19:
        // cmp x28, x8
        if (ArmCondition.GE) goto B35;

    B20:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;
        // cmp x28, x8
        if (ArmCondition.HS) goto B64;
        if (x0 == 0) goto B63;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x25 == 0) goto B63;
        // cmp x28, x8
        if (ArmCondition.HS) goto B64;
        if (x0 == 0) goto B63;
        CP.Realtime.Room.GetPlayer(/* … */);
        // cmp x28, x9
        if (ArmCondition.HS) goto B64;
        if (x0 == 0) goto B63;
        // cmp x8, #0
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B29:
        if (x8 == 0) goto B63;
        if (x9 == 0) goto B63;
        // cmp x28, x10
        if (ArmCondition.HS) goto B64;
        if (w8 != 0) goto B19;
        if (x0 == 0) goto B63;
        UnresolvedCall();
        goto B19;

    B35:
        if (w8 == 0) goto B38;
        if (x25 != 0) goto B42;
        goto B39;

    B38:
        UnresolvedCall();
        if (x25 != 0) goto B42;

    B39:
        if (w9 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B42:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        if (x26 != 0) goto B48;
        if (w9 != 0) goto B47;
        UnresolvedCall();

    B47:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B48:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.LastOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        Multiplay.MultiLiveUtility.CalcComboCountWhileFeverBegin(/* … */);
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        if (x26 != 0) goto B54;
        if (w9 != 0) goto B53;
        UnresolvedCall();

    B53:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B54:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B56;
        UnresolvedCall();

    B56:
        if (x24 != 0) goto B60;
        if (w9 != 0) goto B59;
        UnresolvedCall();

    B59:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B60:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Max(/* … */);
        System.Linq.Enumerable.Min(/* … */);
        if (w8 != 0) goto B62;
        UnresolvedCall();

    B62:
        Core.Live.ScoreLogic.Setup(/* … */);
        Core.Live.MultiScoreLogic.UpdateMultiLiveScore(/* … */);
        return;

    B63:
        UnresolvedCall();

    B64:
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
        TailCall(Sekai.Core.Live.MultiScoreLogic.UpdateMultiLiveScore);

    B5:
        UnresolvedCall();
    }

    private void UpdateFever()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B4;

    B3:
        return;

    B4:
        if (w8 == 0) goto B3;
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        _ = Multiplay.MultiLivePartyInfo.MemberCount;
        if (x9 == 0) goto B28;
        if (x8 == 0) goto B28;
        if (x24 == 0) goto B20;
        goto B12;

    B11:
        if (x8 == 0) goto B28;

    B12:
        // cmp x26, x8
        if (ArmCondition.GE) goto B22;
        // cmp x26, x8
        if (ArmCondition.HS) goto B29;
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0
        // ccmp w9, #0, #4, ne
        if (ArmCondition.EQ) goto B11;
        if (x8 == 0) goto B28;
        // cmp x26, x9
        if (ArmCondition.HS) goto B29;
        if (w10 == 0) goto B11;
        goto B11;

    B20:
        // cmp w8, #1
        if (ArmCondition.GE) goto B28;

    B22:
        Multiplay.MultiLiveUtility.GetFeverModeFrom(/* … */);
        if (x19 == 0) goto B3;
        // cmp w8, #1
        if (ArmCondition.LT) goto B3;

    B25:
        if (x0 == 0) goto B28;
        CallIndirect(x9);
        // cmp x23, x8
        if (ArmCondition.LT) goto B25;
        goto B3;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
    }

    private void UpdateMultiLiveScore(int addScore = 0)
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
        Core.Live.MultiScoreLogic.UpdateFever(/* … */);
        if (x22 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B8:
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        // cmp x23, x8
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
        if (x8 == 0) goto B5;
        if (x20 == 0) goto B6;
        // cmp w9, w10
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
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x9 == 0) goto B9;
        // cmp w8, w10
        if (ArmCondition.HS) goto B10;
        // cmp w11, w12
        // cmp w11, w12
        // fcmp s0, s1
        // cmp w12, w11
        // cmp w13, w11
        if (w11 == 0) goto B7;
        goto B8;

    B7:
        // cmp w11, #1

    B8:
        // cmp w9, w10
        Core.Live.MultiScoreLogic.UpdateMultiLiveScore(/* … */);
        return;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    public void UpdatePraiseScore(string userId, int addScore, int count, float time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Core.Live.MultiScoreLogic.UpdateMultiLiveScore(/* … */);
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B6:
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        // cmp x22, x8
        if (ArmCondition.LT) goto B6;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    protected override void UpdateScoreRank()
    {
        if (x8 == 0) goto B20;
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
        if (x8 == 0) goto B20;
        // cmp w9, w10
        if (ArmCondition.GE) goto B16;
        // cmp w9, w10
        if (ArmCondition.GE) goto B17;
        // cmp w9, w10
        if (ArmCondition.GE) goto B18;
        // cmp w9, w8
        if (ArmCondition.GE) goto B19;
        return;

    B16:
        return;

    B17:
        return;

    B18:
        return;

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    public FeverMode get_FeverMode()
    {
        return Result();
    }

    public LiveScore[] get_MultiScores()
    {
        return Result();
    }

    public PlayerLiveInfoPayload get_PlayerLiveInfoPayload()
    {
        return Result();
    }

    public int get_TechnicalScore()
    {
        if (w8 == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        // fcmp s0, s1
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        goto B2;
    }

    private void set_FeverMode(FeverMode value)
    {
        return;
    }

}
