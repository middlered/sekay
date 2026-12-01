// Sekai.Rendering.Mysekai.MysekaCameraCaptureFilterData.ColorBalanceData
namespace Sekai.Rendering.Mysekai;

class MysekaCameraCaptureFilterData.ColorBalanceData
{
    public ColorBalanceData()
    {
        TailCall(System.Object..ctor);
    }

    public Vector3 ToVector()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        // fcmp s2, s0
        if (ArmCondition.LE) goto B13;
        goto B15;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:

    B15:
        return Result();
    }

}
