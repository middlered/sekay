// Sekai.Mysekai.MysekaiColorUtility
namespace Sekai.Mysekai;

class MysekaiColorUtility
{
    private static Color GammaToLinearSpace(Color color)
    {
        UnityEngine.Mathf.GammaToLinearSpace(/* … */);
        UnityEngine.Mathf.GammaToLinearSpace(/* … */);
        UnityEngine.Mathf.GammaToLinearSpace(/* … */);
        return Result();
    }

    public static Color Lerp(Color a, Color b, float t)
    {
        _ = UnityEngine.QualitySettings.activeColorSpace;
        if (w0 == 0) goto B2;
        // fcmp s9, s0
        // fcmp s9, #0.0
        goto B3;

    B2:
        UnityEngine.Mathf.GammaToLinearSpace(/* … */);
        UnityEngine.Mathf.GammaToLinearSpace(/* … */);
        UnityEngine.Mathf.GammaToLinearSpace(/* … */);
        UnityEngine.Mathf.GammaToLinearSpace(/* … */);
        UnityEngine.Mathf.GammaToLinearSpace(/* … */);
        UnityEngine.Mathf.GammaToLinearSpace(/* … */);
        // fcmp s9, s1
        // fcmp s9, #0.0
        UnityEngine.Mathf.LinearToGammaSpace(/* … */);
        UnityEngine.Mathf.LinearToGammaSpace(/* … */);
        UnityEngine.Mathf.LinearToGammaSpace(/* … */);

    B3:
        return Result();
    }

    private static Color LinearToGammaSpace(Color color)
    {
        UnityEngine.Mathf.LinearToGammaSpace(/* … */);
        UnityEngine.Mathf.LinearToGammaSpace(/* … */);
        UnityEngine.Mathf.LinearToGammaSpace(/* … */);
        return Result();
    }

}
