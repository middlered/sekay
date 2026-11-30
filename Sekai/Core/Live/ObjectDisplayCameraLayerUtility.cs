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
        if (ArmCondition.EQ) goto B8;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B11;
        if (w20 != 0) goto B15;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        goto B14;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        goto B14;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:

    B14:
        TailCall(CP.GameObjectUtility.ChangeLayer);

    B15:
        return;
    }

}
