// Sekai.Mysekai.NPCAvatarSomeCharacterCommunicationState
namespace Sekai.Mysekai;

class NPCAvatarSomeCharacterCommunicationState
{
    public NPCAvatarSomeCharacterCommunicationState(NPCAvatarPresenter presenter, NPCAvatarModel model, CancellationToken ct)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    protected override void OnEnd()
    {
        if (x0 == 0) goto B6;
        Mysekai.NPCAvatarPresenter.ChangeNpcAvatarSomeCharacterCommunicationStateType(/* … */);
        if (x0 == 0) goto B6;
        Mysekai.NPCAvatarPresenter.EndSomeCharacterCommunication(/* … */);
        if (x0 == 0) goto B5;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B5;
        TailCall(System.Threading.CancellationTokenSource.Dispose);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    protected override void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        Mysekai.NPCAvatarPresenter.ChangeNpcAvatarSomeCharacterCommunicationStateType(/* … */);
        if (x0 == 0) goto B7;
        Mysekai.NPCAvatarPresenter.Stop(/* … */);
        if (x0 == 0) goto B7;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x19 == 0) goto B7;
        Mysekai.NPCAvatarPresenter.PlaySomeCharacterCommunication(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B7:
        UnresolvedCall();
    }

    protected override void OnUpdateState()
    {
        return;
    }

    public override bool get_CanIntercept()
    {
        return Result();
    }

    public override NPCActionStateType get_CurrentActionStateType()
    {
        return Result();
    }

}
