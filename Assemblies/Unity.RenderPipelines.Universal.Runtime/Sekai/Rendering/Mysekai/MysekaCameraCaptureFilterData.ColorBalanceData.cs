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
        if (w8 == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        // fcmp s2, s0
        if (ArmCondition.LE) goto B4;
        goto B7;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:

    B7:
        return Result();

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        goto B2;
    }

}
