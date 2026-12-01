// Sekai.Mysekai.HarvestModel
namespace Sekai.Mysekai;

class HarvestModel
{
    public HarvestModel(int siteId)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x0 == 0) goto B4;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AsReadOnly(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    private List<BulkHarvestTarget> BuildOrderedTargets(Vector3 avatarPosition)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B62;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        if (w0 == 0) goto B59;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x21 != 0) goto B8;
        UnresolvedCall();
        CallConstructor<Mysekai.HarvestObjectDataManager>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B62;

    B8:
        if (x21 == 0) goto B62;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        goto B15;

    B14:

    B15:
        CallIndirect(x8);
        if (x0 == 0) goto B60;
        goto B19;

    B17:

    B18:
        if (x22 == 0) goto B60;

    B19:
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        if (x22 == 0) goto B61;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);
        if (x0 == 0) goto B18;
        if (x23 == 0) goto B18;
        // cmp w8, w9
        if (ArmCondition.NE) goto B18;
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        _ = Mysekai.HarvestObjectPresenter.IsViewDestroyed;
        if ((w0 & (1UL << 0)) != 0) goto B18;
        Mysekai.BulkHarvestMasterUtility.GetTargetIdByHarvestFixtureId(/* … */);
        if (x0 == 0) goto B63;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();

    B42:
        if (x0 == 0) goto B65;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        _ = Mysekai.HarvestObjectPresenter.Position;
        _ = Mysekai.HarvestObjectPresenter.Position;
        UnresolvedCall();
        if (x19 == 0) goto B66;
        UnresolvedCall();
        goto B17;

    B46:
        if (x21 == 0) goto B54;

    B47:
        if (x9 == 0) goto B51;

    B49:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B52;
        if (ArmCondition.NE) goto B49;

    B51:
        UnresolvedCall();
        goto B53;

    B52:

    B53:
        CallIndirect(x8);

    B54:
        if (x20 != 0) goto B64;
        // cmp w22, #7
        if (ArmCondition.EQ) goto B57;
        if (w22 != 0) goto B59;

    B57:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B62;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);

    B59:
        return Result();

    B60:
        UnresolvedCall();
        goto B67;

    B61:
        UnresolvedCall();
        goto B67;

    B62:
        UnresolvedCall();

    B63:
        UnresolvedCall();
        goto B67;

    B64:
        UnresolvedCall();

    B65:
        UnresolvedCall();
        goto B67;

    B66:
        UnresolvedCall();

    B67:
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;

    B80:
        // cmp w1, #1
        if (ArmCondition.NE) goto B84;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B47;
        goto B54;

    B84:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void CalculateOrderedTargets(Vector3 avatarPosition, StaminaData currentStamina, HarvestPlayerModel harvestPlayerModel)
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
        UnresolvedCall();

    B2:
        if (x23 == 0) goto B60;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        _ = Mysekai.StaminaData.SumStamina;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        Mysekai.HarvestModel.BuildOrderedTargets(/* … */);
        if (x0 == 0) goto B60;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B10;

    B9:

    B10:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B50;
        if ((w9 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B14:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B52;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x0 == 0) goto B53;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B31;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B55;
        Mysekai.HarvestPlayerModel.GetToolDataModel(/* … */);
        if (x0 == 0) goto B9;
        // cmp w8, #0
        if (ArmCondition.LE) goto B9;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x0 == 0) goto B56;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;
        if (x8 == 0) goto B59;
        // cmp w9, #0
        if (ArmCondition.LE) goto B35;
        goto B36;

    B31:
        if (x28 == 0) goto B54;

    B33:
        if (ArmCondition.GE) goto B43;
        goto B10;

    B35:

    B36:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B37:
        // cmn w9, #1
        if (ArmCondition.EQ) goto B42;
        if (x8 == 0) goto B58;
        if (x28 == 0) goto B57;
        // cmp w9, w21
        if (ArmCondition.GE) goto B33;
        goto B10;

    B42:
        goto B10;

    B43:
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B48;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x23 == 0) goto B62;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B48:
        UnresolvedCall();
        if (x23 == 0) goto B61;
        UnresolvedCall();
        goto B10;

    B50:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B51:
        return;

    B52:
        UnresolvedCall();
        goto B63;

    B53:
        UnresolvedCall();
        goto B63;

    B54:
        UnresolvedCall();
        goto B63;

    B55:
        UnresolvedCall();
        goto B63;

    B56:
        UnresolvedCall();
        goto B63;

    B57:
        UnresolvedCall();
        goto B63;

    B58:
        UnresolvedCall();
        goto B63;

    B59:
        UnresolvedCall();
        goto B63;

    B60:
        UnresolvedCall();

    B61:
        UnresolvedCall();
        goto B63;

    B62:
        UnresolvedCall();

    B63:
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;

    B88:
        // cmp w1, #1
        if (ArmCondition.NE) goto B91;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B51;
        UnresolvedCall();

    B91:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static int CalculateTotalToolHitCount(ToolDataModel tool)
    {
        if (x0 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    private static int CompareTarget(BulkHarvestTarget a, BulkHarvestTarget b)
    {
        System.Int32.CompareTo(/* … */);
        if (w0 == 0) goto B2;
        return Result();

    B2:
        System.Single.CompareTo(/* … */);
        return Result();
    }

    public UserMysekaiSiteBulkHarvestRequest CreateBulkHarvestRequest(StaminaData currentStamina)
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
        CallConstructor<ApiData.UserMysekaiSiteBulkHarvestRequest>(/* … */);
        if (x25 == 0) goto B84;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        Mysekai.HarvestModel.CreateStaminaUsedList(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B84;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B8;

    B5:
        UnresolvedCall();

    B6:
        CallIndirect(x8);

    B7:
        if (x25 != 0) goto B81;

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B73;
        if ((w9 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B12:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B76;
        if (x24 == 0) goto B77;
        MysekaiUserDataUtility.GetHarvestSiteFixture(/* … */);
        if (x0 == 0) goto B8;
        if (x0 == 0) goto B78;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if (x0 == 0) goto B82;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<ApiData.BulkHarvestFixture>(/* … */);
        if (x27 == 0) goto B79;
        if (x26 == 0) goto B80;
        UnresolvedCall();
        Mysekai.HarvestUtility.GetTargetBeforeDrops(/* … */);
        if (x0 == 0) goto B8;
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B30;

    B29:

    B30:
        CallIndirect(x9);
        if (x0 == 0) goto B49;

    B31:
        if (x9 == 0) goto B35;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B35:
        UnresolvedCall();
        goto B37;

    B36:

    B37:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B50;
        if (x25 == 0) goto B59;
        if (x9 == 0) goto B43;

    B41:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B44;
        if (ArmCondition.NE) goto B41;

    B43:
        UnresolvedCall();
        goto B45;

    B44:

    B45:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<ApiData.MysekaiSiteHarvestResourceDrop>(/* … */);
        if (x26 == 0) goto B58;
        if (x27 == 0) goto B60;
        UnresolvedCall();
        if (x25 == 0) goto B57;
        UnresolvedCall();
        if (x25 != 0) goto B31;

    B49:
        UnresolvedCall();
        goto B83;

    B50:
        if (x26 == 0) goto B7;

    B51:
        if (x9 == 0) goto B5;

    B53:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B56;
        if (ArmCondition.NE) goto B53;
        goto B5;

    B56:
        goto B6;

    B57:
        UnresolvedCall();
        goto B83;

    B58:
        UnresolvedCall();
        goto B83;

    B59:
        UnresolvedCall();
        goto B83;

    B60:
        UnresolvedCall();
        goto B83;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;

    B70:
        // cmp w25, #1
        if (ArmCondition.NE) goto B86;
        UnresolvedCall();
        UnresolvedCall();
        if (x26 != 0) goto B51;
        goto B7;

    B73:

    B74:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B85;
        return Result();

    B76:
        UnresolvedCall();
        goto B83;

    B77:
        UnresolvedCall();
        goto B83;

    B78:
        UnresolvedCall();
        goto B83;

    B79:
        UnresolvedCall();
        goto B83;

    B80:
        UnresolvedCall();
        goto B83;

    B81:
        UnresolvedCall();
        goto B83;

    B82:
        UnresolvedCall();

    B83:

    B84:
        UnresolvedCall();

    B85:
        UnresolvedCall();

    B86:
        UnresolvedCall();
        goto B104;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;

    B103:

    B104:
        // cmp w25, #1
        if (ArmCondition.NE) goto B107;
        UnresolvedCall();
        UnresolvedCall();
        goto B74;

    B107:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private List<MysekaiStaminaUsed> CreateStaminaUsedList(StaminaData currentStamina)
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
        _ = Mysekai.StaminaData.SumStamina;
        // cmp w8, w9
        // cmp w25, w8
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<ApiData.MysekaiStaminaUsed>(/* … */);
        if (x20 == 0) goto B7;
        // cmp w9, w26
        UnresolvedCall();
        if (x19 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<ApiData.MysekaiStaminaUsed>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<ApiData.MysekaiStaminaUsed>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B7:
        UnresolvedCall();
    }

    private bool ExistsCheckedSpawnedTarget(Vector3 avatarPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.HarvestModel.BuildOrderedTargets(/* … */);
        if (x0 == 0) goto B4;
        // cmp w8, #0
        return Result();

    B4:
        UnresolvedCall();
    }

    private Nullable<int> GetRequiredToolId(int targetId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0
        return Result();

    B4:
        UnresolvedCall();
    }

    private bool IsChecked(int targetId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private BulkHarvestUnavailableReason JudgeBulkHarvestUnavailableReason(Vector3 avatarPosition, StaminaData currentStamina, HarvestPlayerModel harvestPlayerModel)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        if (w0 == 0) goto B7;

    B3:
        MysekaiUserDataUtility.IsReachedMaterialPossessionLimit(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B13;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        if (w0 != 0) goto B3;

    B7:
        goto B13;

    B8:
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B22;
        Mysekai.HarvestUserDataManager.ExistsUnspawnTresureBox(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B22;
        Mysekai.HarvestUserDataManager.IsSpawningTreasureBox(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;

    B12:

    B13:
        return Result();

    B14:
        _ = Mysekai.StaminaData.SumStamina;
        // cmp w0, #1
        if (ArmCondition.LT) goto B20;
        Mysekai.HarvestModel.CalculateOrderedTargets(/* … */);
        if (x8 == 0) goto B22;
        // cmp w8, #0
        if (ArmCondition.LE) goto B18;
        goto B13;

    B18:
        CallConstructor<Mysekai.StaminaData>(/* … */);
        Mysekai.HarvestModel.CalculateOrderedTargets(/* … */);
        if (x8 == 0) goto B22;
        // cmp w8, #0
        if (ArmCondition.LE) goto B21;

    B20:
        goto B13;

    B21:
        Mysekai.HarvestModel.ExistsCheckedSpawnedTarget(/* … */);
        // cmp w0, #0
        goto B13;

    B22:
        UnresolvedCall();
    }

    public void LoadFromLocalSettings()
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

    B2:
        Mysekai.HarvestModel.RefreshMasterCache(/* … */);
        if (x0 == 0) goto B23;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B10;
        if (x0 == 0) goto B23;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.UnionWith(/* … */);

    B9:
        return;

    B10:
        if (x0 == 0) goto B23;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        if (x0 == 0) goto B23;
        System.Collections.Generic.Dictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B13:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B17:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B22;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B13;

    B21:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        return;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        goto B26;
        goto B26;
        goto B26;

    B26:
        // cmp w1, #1
        if (ArmCondition.NE) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B9;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RecalculateBulkHarvestAvailability(Vector3 avatarPosition, StaminaData currentStamina, HarvestPlayerModel harvestPlayerModel)
    {
        Mysekai.HarvestModel.JudgeBulkHarvestUnavailableReason(/* … */);
        return;
    }

    private void RefreshMasterCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        Mysekai.BulkHarvestMasterUtility.GetOrderedTargetIds(/* … */);
        if (x0 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        Mysekai.BulkHarvestMasterUtility.GetRequiredToolId(/* … */);
        if (x23 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B7;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public string get_BulkHarvestCompleteEffectAssetBundleName()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.AssetBundleNames.GetSiteMoveEffectAssetName);

    B3:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.AssetBundleNames.GetSiteMoveEffectAssetName);
    }

    public string get_BulkHarvestCompleteEffectFileName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public string get_BulkHarvestRewardSEAssetBundleName()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        _ = ClientConfig.Mysekai.BulkHarvestRewardAcbFileName;
        if (w9 == 0) goto B4;

    B2:
        TailCall(Sekai.AssetBundleNames.GetMysekaiSEAssetBundleName);

    B3:
        UnresolvedCall();
        _ = ClientConfig.Mysekai.BulkHarvestRewardAcbFileName;
        if (w9 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.AssetBundleNames.GetMysekaiSEAssetBundleName);
    }

    public string get_BulkHarvestToolTimelineAssetBundleName()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.AssetBundleNames.GetMysekaiPlayerMotionName);

    B3:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.AssetBundleNames.GetMysekaiPlayerMotionName);
    }

    public string get_BulkHarvestToolTimelineFileName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public BulkHarvestUnavailableReason get_BulkHarvestUnavailableReason()
    {
        return Result();
    }

    public bool get_ExistsStaminaShortageExcludedTarget()
    {
        return Result();
    }

    public bool get_ExistsToolShortageExcludedTarget()
    {
        return Result();
    }

    public IReadOnlyList<BulkHarvestTarget> get_OrderedTargets()
    {
        return Result();
    }

    public int get_TotalConsumedStamina()
    {
        return Result();
    }

    private void set_BulkHarvestUnavailableReason(BulkHarvestUnavailableReason value)
    {
        return;
    }

    private void set_ExistsStaminaShortageExcludedTarget(bool value)
    {
        return;
    }

    private void set_ExistsToolShortageExcludedTarget(bool value)
    {
        return;
    }

    private void set_TotalConsumedStamina(int value)
    {
        return;
    }

}
