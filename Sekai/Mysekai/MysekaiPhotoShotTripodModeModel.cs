// Sekai.Mysekai.MysekaiPhotoShotTripodModeModel
namespace Sekai.Mysekai;

class MysekaiPhotoShotTripodModeModel
{
    public MysekaiPhotoShotTripodModeModel()
    {
        TailCall(System.Object..ctor);
    }

    public static Vector3 GetStartPlayerPos(FieldCamera fieldCamera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        _ = Mysekai.FieldCamera.Right;
        _ = Mysekai.FieldCamera.Position;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Mysekai.MysekaiUtility.GetPlayerPos(/* … */);
        _ = Mysekai.FieldCamera.Position;
        Mysekai.MysekaiPhotoShotTripodModeModel.GetTargetPlayerPos(/* … */);
        Mysekai.MysekaiUtility.GetPlayerPos(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public static Vector3 GetTargetPlayerPos(FieldCamera fieldCamera, Vector3 startPos)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        _ = Mysekai.FieldCamera.Position;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Mysekai.MysekaiUtility.GetPlayerPos(/* … */);
        _ = Mysekai.FieldCamera.Position;
        _ = Mysekai.FieldCamera.Forward;
        Mysekai.MysekaiUtility.GetPlayerPos(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    private static bool IsValidNavMeshPath(Vector3 startPosition, Vector3 targetPosition)
    {
        UnityEngine.AI.NavMesh.Raycast(/* … */);
        return Result();
    }

    public static bool IsValidToChangeMode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        if (x19 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B7:
        return Result();

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B9:
        Mysekai.MysekaiPhotoShotTripodModeModel.GetStartPlayerPos(/* … */);
        _ = Mysekai.PlayerAvatarPresenter.Position;
        UnityEngine.AI.NavMesh.Raycast(/* … */);
        return Result();

    B10:
        UnresolvedCall();
    }

}
