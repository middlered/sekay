// Sekai.Extensions.Texture2DExtensions
namespace Sekai.Extensions;

class Texture2DExtensions
{
    public static Texture2D CreateDeepCopy(Texture2D source)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        CallIndirect(x9);
        CallIndirect(x9);
        UnityEngine.RenderTexture.GetTemporary(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Graphics.Blit(/* … */);
        _ = UnityEngine.RenderTexture.active;
        UnityEngine.RenderTexture.set_active(/* … */);
        CallIndirect(x9);
        CallIndirect(x9);
        _ = UnityEngine.Texture2D.format;
        _ = UnityEngine.Texture.mipmapCount;
        UnresolvedCall();
        // cmp w25, #1
        CallConstructor<UnityEngine.Texture2D>(/* … */);
        if (x19 == 0) goto B8;
        CallIndirect(x9);
        CallIndirect(x9);
        if (x20 == 0) goto B8;
        UnityEngine.Texture2D.ReadPixels(/* … */);
        UnityEngine.Texture2D.Apply(/* … */);
        UnityEngine.RenderTexture.set_active(/* … */);
        UnityEngine.RenderTexture.ReleaseTemporary(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    public static string EncodeToBase64(Texture2D source)
    {
        UnityEngine.ImageConversion.EncodeToJPG(/* … */);
        TailCall(CP.Base64Utility.Encode);
    }

}
