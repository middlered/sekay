// Sekai.AnimationClipEvent
namespace Sekai;

class AnimationClipEvent
{
    public AnimationClipEvent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void OnAction(string str)
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    public Action<string> get_Callback()
    {
        return Result();
    }

    public void set_Callback(Action<string> value)
    {
        TailCall(Unresolved);
    }

}
