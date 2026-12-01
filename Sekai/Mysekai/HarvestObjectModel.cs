// Sekai.Mysekai.HarvestObjectModel
namespace Sekai.Mysekai;

class HarvestObjectModel
{
    private HarvestObjectModel(HarvestObjectModel harvestObjectModel)
    {
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public HarvestObjectModel(int siteId, MysekaiUniqueID uid, int mysekaiSiteAreaFixtureId, int hp, UserMysekaiSiteHarvestFixtureStatus harvestFixtureStatus, int lastAttackStamina, int positionX, int positionZ, MysekaiSiteHarvestFixtureType mysekaiSiteHarvestFixtureType, bool isRareHarvestFixture, string assetBundleName)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        // cmp w22, #0
        // ccmp w21, #2, #4, eq
        UnresolvedCall();
        TailCall(Sekai.Mysekai.HarvestObjectModel.SynchronizedTargetBeforeDropItems);
    }

    public HarvestObjectModel Copy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.HarvestObjectModel>(/* … */);
        return Result();
    }

    public IReadOnlyList<UserMysekaiSiteHarvestResourceDrop> GetDroppingTargetItems()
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B39;

    B38:
        if ((w9 & (1UL << 0)) != 0) goto B39;

    B9:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (x1 == 0) goto B23;
        // cmp w8, w9
        if (ArmCondition.GT) goto B4;
        if (x19 == 0) goto B24;
        UnresolvedCall();
        goto B4;

    B15:
        if (x1 == 0) goto B22;
        // cmp w9, w8
        if (ArmCondition.GE) goto B4;
        // cmp w8, w9
        if (ArmCondition.GT) goto B4;
        if (x19 == 0) goto B25;
        UnresolvedCall();
        goto B4;

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:
        return Result();

    B22:
        UnresolvedCall();
        goto B26;

    B23:
        UnresolvedCall();
        goto B26;

    B24:
        UnresolvedCall();
        goto B26;

    B25:
        UnresolvedCall();

    B26:

    B27:
        UnresolvedCall();
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;

    B40:
        // cmp w1, #1
        if (ArmCondition.NE) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B21;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RemoveTargetBeforeDropItem(UserMysekaiSiteHarvestResourceDrop droppedItem)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B6;
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void SetDestroyedByLastAttack()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        // cmp w8, #1
        return;

    B2:
        return;
    }

    public void SynchronizedTargetBeforeDropItems()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.HarvestUtility.GetTargetBeforeDrops(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);
    }

    public int UpdateHp(int damage)
    {
        // cmp w0, #1
        if (ArmCondition.LT) goto B3;
        // cmp w9, #2
        if (ArmCondition.NE) goto B5;
        return Result();

    B3:
        if (w0 == 0) goto B7;
        return Result();

    B5:
        // cmp w9, #0
        if (ArmCondition.LE) goto B9;
        return Result();

    B7:
        // cmp w9, #2
        if (ArmCondition.NE) goto B10;
        return Result();

    B9:
        return Result();

    B10:
        return Result();
    }

    public string get_AssetBundleName()
    {
        return Result();
    }

    public UserMysekaiSiteHarvestFixtureStatus get_HarvestFixtureStatus()
    {
        return Result();
    }

    public int get_Hp()
    {
        return Result();
    }

    public bool get_IsDestroyedByLastAttack()
    {
        return Result();
    }

    public bool get_IsLastAttack()
    {
        return Result();
    }

    public bool get_IsRareObject()
    {
        return Result();
    }

    public int get_LastAttackStamina()
    {
        return Result();
    }

    public int get_MysekaiSiteAreaFixtureId()
    {
        return Result();
    }

    public MysekaiSiteHarvestFixtureType get_MysekaiSiteHarvestFixtureType()
    {
        return Result();
    }

    public int get_PositionX()
    {
        return Result();
    }

    public int get_PositionZ()
    {
        return Result();
    }

    public int get_PrevHp()
    {
        return Result();
    }

    public int get_SiteId()
    {
        return Result();
    }

    public MysekaiUniqueID get_Uid()
    {
        return Result();
    }

    private void set_AssetBundleName(string value)
    {
        TailCall(Unresolved);
    }

    private void set_HarvestFixtureStatus(UserMysekaiSiteHarvestFixtureStatus value)
    {
        return;
    }

    private void set_Hp(int value)
    {
        return;
    }

    private void set_IsDestroyedByLastAttack(bool value)
    {
        return;
    }

    private void set_IsLastAttack(bool value)
    {
        return;
    }

    private void set_IsRareObject(bool value)
    {
        return;
    }

    private void set_LastAttackStamina(int value)
    {
        return;
    }

    private void set_MysekaiSiteAreaFixtureId(int value)
    {
        return;
    }

    private void set_MysekaiSiteHarvestFixtureType(MysekaiSiteHarvestFixtureType value)
    {
        return;
    }

    private void set_PositionX(int value)
    {
        return;
    }

    private void set_PositionZ(int value)
    {
        return;
    }

    private void set_PrevHp(int value)
    {
        return;
    }

    private void set_SiteId(int value)
    {
        return;
    }

    private void set_Uid(MysekaiUniqueID value)
    {
        TailCall(Unresolved);
    }

}
