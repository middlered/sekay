// Sekai.Core.CharacterAccessoryTransformController
namespace Sekai.Core;

class CharacterAccessoryTransformController
{
    public CharacterAccessoryTransformController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ApplyCharacterAccessoryTransformData(string faceId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B8;
        Core.CharacterAccessoryTransformData.GetAccessoryTransformData(/* … */);
        Core.CharacterAccessoryTransformController.SetTransform(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    private void SetTransform(Vector3 pos, Vector3 rot, Vector3 scale)
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B3:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B13;
        UnityEngine.Transform.set_localPosition(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        _ = UnityEngine.GameObject.transform;
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x20 == 0) goto B13;
        UnityEngine.Transform.set_localRotation(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.Transform.set_localScale);

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

}
