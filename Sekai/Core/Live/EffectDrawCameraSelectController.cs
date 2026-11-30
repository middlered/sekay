// Sekai.Core.Live.EffectDrawCameraSelectController
namespace Sekai.Core.Live;

class EffectDrawCameraSelectController
{
    public EffectDrawCameraSelectController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Start()
    {
        return;
    }

    private void Update()
    {
        // cmp w8, w20
        if (ArmCondition.EQ) goto B2;
        _ = UnityEngine.Component.gameObject;
        Core.Live.ObjectDisplayCameraLayerUtility.SetLayer(/* … */);

    B2:
        return;
    }

}
