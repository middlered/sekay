// Sekai.ApiData.MasterMysekaiCustomFixture
namespace Sekai.ApiData;

class MasterMysekaiCustomFixture
{
    public MasterMysekaiCustomFixture()
    {
        TailCall(System.Object..ctor);
    }

    public void OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Type.GetTypeFromHandle(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.Enum.Parse(/* … */);
        if (x0 == 0) goto B35;
        // cmp x8, x9
        if (ArmCondition.NE) goto B36;
        UnresolvedCall();

    B10:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        System.Type.GetTypeFromHandle(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        System.Enum.Parse(/* … */);
        if (x0 == 0) goto B35;
        // cmp x8, x9
        if (ArmCondition.NE) goto B36;
        UnresolvedCall();

    B18:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        System.Type.GetTypeFromHandle(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        System.Enum.Parse(/* … */);
        if (x0 == 0) goto B35;
        // cmp x8, x9
        if (ArmCondition.NE) goto B36;
        UnresolvedCall();

    B26:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B34;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        System.Type.GetTypeFromHandle(/* … */);
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        System.Enum.Parse(/* … */);
        if (x0 == 0) goto B35;
        // cmp x8, x9
        if (ArmCondition.NE) goto B36;
        UnresolvedCall();

    B34:
        return;

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public CustomProfileResourceCollectionType get_CustomProfileResourceCollectionType()
    {
        return Result();
    }

    public Vector3Int get_GridSize()
    {
        return Result();
    }

    public MysekaiCustomFixtureOrnamentType get_MysekaiCustomFixtureOrnamentType()
    {
        return Result();
    }

    public MysekaiCustomFixtureType get_MysekaiCustomFixtureType()
    {
        return Result();
    }

    private void set_CustomProfileResourceCollectionType(CustomProfileResourceCollectionType value)
    {
        return;
    }

    public void set_GridSize(Vector3Int value)
    {
        return;
    }

    private void set_MysekaiCustomFixtureOrnamentType(MysekaiCustomFixtureOrnamentType value)
    {
        return;
    }

    private void set_MysekaiCustomFixtureType(MysekaiCustomFixtureType value)
    {
        return;
    }

}
