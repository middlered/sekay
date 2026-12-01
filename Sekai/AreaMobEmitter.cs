// Sekai.AreaMobEmitter
namespace Sekai;

class AreaMobEmitter
{
    public AreaMobEmitter()
    {
        TailCall(System.Object..ctor);
    }

    public void FadeInAllMob(float duration = 0.125, float delay = 0.125)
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
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B38:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B24;
        goto B15;

    B14:

    B15:
        _ = ResourcePool<__Il2CppFullySharedGenericType>.Count;
        // cmp w20, w0
        if (ArmCondition.GE) goto B6;
        ResourcePool<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B22;
        if (w8 == 0) goto B14;
        ResourcePool<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B23;
        AreaObjectCharacter.ViewFadeInAll(/* … */);
        goto B14;

    B20:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:
        return;

    B22:
        UnresolvedCall();
        goto B25;

    B23:
        UnresolvedCall();
        goto B25;

    B24:
        UnresolvedCall();

    B25:

    B26:
        UnresolvedCall();
        goto B40;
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
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B21;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void FadeOutAllMob(float duration = 0.125, float delay = 0.125)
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
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B38:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B24;
        goto B15;

    B14:

    B15:
        _ = ResourcePool<__Il2CppFullySharedGenericType>.Count;
        // cmp w20, w0
        if (ArmCondition.GE) goto B6;
        ResourcePool<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B22;
        if (w8 == 0) goto B14;
        ResourcePool<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B23;
        AreaObjectCharacter.ViewFadeOutAll(/* … */);
        goto B14;

    B20:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:
        return;

    B22:
        UnresolvedCall();
        goto B25;

    B23:
        UnresolvedCall();
        goto B25;

    B24:
        UnresolvedCall();

    B25:

