// Sekai.Core.Live.ObjectDisplayCameraLayerUtility
namespace Sekai.Core.Live;

class ObjectDisplayCameraLayerUtility
{
    public static void SetLayer(DisplayCameraLayerKinds displayCameraLayerKind, GameObject gameObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w20, #2
        if (ArmCondition.EQ) goto B21;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B18;
        if (w20 != 0) goto B15;
        if (w8 != 0) goto B20;
        goto B19;

    B18:
        if (w8 != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        TailCall(CP.GameObjectUtility.ChangeLayer);

    B21:
        if (w8 != 0) goto B20;
        goto B19;

    B15:
        return;
    }

}
