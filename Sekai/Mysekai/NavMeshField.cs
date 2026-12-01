// Sekai.Mysekai.NavMeshField
namespace Sekai.Mysekai;

class NavMeshField
{
    public NavMeshField()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Initialize(MysekaiSiteType siteType, NavMeshData navMeshData, float x, float y, float z, Action onCompletedRebuildNavMesh)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if (w0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();

    B5:
        // cmp w23, #4
        if (ArmCondition.LO) goto B9;
        if (ArmCondition.NE) goto B12;
        if (x8 == 0) goto B33;
        goto B14;

    B9:
        if (x8 == 0) goto B33;
        if (w8 != 0) goto B15;
        goto B17;

    B12:
        if (x8 == 0) goto B33;

    B14:
        if (w8 == 0) goto B17;

    B15:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;

    B35:
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B37;

    B36:
        UnresolvedCall();

    B37:
        if (x0 == 0) goto B33;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x22 == 0) goto B33;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        Mysekai.MysekaiUtility.GetMysekaiAgentTypeId(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B33;
        if (w8 == 0) goto B34;
        UnresolvedCall();
        UnityEngine.LayerMask.GetMask(/* … */);
        UnityEngine.LayerMask.op_Implicit(/* … */);
        if (x23 == 0) goto B33;
        if (x8 == 0) goto B33;
        TailCall(Sekai.Mysekai.NavMeshField.SetUp);

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B35;

    B18:
        if (x0 == 0) goto B33;
        UnityEngine.AI.NavMeshSurface.RemoveData(/* … */);
        if (x0 == 0) goto B33;
        UnresolvedCall();
        if (x0 == 0) goto B33;
        UnityEngine.AI.NavMeshSurface.AddData(/* … */);
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) == 0) goto B36;
        goto B37;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
    }

    public void Initialize(int siteId, Action onCompletedRebuildNavMesh)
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
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if (w0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();

    B26:
        Mysekai.NavMeshField.InitializeNavMesh(/* … */);
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        if (x0 == 0) goto B24;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x22 == 0) goto B24;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        Mysekai.MysekaiUtility.GetMysekaiAgentTypeId(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B24;
        if (w8 == 0) goto B25;
        UnresolvedCall();
        UnityEngine.LayerMask.GetMask(/* … */);
        UnityEngine.LayerMask.op_Implicit(/* … */);
        if (x23 == 0) goto B24;
        if (x8 == 0) goto B24;
        Mysekai.MysekaiUtility.GetMysekaiRank(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterMysekaiSiteLayout(/* … */);
        if (x0 == 0) goto B32;
        if (w8 != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        TailCall(Sekai.Mysekai.NavMeshField.SetUp);

    B32:
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        if (w8 != 0) goto B19;
        goto B18;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
    }

    public UniTask InitializeAsync(int siteId)
    {
        // Async MoveNext: 1572 bytes, 95 blocks, 35 conditional branches.
        // Async call: CP.GameObjectUtility.IsNull<object> x1
        // Async call: Sekai.Mysekai.MysekaiUtility.GetMysekaiAgentTypeId x1
        // Async call: Sekai.Mysekai.NavMeshField.InitializeNavMesh x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.GameObject.AddComponent<object> x1
        // Async call: UnityEngine.LayerMask.GetMask x1
        // Async call: UnityEngine.LayerMask.op_Implicit x1
        // Async call: UnityEngine.Transform.set_localPosition x1
        // Generated implementations: 2, 1584 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static void InitializeNavMesh(MysekaiSiteType siteType, NavMeshSurface surface)
    {
        // cmp w0, #4
        if (ArmCondition.LO) goto B4;
        if (ArmCondition.NE) goto B6;
        if (x1 == 0) goto B8;
        return;

    B4:
        if (x1 == 0) goto B8;
        return;

    B6:
        if (x1 == 0) goto B8;
        return;

    B8:
        UnresolvedCall();
    }

    private static void InitializeNavMesh(int siteId, NavMeshSurface surface)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B8;
        // cmp w8, #4
        if (ArmCondition.LO) goto B10;
        if (ArmCondition.NE) goto B8;
        if (x19 == 0) goto B12;
        return;

    B8:
        if (x19 == 0) goto B12;
        return;

    B10:
        if (x19 == 0) goto B12;
        return;

    B12:
        UnresolvedCall();
    }

    public UniTask<bool> RebuildNavMesh(CancellationToken token)
    {
        // Async MoveNext: 1316 bytes, 80 blocks, 28 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Cysharp.Threading.Tasks.UnityAsyncExtensions.ToUniTask x1
        // Async call: System.String.Concat x1
        // Async call: UnityEngine.AI.NavMeshSurface.BuildNavMesh x1
        // Async call: UnityEngine.AI.NavMeshSurface.UpdateNavMesh x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1408 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void RebuildNavMeshOnCompleted(Action onCompleted)
    {
        if (x0 == 0) goto B6;
        UnityEngine.AI.NavMeshSurface.GetBuildSettings(/* … */);
        _ = UnityEngine.AI.NavMeshBuildSettings.agentRadius;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        _ = UnityEngine.AI.NavMeshData.sourceBounds;
        if (x19 == 0) goto B5;
        CallIndirect(x8);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void SetUp(float x, float y, float z, Action onCompleted)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B5;
        Mysekai.NavMeshField.RebuildNavMesh(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.ContinueWith<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public UniTask SetUpAsync(int siteId)
    {
        // Async MoveNext: 1500 bytes, 81 blocks, 26 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiSiteLayout x1
        // Async call: Sekai.Mysekai.MysekaiUtility.GetMysekaiRank x1
        // Async call: Sekai.Mysekai.NavMeshField.RebuildNavMesh x1
        // Async call: UnityEngine.AI.NavMeshBuildSettings.get_agentRadius x1
        // Async call: UnityEngine.AI.NavMeshData.get_sourceBounds x1
        // Async call: UnityEngine.AI.NavMeshSurface.GetBuildSettings x1
        // Generated implementations: 2, 1512 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask SetUpMyRoomField(int siteId, CancellationToken token)
    {
        // Async MoveNext: 1312 bytes, 70 blocks, 23 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiSiteLayout x1
        // Async call: Sekai.Mysekai.MysekaiUtility.GetMysekaiRank x1
        // Async call: Sekai.Mysekai.NavMeshField.RebuildNavMesh x1
        // Async call: UnityEngine.AI.NavMeshBuildSettings.get_agentRadius x1
        // Async call: UnityEngine.AI.NavMeshData.get_sourceBounds x1
        // Async call: UnityEngine.AI.NavMeshSurface.GetBuildSettings x1
        // Generated implementations: 2, 1324 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public Bounds get_Bounds()
    {
        return Result();
    }

    private void set_Bounds(Bounds value)
    {
        return;
    }

}
