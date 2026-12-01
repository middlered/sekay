// Sekai.ApiData.MasterMysekaiFixture
namespace Sekai.ApiData;

class MasterMysekaiFixture
{
    public MasterMysekaiFixture()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        Mysekai.FieldUtility.GridSizeToVector3Int(/* … */);
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x1 != 0) goto B22;
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B7:
        if (w8 == 0) goto B17;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        CP.LogUtility.LogError(/* … */);
        if (x1 != 0) goto B22;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B22:
        UnresolvedCall();
        CP.TextUtility.Intern(/* … */);
        CP.TextUtility.Intern(/* … */);
        CP.TextUtility.Intern(/* … */);
        CP.TextUtility.Intern(/* … */);
        CP.TextUtility.Intern(/* … */);
        CP.TextUtility.Intern(/* … */);
        CP.TextUtility.Intern(/* … */);
        return;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public List<MasterMysekaiFixtureAnotherColor> get_AnotherColors()
    {
        return Result();
    }

    public int get_FirstPutCost()
    {
        return Result();
    }

    public MysekaiFixtureHandleType get_FixtureHandleType()
    {
        return Result();
    }

    public MysekaiFixturePlayerActionType get_FixturePlayerActionType()
    {
        return Result();
    }

    public MysekaiFixturePutType get_FixturePutType()
    {
        return Result();
    }

    public int[] get_FixtureTagIds()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.ApiData.MasterMysekaiFixtureTagGroup.GetFixtureTagIds);

    B5:
        UnresolvedCall();
    }

    public MysekaiFixtureType get_FixtureType()
    {
        return Result();
    }

    public Vector3Int get_GridSize()
    {
        return Result();
    }

    public bool get_IsGameCharacterAction()
    {
        return Result();
    }

    public int get_SecondPutCost()
    {
        return Result();
    }

    public MysekaiSettableLayoutType get_SettableLayoutType()
    {
        return Result();
    }

    public MysekaiSettableSiteType get_SettableSiteType()
    {
        return Result();
    }

    private void set_AnotherColors(List<MasterMysekaiFixtureAnotherColor> value)
    {
        TailCall(Unresolved);
    }

    private void set_FixtureHandleType(MysekaiFixtureHandleType value)
    {
        return;
    }

    private void set_FixturePlayerActionType(MysekaiFixturePlayerActionType value)
    {
        return;
    }

    private void set_FixturePutType(MysekaiFixturePutType value)
    {
        return;
    }

    private void set_FixtureType(MysekaiFixtureType value)
    {
        return;
    }

    private void set_GridSize(Vector3Int value)
    {
        return;
    }

    private void set_SettableLayoutType(MysekaiSettableLayoutType value)
    {
        return;
    }

    private void set_SettableSiteType(MysekaiSettableSiteType value)
    {
        return;
    }

}
