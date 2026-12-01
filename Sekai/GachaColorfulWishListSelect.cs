// Sekai.GachaColorfulWishListSelect
namespace Sekai;

class GachaColorfulWishListSelect
{
    public GachaColorfulWishListSelect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public bool AddDetail(GachaDetailWishType flameType, MasterGachaDetail detail)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B6:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B10;
        // cmp w21, w8
        if (ArmCondition.LT) goto B6;

    B9:
        return Result();

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B13;
        if (x22 == 0) goto B13;
        GachaColorfulWishListSelectCell.Setup(/* … */);
        return Result();

    B13:
        UnresolvedCall();
    }

    private void CreateCell(int createCount, GachaDetailWishType flameType, List<MasterGachaDetail> details)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #1
        if (ArmCondition.LT) goto B11;

    B4:
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w23, w0
        if (ArmCondition.GE) goto B7;
        System.Linq.Enumerable.ElementAt<__Il2CppFullySharedGenericType>(/* … */);
        goto B8;

    B7:

    B8:
        GachaColorfulWishListSelectCell.Setup(/* … */);
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B12;
        UnresolvedCall();
        // cmp w21, w23
        if (ArmCondition.NE) goto B4;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void CreateFixedCell(List<KeyValuePair<GachaDetailWishType, MasterGachaDetail>> details, int createCount)
    {
        // Generated implementations: 2, 404 bytes total.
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
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x23 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x23 != 0) goto B15;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        GachaColorfulWishListSelect.CreateCell(/* … */);
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    private void CreateNormalCell(List<KeyValuePair<GachaDetailWishType, MasterGachaDetail>> details, int createCount)
    {
        // Generated implementations: 2, 404 bytes total.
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
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x23 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x23 != 0) goto B15;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        GachaColorfulWishListSelect.CreateCell(/* … */);
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    private void CreateSpecialCell(List<KeyValuePair<GachaDetailWishType, MasterGachaDetail>> details, int createCount)
    {
        // Generated implementations: 2, 404 bytes total.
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
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x23 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x23 != 0) goto B15;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        GachaColorfulWishListSelect.CreateCell(/* … */);
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    public List<MasterGachaDetail> GetAllDetailList()
    {
        // Generated implementations: 1, 32 bytes total.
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x20 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B20;
        // cmp w8, #1
        if (x20 == 0) goto B16;
        if (ArmCondition.LT) goto B18;

    B13:
        if (x8 == 0) goto B20;
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LT) goto B13;
        goto B18;

    B16:
        if (ArmCondition.GE) goto B19;

    B17:

    B18:
        return Result();

    B19:

    B20:
        UnresolvedCall();
    }

    public int GetDetailCount()
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        TailCall(ImprovedLinq.Count<__Il2CppFullySharedGenericType>);
    }

    public int[] GetDetailIds(GachaDetailWishType selectType)
    {
        // Generated implementations: 1, 52 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B21;
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if (x20 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B17;

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B43:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B30;
        UnresolvedCall();
        goto B8;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B22;

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B19:
        if (x19 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B21:
        UnresolvedCall();

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        if ((w9 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B29;

    B28:
        UnresolvedCall();
        goto B32;

    B29:
        if (x8 != 0) goto B31;

    B30:
        UnresolvedCall();
        goto B32;

    B31:
        UnresolvedCall();

    B32:
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B39;

    B39:
        // cmp w1, #1
        if (ArmCondition.NE) goto B42;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public List<MasterGachaDetail> GetNoFixedDetailList()
    {
        // Generated implementations: 2, 72 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x20 != 0) goto B15;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    public GachaDetailWishType GetSelectedCardCellType(MasterGachaDetail detail)
    {
        // Generated implementations: 1, 384 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B24;
        UnresolvedCall();
        if (x0 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B38:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B40;

    B39:
        if ((w9 & (1UL << 0)) != 0) goto B40;

    B15:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B18:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B5;
        System.Linq.Enumerable.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B25;
        goto B22;

    B21:

    B22:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B23:
        return Result();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;

    B42:
        // cmp w1, #1
        if (ArmCondition.NE) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B44;
        goto B23;

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Initialize(List<KeyValuePair<GachaDetailWishType, MasterGachaDetail>> details, GachaColorfulWishListSelect.SelectCountData countData, Action<object> onClickCell, Action<object> onLongPressCell)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CP.GameObjectUtility.DestroyInTransform(/* … */);
        GachaColorfulWishListSelect.CreateFixedCell(/* … */);
        GachaColorfulWishListSelect.CreateSpecialCell(/* … */);
        GachaColorfulWishListSelect.CreateNormalCell(/* … */);
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 == 0) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public bool RemoveDetail(GachaDetailWishType flameType, MasterGachaDetail detail)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B43;
        if (x0 == 0) goto B42;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B42;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;
        goto B8;

    B7:
        // cmp w20, w8
        if (ArmCondition.GE) goto B16;

    B8:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B42;
        if (x8 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B42;
        // cmp x8, x21
        if (ArmCondition.NE) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B42;
        UnresolvedCall();
        if (x0 == 0) goto B42;
        GachaSelectCellThumbnail.Clear(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B17;
        goto B43;

    B16:
        // cmp w20, w8
        if (ArmCondition.GE) goto B43;

    B17:
        goto B20;

    B18:
        GachaSelectCellThumbnail.Clear(/* … */);

    B19:
        // cmp w26, w8
        if (ArmCondition.GE) goto B43;

    B20:
        // cmp w26, w8
        if (ArmCondition.GE) goto B37;
        goto B23;

    B22:
        // cmp w22, w8
        if (ArmCondition.GE) goto B37;

    B23:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B42;
        if (x8 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B42;
        if (x8 != 0) goto B22;
        if (x27 == 0) goto B42;
        if (x8 == 0) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B42;
        // cmp w23, w8
        if (ArmCondition.EQ) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B42;
        // cmp w23, w8
        if (ArmCondition.NE) goto B22;

    B33:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B42;
        if (x23 == 0) goto B42;
        GachaColorfulWishListSelectCell.Setup(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B42;
        GachaSelectCellThumbnail.Clear(/* … */);

    B37:
        // cmp w20, w8
        if (ArmCondition.GE) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B42;
        if (x8 != 0) goto B19;

    B40:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B42;
        UnresolvedCall();
        if (x0 != 0) goto B18;

    B42:
        UnresolvedCall();

    B43:
        return Result();
    }

    public void Reset()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B27:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B16;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B4;
        UnresolvedCall();
        if (x0 == 0) goto B17;
        GachaSelectCellThumbnail.Clear(/* … */);
        goto B4;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();
        goto B18;

    B17:
        UnresolvedCall();

    B18:

    B19:
        UnresolvedCall();
        goto B23;
        goto B23;
        goto B23;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B15;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public Dictionary<GachaDetailWishType, List<GachaColorfulWishListSelectCell>> get_TypeToCellList()
    {
        return Result();
    }

}
