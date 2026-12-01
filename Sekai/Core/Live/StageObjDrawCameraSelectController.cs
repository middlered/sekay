// Sekai.Core.Live.StageObjDrawCameraSelectController
namespace Sekai.Core.Live;

class StageObjDrawCameraSelectController
{
    public StageObjDrawCameraSelectController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetLayer(DisplayCameraLayerKinds displayCameraLayerKind)
    {
        _ = UnityEngine.Component.gameObject;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        // cmp w20, #2
        if (ArmCondition.EQ) goto B11;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B8;
        if (w20 != 0) goto B13;
        if (w8 != 0) goto B10;
        goto B9;

    B8:
        if (w8 != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        TailCall(CP.GameObjectUtility.ChangeLayer);

    B11:
        if (w8 != 0) goto B10;
        goto B9;

    B13:
        return;
    }

}
