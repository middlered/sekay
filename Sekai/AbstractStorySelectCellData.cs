// Sekai.AbstractStorySelectCellData
namespace Sekai;

class AbstractStorySelectCellData
{
    static AbstractStorySelectCellData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    protected AbstractStorySelectCellData(IMasterStory master, bool showsInHolding, Action onDecideCallback)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    protected virtual bool EqualsProcess(IStorySelectCellData other)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B13;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x19 == 0) goto B15;

    B8:
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        goto B17;

    B13:
        return Result();

    B14:
        CallIndirect(x8);
        if (x19 != 0) goto B8;

    B15:
        UnresolvedCall();

    B16:

    B17:
        TailJumpIndirect(x3);
    }

    public override int GetHashCode()
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    public bool IsAppearCharacters(int[] charaIds)
    {
        // Generated implementations: 3, 740 bytes total.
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

    B2:
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x21 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToHashSet<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B18;
        // cmp w8, #1
        if (x0 == 0) goto B15;
        if (ArmCondition.LT) goto B16;

    B12:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        // cmp x21, x8
        if (ArmCondition.LT) goto B12;
        goto B17;

    B15:
        if (ArmCondition.GE) goto B18;

    B16:

    B17:
        return Result();

    B18:
        UnresolvedCall();
    }

    public virtual bool IsFiltered(UnitType unitType)
    {
        // cmp w1, #0
        // ccmp w1, #7, #4, ne
        return Result();
    }

    public void OnDecideCallback()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private bool System.IEquatable<Sekai.IStorySelectCellData>.Equals(IStorySelectCellData other)
    {
        TailJumpIndirect(x3);
    }

    public int get_DisplayOrder()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 == 0) goto B13;

    B6:
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        if (x19 == 0) goto B13;

    B11:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B12:
        CallIndirect(x8);
        if (x19 != 0) goto B11;

    B13:
        UnresolvedCall();
    }

    public bool get_IsKeyStory()
    {
        return Result();
    }

    public IMasterStory get_MasterStory()
    {
        return Result();
    }

    public bool get_ShowsInHolding()
    {
        return Result();
    }

    public UnitType get_UnitType()
    {
        return Result();
    }

    protected void set_IsKeyStory(bool value)
    {
        return;
    }

    protected void set_UnitType(UnitType value)
    {
        return;
    }

}
