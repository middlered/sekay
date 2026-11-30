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
        TailCall(Sekai.Core.Live.ObjectDisplayCameraLayerUtility.SetLayer);
    }

}
