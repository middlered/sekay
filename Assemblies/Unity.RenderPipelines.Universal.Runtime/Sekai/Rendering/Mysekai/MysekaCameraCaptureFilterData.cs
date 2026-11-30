// Sekai.Rendering.Mysekai.MysekaCameraCaptureFilterData
namespace Sekai.Rendering.Mysekai;

class MysekaCameraCaptureFilterData
{
    public MysekaCameraCaptureFilterData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.ScriptableObject..ctor);
    }

    public MysekaCameraCaptureFilterData.ColorBalanceData get_ColorBalance()
    {
        return Result();
    }

}
