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
        if (w8 == 0) goto B6;

    B2:
        if (w9 != 0) goto B7;

    B3:
        if (w8 != 0) goto B13;

    B4:
        return;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w9 == 0) goto B3;

    B7:
        if (w9 == 0) goto B10;
        if (x8 != 0) goto B11;
        goto B17;

    B10:
        UnresolvedCall();
        if (x8 == 0) goto B17;

    B11:
        if (x8 == 0) goto B17;
        if (w8 == 0) goto B4;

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
