// Sekai.MasterAreaModel
namespace Sekai;

class MasterAreaModel
{
    public MasterAreaModel(MasterArea master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B9;
        if (x1 == 0) goto B21;
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x8 == 0) goto B21;
        // cmp w9, #1
        if (ArmCondition.NE) goto B8;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AreaUtility.GetGroupAreas(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<MasterAreaModel>(/* … */);
        UnresolvedCall();

    B8:
        return Result();

    B9:
        System.String.Format(/* … */);
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B11:
        if (w8 == 0) goto B19;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TailCall(CP.LogUtility.LogError);

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B21:
        UnresolvedCall();
    }

    public bool IsWithinTime(long currentTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.TimeUtility.IsWithinTime);

    B6:
        UnresolvedCall();
    }

    public AdditionalAreaType get_AdditionalAreaType()
    {
        if (x0 == 0) goto B7;
        TailCall(Sekai.MasterArea.get_AdditionalAreaType);

    B7:
        UnresolvedCall();
    }

    public string get_AssetBundleName()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public string get_DisplayName()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.AreaUtility.GetAreaName);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.AreaUtility.GetAreaName);
    }

    public DisplayTimelineType get_DisplayTimelineType()
    {
        if (x0 == 0) goto B7;
        TailCall(Sekai.MasterArea.get_DisplayTimelineType);

    B7:
        UnresolvedCall();
    }

    public long get_EndAt()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_EvolveReleaseConditionId1()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public int get_EvolveReleaseConditionId2()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public int get_GroupId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_HasSubArea()
    {
        // cmp x8, #0
        return Result();
    }

    public int get_Id()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_IsAreaEvolved()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.AreaUtility.IsAreaEvolved);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.AreaUtility.IsAreaEvolved);
    }

    public bool get_IsBaseArea()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_IsCenterOfRing()
    {
        if (x0 == 0) goto B4;
        _ = MasterArea.AdditionalAreaType;
        // cmp w0, #3
        return Result();

    B4:
        UnresolvedCall();
    }

    public bool get_IsCollaborationRealityWorld()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        if (x0 == 0) goto B10;
        _ = MasterArea.AdditionalAreaType;
        if (w0 == 0) goto B6;

    B17:
        return Result();

    B6:
        if (x8 == 0) goto B10;
        // cmp x9, #1
        if (ArmCondition.LT) goto B17;
        // cmp x8, #0
        return Result();

    B10:
        UnresolvedCall();
    }

    public bool get_IsLimitedArea()
    {
        if (x8 == 0) goto B8;
        // cmp x9, #1
        if (ArmCondition.LT) goto B7;
        // cmp x8, #0
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public bool get_IsOnRing()
    {
        if (x0 == 0) goto B9;
        _ = MasterArea.AdditionalAreaType;
        // cmp w0, #2
        if (ArmCondition.NE) goto B13;
        return Result();

    B13:
        if (x0 == 0) goto B9;
        _ = MasterArea.AdditionalAreaType;
        // cmp w0, #3
        return Result();

    B9:
        UnresolvedCall();
    }

    public bool get_IsOutOfRing()
    {
        if (x0 == 0) goto B4;
        _ = MasterArea.AdditionalAreaType;
        // cmp w0, #2
        return Result();

    B4:
        UnresolvedCall();
    }

    public string get_Label()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public string get_Name()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public string get_Name2()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public int get_ReleaseConditionId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_Seq()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_ShouldShowLimitedView()
    {
        if (x0 == 0) goto B7;
        // cmp x8, #1
        if (ArmCondition.LT) goto B10;
        // cmp x8, #1
        if (ArmCondition.LT) goto B10;
        _ = MasterArea.AdditionalAreaType;
        // cmp w0, #2
        return Result();

    B10:
        return Result();

    B7:
        UnresolvedCall();
    }

    public long get_StartAt()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public MasterAreaModel get_SubAreaModel()
    {
        return Result();
    }

    public string get_SubName()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public MasterAreaModel.AreaType get_Type()
    {
        return Result();
    }

    public AreaViewType get_ViewType()
    {
        if (x0 == 0) goto B7;
        TailCall(Sekai.MasterArea.get_ViewType);

    B7:
        UnresolvedCall();
    }

    public string get_areaType()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

}