    B26:
        UnresolvedCall();
        goto B40;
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
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B21;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private MasterCostume2d GetSkin(int character2dId, int costumeGroupId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #1
        // cmp w20, #0
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B14;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterCharacter2D(/* … */);
        if (x0 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterCostume2d(/* … */);
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B14;

    B13:
        UnresolvedCall();
        CallConstructor<ApiData.MasterCostume2d>(/* … */);

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    public void Initialize(AreaMobResourceContainer mobPool)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B31;
        if (x0 == 0) goto B31;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B67;
        if ((w9 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B54;

    B41:
        if ((w9 & (1UL << 0)) != 0) goto B54;

    B11:
        UnresolvedCall();

    B54:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B29;
        goto B56;

    B14:

    B56:
        _ = ResourcePool<__Il2CppFullySharedGenericType>.Count;
        // cmp w22, w0
        if (ArmCondition.GE) goto B6;
        ResourcePool<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B28;
        if ((w8 & (1UL << 0)) != 0) goto B60;
        UnresolvedCall();

    B60:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B63;
        UnresolvedCall();

    B63:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B14;

    B67:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B68:
        return;

    B28:
        UnresolvedCall();
        goto B30;

    B29:
        UnresolvedCall();

    B30:

    B31:
        UnresolvedCall();
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;

    B48:
        // cmp w1, #1
        if (ArmCondition.NE) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B68;
        UnresolvedCall();

    B51:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void InitializeForDebug(AreaMobResourceContainer mobPool)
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

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B34;
        if (x0 == 0) goto B34;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B34;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B71;
        if ((w9 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B59;

    B46:
        if ((w9 & (1UL << 0)) != 0) goto B59;

    B11:
        UnresolvedCall();

    B59:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B32;
        goto B60;

    B14:

    B60:
        _ = ResourcePool<__Il2CppFullySharedGenericType>.Count;
        // cmp w22, w0
        if (ArmCondition.GE) goto B6;
        ResourcePool<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        ResourcePool<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B31;
        if ((w8 & (1UL << 0)) != 0) goto B64;
        UnresolvedCall();

    B64:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B67;
        UnresolvedCall();

    B67:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B14;

    B71:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B72:
        return;

    B31:
        UnresolvedCall();
        goto B33;

    B32:
        UnresolvedCall();

    B33:

    B34:
        UnresolvedCall();
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;

    B53:
        // cmp w1, #1
        if (ArmCondition.NE) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B72;
        UnresolvedCall();

    B56:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnFinishWalkPath(AreaObjectCharacter mob)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B6:
        if (x19 == 0) goto B12;
        _ = UnityEngine.Component.transform;
        if (w9 == 0) goto B16;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B17:
        TailCall(Sekai.AreaObjectCharacter.StopMob);

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void PauseAllMob()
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
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B45:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B28;
        goto B16;

    B14:

    B15:

    B16:
        _ = ResourcePool<__Il2CppFullySharedGenericType>.Count;
        // cmp w21, w0
        if (ArmCondition.GE) goto B6;
        ResourcePool<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B26;
        SpineModel.PauseAnimation(/* … */);
        ResourcePool<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        ResourcePool<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 != 0) goto B14;
        UnresolvedCall();
        goto B29;

    B23:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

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
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;

    B46:
        // cmp w1, #1
        if (ArmCondition.NE) goto B49;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B24;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RecallAll()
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
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B59;
        if ((w9 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B40:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B26;
        goto B15;

    B14:

    B15:
        _ = ResourcePool<__Il2CppFullySharedGenericType>.Count;
        // cmp w21, w0
        if (ArmCondition.GE) goto B6;
        ResourcePool<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B25;
        if (x8 == 0) goto B14;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B25;
        UnityEngine.Transform.set_parent(/* … */);
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B25;
        UnityEngine.Transform.set_parent(/* … */);
        if (x0 == 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        AreaObjectCharacter.set_Enabled(/* … */);
        goto B14;

    B59:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B60:
        return;

    B25:
        UnresolvedCall();
        goto B27;

    B26:
        UnresolvedCall();

    B27:

    B28:
        UnresolvedCall();
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;

    B45:
        // cmp w1, #1
        if (ArmCondition.NE) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B60;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ResumeAllMob()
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
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B45:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B28;
        goto B16;

    B14:

    B15:

    B16:
        _ = ResourcePool<__Il2CppFullySharedGenericType>.Count;
        // cmp w21, w0
        if (ArmCondition.GE) goto B6;
        ResourcePool<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B26;
        SpineModel.ResumeAnimation(/* … */);
        ResourcePool<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B27;
        // cmp w8, #3
        if (ArmCondition.NE) goto B15;
        ResourcePool<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 != 0) goto B14;
        UnresolvedCall();
        goto B29;

    B23:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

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
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;

    B46:
        // cmp w1, #1
        if (ArmCondition.NE) goto B49;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B24;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(List<PanoramaAreaWalkPathData> pathList, Transform dynamicObjParent, Transform viewObjParent, Transform backyardParent, AreaClock areaClock, AreaDataController areaDataController)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B163;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B163:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x25 == 0) goto B70;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B132;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B164;

    B132:
        if ((w9 & (1UL << 0)) != 0) goto B164;

    B9:
        UnresolvedCall();

    B164:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x25 == 0) goto B65;
        UnityEngine.Random.Range(/* … */);
        if (x21 == 0) goto B66;
        UnresolvedCall();
        if (x0 == 0) goto B67;
        UnresolvedCall();
        goto B4;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B135:
        if ((w8 & (1UL << 0)) == 0) goto B57;
        if (x24 == 0) goto B70;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B70;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x25 == 0) goto B55;

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B56;
        if ((w9 & (1UL << 0)) != 0) goto B137;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B137:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B29;
        // cmp w2, #1
        if (ArmCondition.LT) goto B138;
        System.Array.Clear(/* … */);
        goto B138;

    B29:

    B138:
        if (x26 == 0) goto B68;
        if (x8 == 0) goto B69;
        UnityEngine.Random.Range(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B20;

    B34:
        if (x0 == 0) goto B58;
        _ = PanoramaAreaWalkPathData.Snippets;
        if (x0 == 0) goto B59;
        UnityEngine.Random.Range(/* … */);
        UnityEngine.Random.Range(/* … */);
        if (x21 != 0) goto B140;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B140:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B34;
        // cmp w19, w0
        if (ArmCondition.NE) goto B54;
        goto B20;

    B42:
        UnresolvedCall();
        if (x0 == 0) goto B63;
        PanoramaAreaWalkPathData.GetEmitMob(/* … */);
        AreaMobEmitter.GetSkin(/* … */);
        if (x0 == 0) goto B61;
        if (x8 == 0) goto B62;
        AreaMobResourceContainer.GetResource(/* … */);
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B52;
        if (x21 == 0) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B60;
        UnresolvedCall();
        if (x8 == 0) goto B60;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        AreaObjectCharacter.PrewarmMob(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);

    B52:
        if (x8 == 0) goto B64;
        UnityEngine.Random.Range(/* … */);
        // cmp w19, w0
        if (ArmCondition.EQ) goto B20;

    B54:
        goto B34;

    B55:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B71;

    B56:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B57:
        return;

    B58:
        UnresolvedCall();
        goto B129;

    B59:
        UnresolvedCall();
        goto B129;

    B60:
        UnresolvedCall();
        goto B129;

    B61:
        UnresolvedCall();
        goto B129;

    B62:
        UnresolvedCall();
        goto B129;

    B63:
        UnresolvedCall();
        goto B129;

    B64:
        UnresolvedCall();
        goto B129;

    B65:
        UnresolvedCall();
        goto B129;

    B66:
        UnresolvedCall();
        goto B129;

    B67:
        UnresolvedCall();
        goto B129;

    B68:
        UnresolvedCall();
        goto B129;

    B69:
        UnresolvedCall();
        goto B129;

    B70:
        UnresolvedCall();

    B71:
        if ((w8 & (1UL << 0)) != 0) goto B73;
        UnresolvedCall();

    B73:
        if ((w8 & (1UL << 0)) != 0) goto B75;
        UnresolvedCall();

    B75:
        UnresolvedCall();
        UnresolvedCall();
        goto B129;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B175;
        goto B175;
        goto B175;
        goto B175;
        goto B175;
        goto B175;
        goto B175;
        goto B151;
        goto B151;
        goto B151;
        goto B175;

    B175:
        // cmp w1, #1
        if (ArmCondition.NE) goto B178;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B135;
        UnresolvedCall();

    B178:
        UnresolvedCall();
        goto B127;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;

    B151:
        // cmp w1, #1
        if (ArmCondition.NE) goto B153;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B57;
        UnresolvedCall();

    B153:
        goto B126;

    B126:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B128;

    B127:
        UnresolvedCall();

    B128:
        UnresolvedCall();

    B129:
        UnresolvedCall();
    }

    public void UpdateParam()
    {
        if ((w8 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B57:
        // cmp w8, #1
        if (ArmCondition.NE) goto B26;
        if (x0 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if ((w9 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B59:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B71;
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, #0.0
        if (ArmCondition.HI) goto B5;
        if (x0 == 0) goto B30;
        PanoramaAreaWalkPathData.GetEmitMob(/* … */);
        AreaMobEmitter.GetSkin(/* … */);
        if (x0 == 0) goto B31;
        if (x8 == 0) goto B29;
        AreaMobResourceContainer.GetResource(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B28;
        UnresolvedCall();
        if (x8 == 0) goto B28;
        AreaObjectCharacter.PlayMob(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);

    B23:
        if (x8 == 0) goto B32;
        UnityEngine.Random.Range(/* … */);
        goto B5;

    B25:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B26:
        return;

    B71:
        UnresolvedCall();
        goto B34;

    B28:
        UnresolvedCall();
        goto B34;

    B29:
        UnresolvedCall();
        goto B34;

    B30:
        UnresolvedCall();
        goto B34;

    B31:
        UnresolvedCall();
        goto B34;

    B32:
        UnresolvedCall();
        goto B34;

    B33:
        UnresolvedCall();

    B34:
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;

    B53:
        // cmp w1, #1
        if (ArmCondition.NE) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B26;
        UnresolvedCall();

    B56:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool get_Enabled()
    {
        return Result();
    }

    public void set_Enabled(bool value)
    {
        return;
    }

}
