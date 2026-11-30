// Sekai.Mysekai.EditorSiteEnvironmentFactory
namespace Sekai.Mysekai;

class EditorSiteEnvironmentFactory
{
    public static EnvironmentShaderView CreateShaderView(Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x20 == 0) goto B6;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B6;
        UnityEngine.Transform.SetParent(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B6;
        Mysekai.MysekaiGraphicsConfigLoader.LoadFromResource(/* … */);
        UnresolvedCall();
        return Result();

    B6:
        UnresolvedCall();
    }

}
