// Sekai.Mysekai.NPCLowerStateBase
namespace Sekai.Mysekai;

class NPCLowerStateBase
{
    protected NPCLowerStateBase(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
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

    public virtual void OnPresenterStateChanged(NPCActionStateType stateType)
    {
        return;
    }

    public void Update()
    {
        _ = UnityEngine.Time.deltaTime;
        TailJumpIndirect(x2);
    }

    public virtual bool get_BlocksPhotoShotCapture()
    {
        return Result();
    }

    public virtual bool get_CanBeRecruited()
    {
        return Result();
    }

    public virtual bool get_CanInterrupt()
    {
        return Result();
    }

    public float get_ElapsedTime()
    {
        return Result();
    }

    public bool get_IsComplete()
    {
        return Result();
    }

    public virtual bool get_IsMultiCharacterAction()
    {
        return Result();
    }

    protected void set_IsComplete(bool value)
    {
        return;
    }

}
