// Sekai.AreaMobResourceContainer
namespace Sekai;

class AreaMobResourceContainer
{
    public AreaMobResourceContainer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public void AddPool(AreaMobResourceContainer.MobType type, AreaDataController areaDataController, CharacterCacheData mobResource, AreaClock clock, int count)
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        AssetManager.GetCacheGameObject(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B5:
        if (x8 == 0) goto B33;
        if ((w8 & (1UL << 0)) == 0) goto B34;

    B7:
        if (w8 == 0) goto B35;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        TailCall(CP.LogUtility.LogError);

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B14:
        if (x21 == 0) goto B37;
        if (x0 == 0) goto B37;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        CallConstructor<ResourcePool<__Il2CppFullySharedGenericType>>(/* … */);
        if (x26 == 0) goto B37;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B37;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x26 == 0) goto B37;
        // cmp w19, #1
        if (ArmCondition.LT) goto B32;
        goto B27;

    B45:
        AreaObjectCharacter.DuplicateWalkPathMobSetup(/* … */);
        AreaObjectCharacter.set_Enabled(/* … */);
        CallIndirect(x9);
        if (ArmCondition.EQ) goto B32;

    B27:
        CP.GameObjectUtility.Instantiate(/* … */);
        _ = ResourcePool<__Il2CppFullySharedGenericType>.Count;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x25 == 0) goto B37;
        UnityEngine.Object.set_name(/* … */);
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x25 == 0) goto B37;
        UnresolvedCall();
        _ = ResourcePool<__Il2CppFullySharedGenericType>.Count;
        if (w0 == 0) goto B30;
        ResourcePool<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B37;
        goto B45;

    B30:
        if (x24 == 0) goto B37;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        goto B45;

    B32:
        return;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B37:
        UnresolvedCall();
    }

    public void DestroyPool(string assetBundleNameBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B9;
        CallIndirect(x9);

    B7:
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public void DestroyPoolAll()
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
        if (x0 == 0) goto B24;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B24;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B5:
        CallIndirect(x9);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B34:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B22;

    B14:
        _ = ResourcePool<__Il2CppFullySharedGenericType>.Count;
        // cmp w21, w0
        if (ArmCondition.GE) goto B5;
        ResourcePool<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x28 == 0) goto B21;
        if (x0 == 0) goto B21;
        SpineModel.Unload(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B14;

    B18:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B19:
        CP.GameObjectUtility.DestroyInTransform(/* … */);
        if (x0 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        return;

    B21:
        UnresolvedCall();
        goto B23;

    B22:
        UnresolvedCall();

    B23:

    B24:
        UnresolvedCall();
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;

    B37:
        // cmp w1, #1
        if (ArmCondition.NE) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void DumpPool()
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
        if (x0 == 0) goto B19;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B17;
        _ = ResourcePool<__Il2CppFullySharedGenericType>.Count;
        goto B5;

    B14:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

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
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;

    B29:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B15;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public AreaObjectCharacter GetResource(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        AreaMobResourceContainer.GetResourceRandom(/* … */);

    B4:
        return Result();

    B5:
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        goto B4;

    B10:
        UnresolvedCall();
        goto B26;

    B11:
        UnresolvedCall();
        goto B26;

    B12:
        UnresolvedCall();
        goto B26;
        goto B19;
        goto B19;
        goto B19;
        goto B19;
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        CP.LogUtility.LogException(/* … */);

    B24:
        AreaMobResourceContainer.GetResourceRandom(/* … */);
        return Result();

    B25:
        UnresolvedCall();
        UnresolvedCall();

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
    }

    public AreaObjectCharacter GetResourceRandom()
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
        if (x0 == 0) goto B36;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        if (x0 == 0) goto B36;
        _ = System.Collections.Generic.Dictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        UnityEngine.Random.Range(/* … */);
        if (x0 == 0) goto B36;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        if (x0 == 0) goto B36;
        _ = System.Collections.Generic.Dictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        if (w0 == 0) goto B11;
        if (x19 == 0) goto B36;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        System.Linq.Enumerable.ElementAt<__Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if (x0 == 0) goto B36;
        CallIndirect(x9);
        return Result();

    B11:
        if (x8 == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B13:
        if (w8 == 0) goto B30;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        goto B27;

    B19:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B21:
        if (w8 == 0) goto B34;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:

    B27:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B36:
        UnresolvedCall();
    }

    public AreaObjectCharacter GetResourceRandom(AreaMobResourceContainer.MobType type)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B26;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>(/* … */);
        UnityEngine.Random.Range(/* … */);
        if (x0 == 0) goto B27;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B55:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B24;
        // cmp w8, w9
        if (ArmCondition.NE) goto B7;
        // cmp w24, w21
        if (ArmCondition.NE) goto B7;
        CallIndirect(x9);
        goto B18;

    B17:

    B18:

    B19:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B29;
        if (w22 == 0) goto B22;
        // cmp w22, #6
        if (ArmCondition.NE) goto B23;

    B22:
        AreaMobResourceContainer.GetResourceRandom(/* … */);

    B23:
        return Result();

    B24:
        UnresolvedCall();
        goto B53;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        goto B53;

    B27:
        UnresolvedCall();
        goto B53;

    B28:
        UnresolvedCall();
        goto B53;

    B29:
        UnresolvedCall();
        goto B53;
        goto B43;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;

    B40:
        goto B47;
        goto B43;
        goto B43;

    B43:
        // cmp w21, #1
        if (ArmCondition.NE) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        goto B19;

    B46:
        UnresolvedCall();

    B47:
        // cmp w21, #1
        if (ArmCondition.NE) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        CP.LogUtility.LogException(/* … */);
        goto B22;

    B52:
        UnresolvedCall();
        UnresolvedCall();

    B53:
        UnresolvedCall();

    B54:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Initialize(Transform backyard, GameObject characterPrefab)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public Dictionary<string, AreaMobPool> get_PoolMap()
    {
        return Result();
    }

    // Generated implementations without a unique parent method: 1.
}
