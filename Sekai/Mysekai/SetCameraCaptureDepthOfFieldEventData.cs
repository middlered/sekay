// Sekai.Mysekai.SetCameraCaptureDepthOfFieldEventData
namespace Sekai.Mysekai;

class SetCameraCaptureDepthOfFieldEventData
{
    public SetCameraCaptureDepthOfFieldEventData(float value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        // fcmp s8, s0
        // fcmp s8, #0.0
        return Result();
    }

}
