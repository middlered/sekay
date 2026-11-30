// Sekai.LaneView
namespace Sekai;

class LaneView
{
    public LaneView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(LiveSettingData liveSetting)
    {
        if (x1 == 0) goto B6;
        if (x0 == 0) goto B6;
        UnityEngine.SpriteRenderer.set_color(/* … */);
        if (x0 == 0) goto B6;
        // fcmp s8, #0.0
        UnityEngine.Renderer.set_enabled(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.Renderer.set_enabled(/* … */);
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.Renderer.set_enabled);

    B6:
        UnresolvedCall();
    }

}
