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
        // cmp w8, w21
        if (ArmCondition.EQ) goto B15;
        _ = UnityEngine.Component.gameObject;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        // cmp w21, #2
        if (ArmCondition.EQ) goto B16;
        // cmp w21, #1
        if (ArmCondition.EQ) goto B11;
        if (w21 != 0) goto B14;
        if (w8 != 0) goto B13;
        goto B12;

    B11:
        if (w8 != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        CP.GameObjectUtility.ChangeLayer(/* … */);

    B14:

    B15:
        return;

    B16:
        if (w8 != 0) goto B13;
        goto B12;
    }

}
