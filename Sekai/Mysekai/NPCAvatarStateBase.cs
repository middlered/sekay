// Sekai.Mysekai.NPCAvatarStateBase
namespace Sekai.Mysekai;

class NPCAvatarStateBase
{
    protected NPCAvatarStateBase(NPCAvatarPresenter presenter, NPCAvatarModel model, CancellationToken ct)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void End()
    {
        TailJumpIndirect(x2);
    }

    public void Enter()
    {
        TailJumpIndirect(x2);
    }

    public void SetObjectiveCt(CancellationToken ct)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        UnresolvedCall();
        return;
    }

    private void UpdateElapsedTime()
    {
        // fcmp s8, s0
        if (ArmCondition.PL) goto B2;
        _ = UnityEngine.Time.deltaTime;

    B2:
        return;
    }

    public void UpdateState()
    {
        // fcmp s8, s0
        if (ArmCondition.PL) goto B2;
        _ = UnityEngine.Time.deltaTime;

    B2:
        TailJumpIndirect(x2);
    }

    protected float get_ElapsedTime()
    {
        return Result();
    }

    private void set_ElapsedTime(float value)
    {
        return;
    }

}
