// Sekai.Live.Model.MusicVideoModel
namespace Sekai.Live.Model;

class MusicVideoModel
{
    public MusicVideoModel(int cutInCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Live.Model.MusicVideoModel>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Unresolved);
    }

    private static void Destroyed(MusicVideoModel instance)
    {
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp x9, x20
        if (ArmCondition.EQ) goto B4;
        return;

    B4:
        if (x20 == 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    public void OnDestroy()
    {
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp x9, x20
        if (ArmCondition.EQ) goto B4;
        return;

    B4:
        if (x20 == 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    private void OnFinalize()
    {
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Unresolved);
    }

    public void RegisterCutInCameraModel(MusicVideoCameraModel cameraModel, int cutInIndex)
    {
        if (x21 == 0) goto B5;
        if (x1 == 0) goto B3;
        UnresolvedCall();
        if (x0 == 0) goto B7;

    B3:
        // cmp w8, w20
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
        if (x21 == 0) goto B5;
        if (x1 == 0) goto B3;
        UnresolvedCall();
        if (x0 == 0) goto B7;

    B3:
        // cmp w8, w20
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
        if (x21 == 0) goto B5;
        if (x1 == 0) goto B3;
        UnresolvedCall();
        if (x0 == 0) goto B7;

    B3:
        // cmp w8, w20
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
        if (x21 == 0) goto B5;
        if (x1 == 0) goto B3;
        UnresolvedCall();
        if (x0 == 0) goto B7;

    B3:
        // cmp w8, w20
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
        if (x21 == 0) goto B5;
        if (x1 == 0) goto B3;
        UnresolvedCall();
        if (x0 == 0) goto B7;

    B3:
        // cmp w8, w20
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
        if (x21 == 0) goto B5;
        if (x1 == 0) goto B3;
        UnresolvedCall();
        if (x0 == 0) goto B7;

    B3:
        // cmp w8, w20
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
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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
