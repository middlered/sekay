// Sekai.Live.Model.MusicVideoCameraModel
namespace Sekai.Live.Model;

class MusicVideoCameraModel
{
    public MusicVideoCameraModel()
    {
        TailCall(System.Object..ctor);
    }

    public MusicVideoCameraModel(Camera mainCamera, SubCamera subCamera, CameraAdjustment mainAdjustment, CameraAdjustment subAdjustment)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public MusicVideoCameraModel(MusicVideoCameraModel.MusicVideoMainCameraModel mainCameraModel, MusicVideoCameraModel.MusicVideoSubCameraModel subCameraModel)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

}
