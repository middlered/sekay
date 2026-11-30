// Sekai.Mysekai.Environment.Extension.BlendExtension
namespace Sekai.Mysekai.Environment.Extension;

class BlendExtension
{
    public static Color BlendWith(Color self, Color overlay, float t)
    {
        TailCall(Sekai.Mysekai.MysekaiColorUtility.Lerp);
    }

    public static float BlendWith(float self, float overlay, float t)
    {
        // fcmp s2, s3
        // fcmp s2, #0.0
        return Result();
    }

}
