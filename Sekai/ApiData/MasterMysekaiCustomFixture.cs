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
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B39;
        UnresolvedCall();

    B39:
        System.Enum.Parse(/* … */);
        if (x0 == 0) goto B35;
        // cmp x8, x9
        if (ArmCondition.NE) goto B36;
        UnresolvedCall();

    B10:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B42;
        UnresolvedCall();

    B42:
        System.Enum.Parse(/* … */);
        if (x0 == 0) goto B35;
        // cmp x8, x9
        if (ArmCondition.NE) goto B36;
        UnresolvedCall();

    B18:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;
        if (w9 == 0) goto B47;
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B48;

    B45:
        System.Enum.Parse(/* … */);
        if (x0 != 0) goto B24;
        goto B35;

    B47:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B45;

    B48:
        UnresolvedCall();
        System.Enum.Parse(/* … */);
        if (x0 == 0) goto B35;

    B24:
        // cmp x8, x9
        if (ArmCondition.NE) goto B36;
        UnresolvedCall();

    B26:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B34;
        if (w9 == 0) goto B52;
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B53;

    B51:
        System.Enum.Parse(/* … */);
        if (x0 == 0) goto B35;

    B32:
        // cmp x8, x9
        if (ArmCondition.NE) goto B36;
        UnresolvedCall();

    B34:
        return;

    B52:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B51;

    B53:
        UnresolvedCall();
        System.Enum.Parse(/* … */);
        if (x0 != 0) goto B32;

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
