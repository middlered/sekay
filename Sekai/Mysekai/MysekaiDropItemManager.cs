// Sekai.Mysekai.MysekaiDropItemManager
namespace Sekai.Mysekai;

class MysekaiDropItemManager
{
    public MysekaiDropItemManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public void AddDropItem(MysekaiAreaDropItemView itemView)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        if (x0 == 0) goto B7;
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    public UniTask AllCollectCollisionDropItemAsync()
    {
        // Async MoveNext: 1896 bytes, 110 blocks, 41 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Mysekai.HarvestObjectDataManager..ctor x1
        // Async call: Sekai.Mysekai.HarvestUserDataManager.CanCollectResource x1
        // Async call: Sekai.Mysekai.HarvestUserDataManager.get_Instance x1
        // Async call: Sekai.Mysekai.HarvestUtility.OnCollectDropItem x1
        // Async call: System.Array.Clear x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Object..ctor x1
        // Async call: System.Predicate<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.Object.Destroy x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1908 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void GetDropItem(MysekaiAreaDropItemView itemView)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        SoundManager.PlaySEOneShot(/* … */);
        if (x0 == 0) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x19 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (w8 == 0) goto B7;
        TailCall(UnityEngine.Object.Destroy);

    B7:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B8:
        UnresolvedCall();
    }

    private void OnCollectDropItem()
    {
        // Generated implementations: 2, 204 bytes total.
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
        if (w8 == 0) goto B6;
        if (x21 == 0) goto B7;

    B4:
        if (x20 != 0) goto B10;
        goto B75;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B4;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B75;

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B75;
        UnresolvedCall();
        if (x0 == 0) goto B75;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B15;

    B13:
        if (x25 == 0) goto B40;

    B14:
        Mysekai.MysekaiAreaDropItemView.MoveItemTowardsPlayer(/* … */);

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B41;
        if ((w9 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B19:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x25 != 0) goto B28;
        UnresolvedCall();
        CallConstructor<Mysekai.HarvestObjectDataManager>(/* … */);
        UnresolvedCall();

    B28:
        if (x24 == 0) goto B66;
        if (x25 == 0) goto B67;
        Mysekai.HarvestObjectDataManager.GetMysekaiDropItemModel(/* … */);
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x25 == 0) goto B68;
        if (x0 == 0) goto B69;
        Mysekai.HarvestUserDataManager.CanCollectResource(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B60;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B70;
        if (x0 == 0) goto B71;
        _ = Mysekai.PlayerAvatarPresenter.CurrentState;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B72;
        if (x0 == 0) goto B73;
        _ = Mysekai.PlayerAvatarPresenter.CurrentState;
        // cmp w0, #0x17
        if (ArmCondition.NE) goto B15;
        goto B13;

    B40:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        goto B14;

    B41:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B42:
        if (x0 == 0) goto B75;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B44:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B60;
        if ((w9 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B49;
        goto B50;

    B48:
        if ((w9 & (1UL << 0)) != 0) goto B50;

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();

    B52:
        if (x22 != 0) goto B54;
        UnresolvedCall();
        CallConstructor<Mysekai.HarvestObjectDataManager>(/* … */);
        UnresolvedCall();

    B54:
        if (x21 == 0) goto B64;
        if (x22 == 0) goto B65;
        Mysekai.HarvestObjectDataManager.GetMysekaiDropItemModel(/* … */);
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x22 == 0) goto B62;
        if (x0 == 0) goto B63;
        Mysekai.HarvestUserDataManager.CanCollectResource(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B44;
        Mysekai.HarvestUtility.OnCollectDropItem(/* … */);
        Mysekai.MysekaiDropItemManager.GetDropItem(/* … */);
        goto B44;

    B60:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B61:
        return;

    B62:
        UnresolvedCall();
        goto B74;

    B63:
        UnresolvedCall();
        goto B74;

    B64:
        UnresolvedCall();
        goto B74;

    B65:
        UnresolvedCall();
        goto B74;

    B66:
        UnresolvedCall();
        goto B74;

    B67:
        UnresolvedCall();
        goto B74;

    B68:
        UnresolvedCall();
        goto B74;

    B69:
        UnresolvedCall();
        goto B74;

    B70:
        UnresolvedCall();
        goto B74;

    B71:
        UnresolvedCall();
        goto B74;

    B72:
        UnresolvedCall();
        goto B74;

    B73:
        UnresolvedCall();

    B74:

    B75:
        UnresolvedCall();
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B108;
        goto B108;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B108;
        goto B108;
        goto B108;
        goto B108;
        goto B108;
        goto B108;
        goto B108;
        goto B112;
        goto B108;
        goto B112;
        goto B108;

    B108:
        // cmp w1, #1
        if (ArmCondition.NE) goto B111;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B61;
        UnresolvedCall();

    B111:
        UnresolvedCall();
        goto B116;

    B112:
        // cmp w1, #1
        if (ArmCondition.NE) goto B115;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B42;
        UnresolvedCall();

    B115:
        UnresolvedCall();

    B116:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        if (w8 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiDropItemManager.OnCollectDropItem);

    B2:
        return;
    }

    public void RemoveDropItem(MysekaiAreaDropItemView itemView)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B7;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public static MysekaiDropItemManager get_Instance()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (x19 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (x19 != 0) goto B2;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

}
