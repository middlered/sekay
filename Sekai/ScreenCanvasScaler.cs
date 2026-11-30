// Sekai.ScreenCanvasScaler
namespace Sekai;

class ScreenCanvasScaler
{
    public ScreenCanvasScaler()
    {
        TailCall(UnityEngine.UI.CanvasScaler..ctor);
    }

    public void ForceUpdate()
    {
        CallIndirect(x9);
        TailJumpIndirect(x2);
    }

}
