// Sekai.Mysekai.MainCommunicationLowerState
namespace Sekai.Mysekai;

class MainCommunicationLowerState
{
    public MainCommunicationLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Mysekai.NPCLowerStateBase..ctor);
    }

    protected override void OnEnter()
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
        if (x20 == 0) goto B77;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 != 0) goto B10;
        goto B77;

    B9:
        CallIndirect(x8);
        if (w0 == 0) goto B77;

    B10:
        if (x20 == 0) goto B82;
        UnresolvedCall();
        if (w0 == 0) goto B14;
        // cmp w2, #1
        if (ArmCondition.LT) goto B15;
        System.Array.Clear(/* … */);
        goto B15;

    B14:

    B15:
        if (x20 == 0) goto B82;
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        goto B22;

    B21:

    B22:
        CallIndirect(x8);
        if (x0 == 0) goto B78;
        goto B25;

    B24:
        if (x20 == 0) goto B78;

    B25:
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        goto B31;

    B30:

    B31:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        if (x20 == 0) goto B80;
        if (x9 == 0) goto B37;

    B35:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B35;

    B37:
        UnresolvedCall();
        goto B39;

    B38:

    B39:
        CallIndirect(x8);
        if (x0 == 0) goto B79;
        if (x0 == 0) goto B24;
        _ = Mysekai.NPCHFSMController.CanBeRecruited;
        if ((w0 & (1UL << 0)) == 0) goto B24;
        Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        UnresolvedCall();
        CallConstructor<Mysekai.SubCommunicationLowerState>(/* … */);
        if (x0 == 0) goto B83;
        Mysekai.NPCHFSMController.ForceTransitionToLower(/* … */);
        if (x0 == 0) goto B84;
        UnresolvedCall();
        goto B24;

    B46:
        if (x21 == 0) goto B54;

    B47:
        if (x9 == 0) goto B51;

    B49:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B52;
        if (ArmCondition.NE) goto B49;

    B51:
        UnresolvedCall();
        goto B53;

    B52:

    B53:
        CallIndirect(x8);

    B54:
        if (x20 != 0) goto B103;
        // cmp w22, #6
        if (ArmCondition.EQ) goto B57;
        if (w22 != 0) goto B77;

    B57:
        if (x0 == 0) goto B82;
        Mysekai.NPCAvatarPresenter.ChangeStateTypeOnly(/* … */);
        if (x0 == 0) goto B82;
        Mysekai.NPCAvatarPresenter.Stop(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B82;
        UnresolvedCall();
        if (w8 != 0) goto B62;
        UnresolvedCall();

    B62:
        Mysekai.MysekaiTalkUtility.GetCenterPosition(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B63:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B73;
        if ((w9 & (1UL << 0)) != 0) goto B67;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B68;
        goto B69;

    B67:
        if ((w9 & (1UL << 0)) != 0) goto B69;

    B68:
        UnresolvedCall();

    B69:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B71;
        UnresolvedCall();

    B71:
        Mysekai.MysekaiUtility.GetRotateTime(/* … */);
        if (x20 == 0) goto B81;
        Mysekai.NPCAvatarPresenter.DoLookAtAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        goto B63;

    B73:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B74:
        if (x0 == 0) goto B82;
        Mysekai.NPCAvatarPresenter.ChangeNpcAvatarSomeCharacterCommunicationStateType(/* … */);
        if (x0 == 0) goto B82;
        Mysekai.NPCAvatarPresenter.PlaySomeCharacterCommunication(/* … */);

    B77:
        return;

    B78:
        UnresolvedCall();
        goto B85;

    B79:
        UnresolvedCall();
        goto B85;

    B80:
        UnresolvedCall();
        goto B85;

    B81:
        UnresolvedCall();
        goto B85;

    B82:
        UnresolvedCall();

    B83:
        UnresolvedCall();
        goto B85;

    B84:
        UnresolvedCall();

    B85:
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B101;
        goto B106;
        goto B106;
        goto B106;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B106;
        goto B106;
        goto B106;

    B101:
        // cmp w1, #1
        if (ArmCondition.NE) goto B104;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B74;

    B103:
        UnresolvedCall();

    B104:
        UnresolvedCall();
        goto B111;
        goto B106;

    B106:
        // cmp w1, #1
        if (ArmCondition.NE) goto B110;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B47;
        goto B54;

    B110:
        UnresolvedCall();

    B111:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B21;
        Mysekai.NPCAvatarPresenter.ChangeNpcAvatarSomeCharacterCommunicationStateType(/* … */);
        if (x0 == 0) goto B21;
        Mysekai.NPCAvatarPresenter.EndSomeCharacterCommunication(/* … */);
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Time.time;
        if (x20 == 0) goto B20;
        Mysekai.NPCAvatarPresenter.SetLastSomeCharacterCommunicationTime(/* … */);
        Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective(/* … */);
        goto B6;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        _ = UnityEngine.Time.time;
        if (x20 == 0) goto B21;
        Mysekai.NPCAvatarPresenter.SetLastSomeCharacterCommunicationTime(/* … */);
        if (x0 == 0) goto B21;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B19;
        Mysekai.NPCActionModel.SetSkipNextRest(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        goto B25;
        goto B25;
        goto B25;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnUpdate()
    {
        // cmp w8, #1
        if (ArmCondition.EQ) goto B7;
        if (w8 != 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = UnityEngine.Time.deltaTime;
        if (w8 == 0) goto B8;
        // fcmp s8, s0
        if (ArmCondition.PL) goto B9;

    B6:
        return;

    B7:
        return;

    B8:
        UnresolvedCall();
        // fcmp s8, s0
        if (ArmCondition.MI) goto B6;

    B9:
        return;
    }

    public void SetSubCharacters(IReadOnlyList<NPCAvatarPresenter> subCharacters)
    {
        TailCall(Unresolved);
    }

    private void UpdateCommunicating()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Time.deltaTime;
        if (w8 == 0) goto B5;
        // fcmp s8, s0
        if (ArmCondition.PL) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        // fcmp s8, s0
        if (ArmCondition.MI) goto B4;

    B6:
        return;
    }

    public override bool get_CanInterrupt()
    {
        return Result();
    }

    public override bool get_IsMultiCharacterAction()
    {
        return Result();
    }

}
