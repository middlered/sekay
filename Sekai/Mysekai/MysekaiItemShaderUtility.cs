// Sekai.Mysekai.MysekaiItemShaderUtility
namespace Sekai.Mysekai;

class MysekaiItemShaderUtility
{
    public static void DisableRamp(Material material)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B2:
        if (w8 == 0) goto B9;

    B3:
        if (x19 == 0) goto B10;

    B4:
        UnityEngine.Material.SetTexture(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Material.SetInt(/* … */);
        TailCall(UnityEngine.Material.DisableKeyword);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B9:
        UnresolvedCall();
        if (x19 != 0) goto B4;

    B10:
        UnresolvedCall();
    }

    public static void EnableRamp(Material material, Texture2D texture)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B2:
        if (w8 == 0) goto B9;

    B3:
        if (x19 == 0) goto B10;

    B4:
        UnityEngine.Material.SetTexture(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Material.SetInt(/* … */);
        TailCall(UnityEngine.Material.EnableKeyword);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B9:
        UnresolvedCall();
        if (x19 != 0) goto B4;

    B10:
        UnresolvedCall();
    }

    private static void SetRampTexture(Material material, Texture2D texture)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 == 0) goto B6;

    B3:
        TailCall(UnityEngine.Material.SetTexture);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

}
