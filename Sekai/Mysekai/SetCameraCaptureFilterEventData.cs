// Sekai.Mysekai.SetCameraCaptureFilterEventData
namespace Sekai.Mysekai;

class SetCameraCaptureFilterEventData
{
    public SetCameraCaptureFilterEventData(int photoEffectId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterMysekaiPhotoEffect(/* … */);
        if (x0 == 0) goto B7;
        // cmp w8, #3
        if (ArmCondition.HS) goto B8;
        return Result();

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentNullException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private MysekaCameraCaptureFilterType GetCaptureFilterType(MysekaiPhotoEffectType photoEffectType)
    {
        // cmp w0, #3
        if (ArmCondition.HS) goto B2;
        return Result();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

}
