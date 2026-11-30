// Sekai.Mysekai.NPCBehaviourReferences
namespace Sekai.Mysekai;

class NPCBehaviourReferences
{
    public NPCBehaviourReferences(NPCAvatarModel model, Transform transform, NPCAvatarStateMachine stateMachine)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public NPCAvatarModel get_Model()
    {
        return Result();
    }

    public Vector3 get_Position()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.get_position);

    B2:
        UnresolvedCall();
    }

    public NPCAvatarStateMachine get_StateMachine()
    {
        return Result();
    }

    private void set_Model(NPCAvatarModel value)
    {
        TailCall(Unresolved);
    }

    private void set_StateMachine(NPCAvatarStateMachine value)
    {
        TailCall(Unresolved);
    }

}
