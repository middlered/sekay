// Sekai.Mysekai.HarvestPlayerModel
namespace Sekai.Mysekai;

class HarvestPlayerModel
{
    public HarvestPlayerModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B4:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.UserStaminaLocalData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.HarvestPlayerLocalData>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AsReadOnly(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    public void AddActiveStamina(StaminaData staminaData)
    {
        Mysekai.StaminaData.op_Addition(/* … */);
        return;
    }

    public void DecreaseCountAndResetDurability()
    {
        if (x8 == 0) goto B8;
        if (x19 == 0) goto B4;
        if (w8 == 0) goto B5;
        if ((w8 & (1UL << 31)) != 0) goto B9;

    B4:
        return;

    B5:
        Mysekai.ToolDataModel.DecreaseToolCount(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;
        TailCall(Sekai.Mysekai.ToolDataModel.ResetDurability);

    B7:
        TailCall(Sekai.Mysekai.HarvestPlayerModel.DeleteToolData);

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Exception>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private int DecreaseHarvestObjectHp(int decreaseHp)
    {
        if ((w8 & (1UL << 0)) == 0) goto B16;
        if (x0 == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B14;

    B16:
        UnresolvedCall();
        if (x0 != 0) goto B2;

    B5:
        UnresolvedCall();
        CallConstructor<Mysekai.HarvestObjectDataManager>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B14;

    B6:
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B14;

    B18:
        Mysekai.HarvestObjectDataManager.GetHarvestObjectPresenter(/* … */);
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B12;
        // cmp w9, #1
        if (ArmCondition.NE) goto B12;

    B12:
        return Result();

    B20:
        if (x0 != 0) goto B18;

    B14:
        UnresolvedCall();
    }

    public void DecreaseStamina(int decreaseHp)
    {
        Mysekai.HarvestPlayerModel.DecreaseHarvestObjectHp(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.UserStaminaLocalData.DecreaseStamina);

    B2:
        UnresolvedCall();
    }

    public void DecreaseToolDurability()
    {
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;
        TailCall(Sekai.Mysekai.ToolDataModel.DecreaseDurability);

    B4:
        return;

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Exception>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private void DeleteToolData()
    {
        // Generated implementations: 1, 64 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B11;
        if (x20 == 0) goto B11;
        UnresolvedCall();
        if (x8 == 0) goto B6;
        if (w8 == 0) goto B7;

    B6:
        return;

    B7:
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll(/* … */);
        if (x0 == 0) goto B11;
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
    }

    public void Dispose()
    {
        TailCall(Unresolved);
    }

    public int GetTargetToolDamage(ToolDataModel toolDataModel)
    {
        if (x1 == 0) goto B7;
        if (x8 == 0) goto B8;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private List<ToolDataModel> GetTargetTools(MysekaiToolType toolType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B5;
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B5:
        UnresolvedCall();
    }

    public List<ToolDataModel> GetTargetTools()
    {
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B5;
        TailCall(Sekai.Mysekai.HarvestPlayerModel.GetTargetTools);

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    public ToolDataModel GetToolDataModel(int toolId)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B5;
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    public Dictionary<MysekaiToolType, int> GetUsedTools()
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
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if ((w9 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B42:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B43:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B44:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B29;
        if (x19 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B5;

    B25:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B26:
        return Result();

    B27:
        UnresolvedCall();
        goto B30;

    B28:
        UnresolvedCall();
        goto B30;

    B29:
        UnresolvedCall();

    B30:

    B31:
        UnresolvedCall();
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;

    B38:
        // cmp w1, #1
        if (ArmCondition.NE) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B26;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void RefreshToolList(IEnumerable<UserMysekaiTool> userToolList, MasterMysekaiTool[] masterMysekaiTools)
    {
        // Generated implementations: 1, 48 bytes total.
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
        if (x8 == 0) goto B53;
        if (x22 == 0) goto B53;
        UnresolvedCall();
        if (w0 == 0) goto B7;
        // cmp w2, #1
        if (ArmCondition.LT) goto B8;
        System.Array.Clear(/* … */);
        goto B8;

    B7:

    B8:
        if (x21 == 0) goto B53;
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

    B16:
        if (x21 == 0) goto B46;
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        goto B23;

    B22:

    B23:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B36;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B48;
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        goto B31;

    B30:

    B31:
        CallIndirect(x8);
        if (x21 == 0) goto B50;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B47;
        UnresolvedCall();
        CallConstructor<Mysekai.ToolDataModel>(/* … */);
        if (x8 == 0) goto B51;
        if (x0 == 0) goto B49;
        UnresolvedCall();
        goto B16;

    B36:
        if (x20 == 0) goto B44;

    B37:
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        goto B43;

    B42:

    B43:
        CallIndirect(x8);

    B44:
        if (x19 != 0) goto B54;
        return;

    B46:
        UnresolvedCall();
        goto B52;

    B47:
        UnresolvedCall();
        goto B52;

    B48:
        UnresolvedCall();
        goto B52;

    B49:
        UnresolvedCall();
        goto B52;

    B50:
        UnresolvedCall();
        goto B52;

    B51:
        UnresolvedCall();

    B52:

    B53:
        UnresolvedCall();

    B54:
        UnresolvedCall();
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;

    B71:
        // cmp w1, #1
        if (ArmCondition.NE) goto B73;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B37;
        goto B44;

    B73:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RefreshUsedTool(Dictionary<MysekaiToolType, int> usedTools, UserMysekaiTool[] userMysekaiTools, MasterMysekaiTool[] masterMysekaiTools)
    {
        // Generated implementations: 3, 696 bytes total.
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

    B2:
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x22 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B49:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B50:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B26;
        UnresolvedCall();
        CallConstructor<Mysekai.ToolDataModel>(/* … */);
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B6;

    B23:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B24:
        return;

    B25:
        UnresolvedCall();
        goto B29;

    B26:
        UnresolvedCall();
        goto B29;

    B27:
        UnresolvedCall();
        goto B29;

    B28:
        UnresolvedCall();

    B29:

    B30:
        UnresolvedCall();
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;

    B51:
        // cmp w1, #1
        if (ArmCondition.NE) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B24;
        UnresolvedCall();

    B54:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RefreshUserDataFromServer(UserMysekaiStamina userMysekaiStamina, UserMysekaiTool[] toolList, MasterMysekaiTool[] masterMysekaiTools, StaminaData unSynchronizedStamina)
    {
        if (x1 == 0) goto B3;
        if (x0 == 0) goto B3;
        Mysekai.UserStaminaLocalData.UpdateStamina(/* … */);
        TailCall(Sekai.Mysekai.HarvestPlayerModel.RefreshToolList);

    B3:
        UnresolvedCall();
    }

    public void ResetActiveStamina()
    {
        _ = Mysekai.StaminaData.Zero;
        return;
    }

    public void SetAppropriateToolData(MysekaiSiteHarvestFixtureType targetObjectType)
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

    B2:
        Mysekai.HarvestUtility.MaterialTypeToToolType(/* … */);
        // cmn w20, #1
        if (ArmCondition.EQ) goto B15;
        if (x0 == 0) goto B30;
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B10;
        if (x1 == 0) goto B30;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;
        if (x0 == 0) goto B30;
        goto B29;

    B10:
        Mysekai.HarvestPlayerModel.GetTargetTools(/* … */);
        if (x0 == 0) goto B30;
        if (w8 == 0) goto B27;
        if (w9 == 0) goto B34;
        if (x1 != 0) goto B38;
        goto B35;

    B15:
        if (x0 == 0) goto B30;
        TailCall(Unresolved);

    B34:
        UnresolvedCall();
        if (x1 != 0) goto B38;

    B35:
        if (w10 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B38:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B27;
        if (w8 == 0) goto B27;
        if (x0 == 0) goto B30;
        UnresolvedCall();
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B27:
        if (x0 == 0) goto B30;

    B29:
        UnresolvedCall();
        return;

    B30:
        UnresolvedCall();
    }

    public void SetBeforeUserMysekaiStamina(StaminaData staminaData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.UserStaminaLocalData>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.UserStaminaLocalData.UpdateStamina);

    B4:
        UnresolvedCall();
    }

    public void SetSelectTool(ToolDataModel selectToolModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x19 == 0) goto B8;
        if (x9 == 0) goto B8;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B8;
        UnresolvedCall();
        return;

    B8:
        UnresolvedCall();
    }

    public void SetTargetHarvestBaseView(HarvestBaseView harvestBaseView)
    {
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public void UpdateStamina(UserMysekaiStamina userMysekaiStamina)
    {
        if (x1 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.UserStaminaLocalData.UpdateStamina);

    B3:
        UnresolvedCall();
    }

    public StaminaData get_ActiveStamina()
    {
        return Result();
    }

    public UserStaminaLocalData get_BeforeUserMysekaiStaminaLocal()
    {
        return Result();
    }

    public bool get_ExistsTargetHarvestBase()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (w8 == 0) goto B5;
        TailCall(UnityEngine.Object.op_Inequality);

    B5:
        UnresolvedCall();
        TailCall(UnityEngine.Object.op_Inequality);

    B6:
        UnresolvedCall();
    }

    private HarvestPlayerLocalData get_HarvestPlayerLocalData()
    {
        return Result();
    }

    public bool get_IsAutoChangedTool()
    {
        return Result();
    }

    public ToolDataModel get_SelectToolDataModel()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public MysekaiUniqueID get_TargetHarvestUid()
    {
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B7;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public UserStaminaLocalData get_UserMysekaiStaminaLocal()
    {
        return Result();
    }

    public IReadOnlyList<ToolDataModel> get_UserToolList()
    {
        return Result();
    }

    private void set_ActiveStamina(StaminaData value)
    {
        return;
    }

    private void set_BeforeUserMysekaiStaminaLocal(UserStaminaLocalData value)
    {
        TailCall(Unresolved);
    }

    private void set_HarvestPlayerLocalData(HarvestPlayerLocalData value)
    {
        TailCall(Unresolved);
    }

    public void set_IsAutoChangedTool(bool value)
    {
        return;
    }

    // Generated implementations without a unique parent method: 1.
}
