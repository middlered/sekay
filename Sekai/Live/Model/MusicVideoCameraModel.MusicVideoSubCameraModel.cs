// Sekai.Live.Model.MusicVideoCameraModel.MusicVideoSubCameraModel
namespace Sekai.Live.Model;

class MusicVideoCameraModel.MusicVideoSubCameraModel
{
    public MusicVideoSubCameraModel(SubCamera subCamera, CameraAdjustment subAdjustment)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public bool get_IsRenderManyCharacter()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x8 == 0) goto B8;
        // cmp w8, #0
        return Result();

    B8:
        UnresolvedCall();
    }

}
