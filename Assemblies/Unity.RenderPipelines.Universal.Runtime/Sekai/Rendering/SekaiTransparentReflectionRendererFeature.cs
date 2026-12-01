// Sekai.Rendering.SekaiTransparentReflectionRendererFeature
namespace Sekai.Rendering;

class SekaiTransparentReflectionRendererFeature
{
    public SekaiTransparentReflectionRendererFeature()
    {
        TailCall(Sekai.Rendering.SekaiDrawObjectsRendererFeature..ctor);
    }

    public void AddMusicItemReflectionPasses<T>(T renderer)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        SekaiCharacterReflectionOffSettings.ExistCharacterReflection(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        SekaiCharacterReflectionOffSettings.ExistCharacterReflection(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B7:
        if (w8 == 0) goto B22;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B3;
        goto B14;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B14:
        _ = Rendering.PlanarReflectionPass.Instance;
        if (x0 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        if (x20 == 0) goto B18;
        Rendering.SekaiDrawObjectsRendererFeature.EnqueuePasses(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Rendering.SekaiTransparentReflectionRendererFeature.AddMusicItemReflectionPasses<object>);
    }

}
