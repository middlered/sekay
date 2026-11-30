// Sekai.Rendering.SekaiMusicItemRendererFeature
namespace Sekai.Rendering;

class SekaiMusicItemRendererFeature
{
    public SekaiMusicItemRendererFeature()
    {
        TailCall(Sekai.Rendering.SekaiDrawObjectsRendererFeature..ctor);
    }

    private void AddMusicItemPasses<T>(T renderer)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Rendering.SekaiMusicItemSettings.ExistTransparentMusicItem(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Rendering.SekaiMusicItemSettings.ExistTransparentMusicItem(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (x20 == 0) goto B8;
        Rendering.SekaiDrawObjectsRendererFeature.EnqueuePasses(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Rendering.SekaiMusicItemRendererFeature.AddMusicItemPasses<object>);
    }

}
