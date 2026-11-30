// Sekai.Mysekai.NPCAvatarFixtureActionIdleState
namespace Sekai.Mysekai;

class NPCAvatarFixtureActionIdleState
{
    public NPCAvatarFixtureActionIdleState(NPCAvatarPresenter presenter, NPCAvatarModel model, CancellationToken ct)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    protected override void OnEnd()
    {
        // Generated implementations: 1, 152 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B5;
        Mysekai.NPCAvatarPresenter.SetNavMesh(/* … */);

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
        if (x0 == 0) goto B4;
        Mysekai.NPCAvatarPresenter.ChangeAnimation(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B4:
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
