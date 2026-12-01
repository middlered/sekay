// Sekai.Live.Model.MusicVideoModel
namespace Sekai.Live.Model;

class MusicVideoModel
{
    public MusicVideoModel(int cutInCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public static void CreateInstance(int cutInCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<Live.Model.MusicVideoModel>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Unresolved);
    }

    private static void Destroyed(MusicVideoModel instance)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        // cmp x8, x19
        if (ArmCondition.EQ) goto B13;

    B11:
        return;

    B12:
        UnresolvedCall();
        // cmp x8, x19
        if (ArmCondition.NE) goto B11;

    B13:
        if (x19 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    public VirtualLiveAddonSettings GetVLAddonSettings(int musicId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public void OnDestroy()
    {
        TailCall(Sekai.Live.Model.MusicVideoModel.Destroyed);
    }

    private void OnFinalize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Unresolved);
    }

    public void RegisterCutInCameraModel(MusicVideoCameraModel cameraModel, int cutInIndex)
    {
        if (x20 == 0) goto B5;
        if (x1 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B7;

    B11:
        // cmp w8, w19
        if (ArmCondition.LS) goto B6;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RegisterCutInCharacterModel(MusicVideoCharacterModel characterModel, int cutInIndex)
    {
        if (x20 == 0) goto B5;
        if (x1 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B7;

    B11:
        // cmp w8, w19
        if (ArmCondition.LS) goto B6;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RegisterCutInLightModel(MusicVideoLightModel lightModel, int cutInIndex)
    {
        if (x20 == 0) goto B5;
        if (x1 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B7;

    B11:
        // cmp w8, w19
        if (ArmCondition.LS) goto B6;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RegisterCutInPenlightModel(MusicVideoPenlightModel penglihtModel, int cutInIndex)
    {
        if (x20 == 0) goto B5;
        if (x1 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B7;

    B11:
        // cmp w8, w19
        if (ArmCondition.LS) goto B6;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RegisterCutInStageModel(MusicVideoStageModel stageModel, int cutInIndex)
    {
        if (x20 == 0) goto B5;
        if (x1 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B7;

    B11:
        // cmp w8, w19
        if (ArmCondition.LS) goto B6;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RegisterCutInTimelineModel(MusicVideoTimelineModel timelineModel, int cutInIndex)
    {
        if (x20 == 0) goto B5;
        if (x1 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B7;

    B11:
        // cmp w8, w19
        if (ArmCondition.LS) goto B6;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RegisterMainCameraModel(MusicVideoCameraModel cameraModel)
    {
        TailCall(Unresolved);
    }

    public void RegisterMainCharacterModel(MusicVideoCharacterModel characterModel)
    {
        TailCall(Unresolved);
    }

    public void RegisterMainLightModel(MusicVideoLightModel lightModel)
    {
        TailCall(Unresolved);
    }

    public void RegisterMainPenlightModel(MusicVideoPenlightModel penlightModel)
    {
        TailCall(Unresolved);
    }

    public void RegisterMainStageModel(MusicVideoStageModel stageModel)
    {
        TailCall(Unresolved);
    }

    public void RegisterMainTimelineModel(MusicVideoTimelineModel timelineModel)
    {
        TailCall(Unresolved);
    }

    public void RegisterSetup3DType(SetupType.Setup3DType type)
    {
        return;
    }

    public void RegisterVLAddonSettings(int musicId, VirtualLiveAddonSettings settings)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public MusicVideoCameraModel[] get_CutInCameraModels()
    {
        return Result();
    }

    public MusicVideoCharacterModel[] get_CutInCharacterModels()
    {
        return Result();
    }

    public MusicVideoLightModel[] get_CutInLightModels()
    {
        return Result();
    }

    public MusicVideoPenlightModel[] get_CutInPenlightModels()
    {
        return Result();
    }

    public MusicVideoStageModel[] get_CutInStageModels()
    {
        return Result();
    }

    public MusicVideoTimelineModel[] get_CutInTimelineModles()
    {
        return Result();
    }

    public static MusicVideoModel get_Instance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public static bool get_IsExistInstance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        // cmp x8, #0
        return Result();
    }

    public MusicVideoCameraModel get_MainCameraModel()
    {
        return Result();
    }

    public MusicVideoCharacterModel get_MainCharacterModel()
    {
        return Result();
    }

    public MusicVideoLightModel get_MainLightModel()
    {
        return Result();
    }

    public MusicVideoPenlightModel get_MainPenlightModel()
    {
        return Result();
    }

    public MusicVideoStageModel get_MainStageModel()
    {
        return Result();
    }

    public MusicVideoTimelineModel get_MainTimelineModel()
    {
        return Result();
    }

    public SetupType.Setup3DType get_current3DType()
    {
        return Result();
    }

    private void set_CutInCameraModels(MusicVideoCameraModel[] value)
    {
        TailCall(Unresolved);
    }

    private void set_CutInCharacterModels(MusicVideoCharacterModel[] value)
    {
        TailCall(Unresolved);
    }

    private void set_CutInLightModels(MusicVideoLightModel[] value)
    {
        TailCall(Unresolved);
    }

    private void set_CutInPenlightModels(MusicVideoPenlightModel[] value)
    {
        TailCall(Unresolved);
    }

    private void set_CutInStageModels(MusicVideoStageModel[] value)
    {
        TailCall(Unresolved);
    }

    private void set_CutInTimelineModles(MusicVideoTimelineModel[] value)
    {
        TailCall(Unresolved);
    }

    private static void set_Instance(MusicVideoModel value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        TailCall(Unresolved);
    }

    private void set_MainCameraModel(MusicVideoCameraModel value)
    {
        TailCall(Unresolved);
    }

    private void set_MainCharacterModel(MusicVideoCharacterModel value)
    {
        TailCall(Unresolved);
    }

    private void set_MainLightModel(MusicVideoLightModel value)
    {
        TailCall(Unresolved);
    }

    private void set_MainPenlightModel(MusicVideoPenlightModel value)
    {
        TailCall(Unresolved);
    }

    private void set_MainStageModel(MusicVideoStageModel value)
    {
        TailCall(Unresolved);
    }

    private void set_MainTimelineModel(MusicVideoTimelineModel value)
    {
        TailCall(Unresolved);
    }

    private void set_current3DType(SetupType.Setup3DType value)
    {
        return;
    }

}
