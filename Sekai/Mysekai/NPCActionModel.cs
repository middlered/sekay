// Sekai.Mysekai.NPCActionModel
namespace Sekai.Mysekai;

class NPCActionModel
{
    public NPCActionModel()
    {
        TailCall(System.Object..ctor);
    }

    public bool ClearTalkReservationIfMatch(long planId)
    {
        if (x8 == 0) goto B3;
        // cmp x8, x1
        if (ArmCondition.NE) goto B3;
        UnresolvedCall();
        return Result();

    B3:
        return Result();
    }

    public List<NPCAvatarPresenter> ConsumePendingRecruitedSubCharacters()
    {
        UnresolvedCall();
        return Result();
    }

    public NPCTalkReservationPlan ConsumePendingReservationPlan()
    {
        UnresolvedCall();
        return Result();
    }

    public NPCAvatarAITalkData ConsumePendingTalkData()
    {
        UnresolvedCall();
        return Result();
    }

    public bool ConsumeSkipNextRest()
    {
        return Result();
    }

    public NPCTalkReservation ConsumeTalkReservation()
    {
        UnresolvedCall();
        return Result();
    }

    public void DecrementAnimationChanging()
    {
        if (ArmCondition.LT) goto B2;

    B2:
        return;
    }

    public void DecrementRotating()
    {
        if (ArmCondition.LT) goto B2;

    B2:
        return;
    }

    public void DissolvePendingRecruitedSubCharacters(string reason)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B4;
        Mysekai.NPCTalkReservationUtility.ClearReservations(/* … */);
        if (x0 == 0) goto B18;

    B4:
        UnresolvedCall();
        if (x20 == 0) goto B17;
        if (w8 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        Mysekai.NPCHFSMController.ForceInterrupt(/* … */);
        goto B7;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
        goto B20;
        goto B20;

    B20:
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B17;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void IncrementAnimationChanging()
    {
        return;
    }

    public void IncrementRotating()
    {
        return;
    }

    public void SetLastActionFixture(FixtureController fixture)
    {
        TailCall(Unresolved);
    }

    public void SetLastSomeCharacterCommunicationTime(float time)
    {
        return;
    }

    public void SetLastTweetCompletedTime(float time)
    {
        return;
    }

    public void SetPendingRecruitedSubCharacters(List<NPCAvatarPresenter> subCharacters)
    {
        TailCall(Unresolved);
    }

    public void SetPendingReservationPlan(NPCTalkReservationPlan plan)
    {
        TailCall(Unresolved);
    }

    public void SetPendingTalkData(NPCAvatarAITalkData talkData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;
        Mysekai.NPCActionModel.DissolvePendingRecruitedSubCharacters(/* … */);

    B5:
        TailCall(Unresolved);
    }

    public void SetSkipNextRest(bool skip)
    {
        return;
    }

    public void SetTargetFixture(FixtureController fixture)
    {
        TailCall(Unresolved);
    }

    public void SetTweetId(int id)
    {
        return;
    }

    public bool TrySetTalkReservation(NPCTalkReservation reservation)
    {
        if (x1 == 0) goto B2;
        if (x8 == 0) goto B3;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        return Result();
    }

    public void UpdateStateType(NPCActionStateType stateType)
    {
        // cmp w8, w1
        // ccmp w8, #8, #4, ne
        if (ArmCondition.EQ) goto B2;

    B2:
        return;
    }

    public NPCActionStateType get_BeforeStateType()
    {
        return Result();
    }

    public NPCActionStateType get_CurrentStateType()
    {
        return Result();
    }

    public bool get_IsAnimationChanging()
    {
        // cmp w8, #0
        return Result();
    }

    public bool get_IsRotating()
    {
        // cmp w8, #0
        return Result();
    }

    public FixtureController get_LastActionFixture()
    {
        return Result();
    }

    public float get_LastSomeCharacterCommunicationTime()
    {
        return Result();
    }

    public float get_LastTweetCompletedTime()
    {
        return Result();
    }

    public List<NPCAvatarPresenter> get_PendingRecruitedSubCharacters()
    {
        return Result();
    }

    public NPCTalkReservationPlan get_PendingReservationPlan()
    {
        return Result();
    }

    public NPCAvatarAITalkData get_PendingTalkData()
    {
        return Result();
    }

    public bool get_SkipNextRest()
    {
        return Result();
    }

    public NPCTalkReservation get_TalkReservation()
    {
        return Result();
    }

    public FixtureController get_TargetFixture()
    {
        return Result();
    }

    public int get_TweetId()
    {
        return Result();
    }

    private void set_BeforeStateType(NPCActionStateType value)
    {
        return;
    }

    private void set_CurrentStateType(NPCActionStateType value)
    {
        return;
    }

    private void set_LastActionFixture(FixtureController value)
    {
        TailCall(Unresolved);
    }

    private void set_LastSomeCharacterCommunicationTime(float value)
    {
        return;
    }

    private void set_LastTweetCompletedTime(float value)
    {
        return;
    }

    private void set_PendingRecruitedSubCharacters(List<NPCAvatarPresenter> value)
    {
        TailCall(Unresolved);
    }

    private void set_PendingReservationPlan(NPCTalkReservationPlan value)
    {
        TailCall(Unresolved);
    }

    private void set_PendingTalkData(NPCAvatarAITalkData value)
    {
        TailCall(Unresolved);
    }

    private void set_SkipNextRest(bool value)
    {
        return;
    }

    private void set_TalkReservation(NPCTalkReservation value)
    {
        TailCall(Unresolved);
    }

    private void set_TargetFixture(FixtureController value)
    {
        TailCall(Unresolved);
    }

    private void set_TweetId(int value)
    {
        return;
    }

}
