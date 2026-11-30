// Sekai.Core.ProgressiveShaderPreloader
namespace Sekai.Core;

class ProgressiveShaderPreloader
{
    public ProgressiveShaderPreloader()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Destroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (w8 == 0) goto B4;
        TailCall(UnityEngine.Object.Destroy);

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);
    }

    private void Setup(ShaderVariantCollection s, int preloadCount)
    {
        UnresolvedCall();
        return;
    }

    private void Update()
    {
        if (x0 == 0) goto B4;
        UnityEngine.ShaderVariantCollection.WarmUpProgressively(/* … */);
        if (w0 == 0) goto B3;

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public static ProgressiveShaderPreloader WarmupShaderVariant(ShaderVariantCollection s, int variantCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x21 == 0) goto B5;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

}
