// Sekai.Mysekai.NpcAvatarMainSomeCharacterCommunicationObjective
namespace Sekai.Mysekai;

class NpcAvatarMainSomeCharacterCommunicationObjective
{
    public NpcAvatarMainSomeCharacterCommunicationObjective(NPCBehaviourReferences reference)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Mysekai.NPCObjectiveBase..ctor);
    }

    public override UniTask ExecuteAsync()
    {
        // Async MoveNext: 1196 bytes, 79 blocks, 29 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.AvatarDataStore.FindNPC x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ForceUpdateObjective x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetImmediatelyExecuteNextObjective x1
        // Async call: Sekai.Mysekai.NPCAvatarSomeCharacterCommunicationExecutor.ExecuteAsync x1
        // Async call: Sekai.Mysekai.NPCAvatarSomeCharacterCommunicationExecutor.HasNearCharacter x1
        // Generated implementations: 2, 1208 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnCancel()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.NPCAvatarStateMachine.ChangeStatus);

    B3:
        return;
    }

    protected override void OnDispose()
    {
        return;
    }

    protected override bool get_CanCancel()
    {
        return Result();
    }

    public override string get_ObjectiveName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

}
