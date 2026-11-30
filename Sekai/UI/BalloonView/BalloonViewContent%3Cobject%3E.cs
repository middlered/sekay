// Sekai.UI.BalloonView.BalloonViewContent<object>
namespace Sekai.UI.BalloonView;

class BalloonViewContent<object>
{
    protected BalloonViewContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetData(T data)
    {
        TailCall(Unresolved);
    }

    public virtual void Setup()
    {
        TailJumpIndirect(x2);
    }

}
