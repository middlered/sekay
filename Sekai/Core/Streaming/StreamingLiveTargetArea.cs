// Sekai.Core.Streaming.StreamingLiveTargetArea
namespace Sekai.Core.Streaming;

class StreamingLiveTargetArea
{
    public StreamingLiveTargetArea()
    {
        TailCall(System.Object..ctor);
    }

    public static Transform FindInStage(Transform stageRoot, string objectPath)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B17;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B7:
        if (x20 == 0) goto B19;
        _ = UnityEngine.Transform.childCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B17;
        goto B12;

    B10:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;

    B11:
        _ = UnityEngine.Transform.childCount;
        // cmp w21, w0
        if (ArmCondition.GE) goto B17;

    B12:
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        _ = UnityEngine.GameObject.activeInHierarchy;
        if (w0 == 0) goto B11;
        UnityEngine.Transform.Find(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();
        goto B10;

    B17:

    B18:
        return Result();

    B19:
        UnresolvedCall();
    }

    public void GetBoxCorners(Vector3 center, Quaternion rotation, Vector3[] corners)
    {
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if (x19 == 0) goto B7;
        if (w8 == 0) goto B6;
        UnityEngine.Quaternion.op_Multiply(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B6;
        UnityEngine.Quaternion.op_Multiply(/* … */);
        // cmp w8, #2
        if (ArmCondition.LS) goto B6;
        UnityEngine.Quaternion.op_Multiply(/* … */);
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B6;
        return;

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    public Vector3 Sample(Vector3 center, Quaternion rotation)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        UnityEngine.Random.Range(/* … */);
        UnityEngine.Random.Range(/* … */);
        UnityEngine.Quaternion.op_Multiply(/* … */);
        goto B3;

    B2:
        _ = UnityEngine.Random.insideUnitCircle;

    B3:
        return Result();
    }

    public bool TryGetGeometry(Transform target, out Vector3 center, out Quaternion rotation)
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B10;

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        goto B12;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B10:
        if (x23 == 0) goto B13;
        _ = UnityEngine.Transform.eulerAngles;
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        _ = UnityEngine.Transform.position;
        UnityEngine.Quaternion.op_Multiply(/* … */);
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    public string get_ObjectPath()
    {
        return Result();
    }

    public Vector3 get_Offset()
    {
        return Result();
    }

    public float get_Radius()
    {
        return Result();
    }

    public float get_RotationY()
    {
        return Result();
    }

    public StreamingLiveTargetAreaShape get_Shape()
    {
        return Result();
    }

    public Vector2 get_Size()
    {
        return Result();
    }

    public float get_Weight()
    {
        return Result();
    }

}
