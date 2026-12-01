// Sekai.Mysekai.NPCUpperStateBase
namespace Sekai.Mysekai;

class NPCUpperStateBase
{
    protected NPCUpperStateBase(NPCAvatarPresenter presenter, NPCAvatarModel model)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void Enter()
    {
        TailJumpIndirect(x2);
    }

    public void Exit()
    {
        TailJumpIndirect(x2);
    }

    public void Update()
    {
        _ = UnityEngine.Time.deltaTime;
        TailJumpIndirect(x2);
    }

    public bool get_CanBeRecruited()
    {
        return Result();
    }

    public virtual bool get_CanInterrupt()
    {
        return Result();
    }

    public bool get_IsComplete()
    {
        return Result();
    }

    public void set_CanBeRecruited(bool value)
    {
        return;
    }

    protected void set_IsComplete(bool value)
    {
        return;
    }

}
