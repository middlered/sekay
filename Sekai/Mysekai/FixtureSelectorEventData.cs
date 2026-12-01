// Sekai.Mysekai.FixtureSelectorEventData
namespace Sekai.Mysekai;

class FixtureSelectorEventData
{
    public FixtureSelectorEventData(MasterMysekaiFixtureMainGenre mainGenre)
    {
        CallConstructor<Mysekai.MysekaiEventDataBase>(/* … */);
        TailCall(Unresolved);
    }

    public FixtureSelectorEventData(UIPartsFixtureThumbnail.FixtureThumbnailData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<Mysekai.MysekaiEventDataBase>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B14;
        // cmp w8, #7
        if (ArmCondition.NE) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    public FixtureSelectorEventData(int fixtureId, int textureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<Mysekai.MysekaiEventDataBase>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterFixture(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMysekaiFixtureMainGenre(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMysekaiFixtureSubGenre(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    public FixtureSelectorEventData(int fixtureId, int textureId, int resourceId, int customFixtureId, int level, int attachFixtureAngle, bool isBondsHonor = false, int wordID = 0, Nullable<int> musicAssetVariantId, string photoImagePath = "", int photoSeq = 0, int photoFlameID = 0, bool isHonorReverse = false, HonorViewType honorViewType = (HonorViewType)0, int missionProgress = 0, int honorBackgroundId = 0, int honorWordId = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<Mysekai.MysekaiEventDataBase>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterFixture(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMysekaiFixtureMainGenre(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMysekaiFixtureSubGenre(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B8:
        UnresolvedCall();
    }

    public bool IsCanvas()
    {
        if (x8 == 0) goto B5;
        // cmp w8, #7
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool IsCustomFixtureAndNeedCustom()
    {
        if (x8 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public int get_AttachFixtureAngle()
    {
        return Result();
    }

    public int get_CardID()
    {
        return Result();
    }

    public int get_CustomFixtureId()
    {
        return Result();
    }

    public int get_FixtureId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_IsTraining()
    {
        return Result();
    }

    public MasterMysekaiFixture get_MasterFixture()
    {
        return Result();
    }

    public int get_MysekaiFixtureMainGenreId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_MysekaiFixtureSubGenreId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public string get_PhotoImagePath()
    {
        return Result();
    }

    public int get_ResourceId()
    {
        return Result();
    }

    public int get_TextureId()
    {
        return Result();
    }

    public Nullable<int> get_musicAssetVariantId()
    {
        return Result();
    }

    private void set_AttachFixtureAngle(int value)
    {
        return;
    }

    private void set_CardID(int value)
    {
        return;
    }

    private void set_CustomFixtureId(int value)
    {
        return;
    }

    private void set_IsTraining(bool value)
    {
        return;
    }

    public void set_MasterFixture(MasterMysekaiFixture value)
    {
        TailCall(Unresolved);
    }

    private void set_PhotoImagePath(string value)
    {
        TailCall(Unresolved);
    }

    private void set_ResourceId(int value)
    {
        return;
    }

    private void set_TextureId(int value)
    {
        return;
    }

    private void set_musicAssetVariantId(Nullable<int> value)
    {
        return;
    }

}
