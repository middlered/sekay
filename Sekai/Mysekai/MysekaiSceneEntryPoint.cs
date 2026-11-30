// Sekai.Mysekai.MysekaiSceneEntryPoint
namespace Sekai.Mysekai;

class MysekaiSceneEntryPoint
{
    public MysekaiSceneEntryPoint()
    {
        TailCall(Sekai.SceneEntryPoint..ctor);
    }

    protected override void Start()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        SceneEntryPoint.Start(/* … */);
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.Core.Rendering.RenderConfig.ApplyMysekaiRP);

    B3:
        UnresolvedCall();
        SceneEntryPoint.Start(/* … */);
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.Core.Rendering.RenderConfig.ApplyMysekaiRP);
    }

}
