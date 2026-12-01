// Sekai.AreaCameraPostParamater
namespace Sekai;

class AreaCameraPostParamater
{
    public AreaCameraPostParamater()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Start()
    {
        TailCall(Sekai.AreaCameraPostParamater.UpdateParam);
    }

    public void UpdateParam()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B20;

    B18:
        // cmp w9, #1
        if (ArmCondition.EQ) goto B7;

    B19:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B13;

    B4:
        return;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B20:
        UnresolvedCall();
        // cmp w9, #1
        if (ArmCondition.NE) goto B19;

    B7:
        if (w9 == 0) goto B10;
        if (x8 != 0) goto B11;
        goto B17;

    B10:
        UnresolvedCall();
        if (x8 == 0) goto B17;

    B11:
        if (x8 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x8 == 0) goto B17;
        return;

    B17:
        UnresolvedCall();
    }

}
