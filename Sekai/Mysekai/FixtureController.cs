// Sekai.Mysekai.FixtureController
namespace Sekai.Mysekai;

class FixtureController
{
    public FixtureController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    private void AddComponentsFixture(GameObject gameObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.FixtureController.WaitAddComponent<object>(/* … */);
        Mysekai.FixtureController.WaitAddComponent<object>(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.FixtureView.AttachComponents);

    B4:
        UnresolvedCall();
    }

    public void AddObjectCollisionTarget()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.FixtureView.AddObjectCollisionTarget);

    B5:
        UnresolvedCall();
    }

    public void AddStackFixtureUid(MysekaiUniqueID uid)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.FixtureModel.AddStackFixtureUid);

    B2:
        return;
    }

    public void AddUseAssetBundle(string assetBundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public void AddUseRenderTexture(RenderTexture renderTexture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public void AddUseTexture(Texture2D texture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public void AdjustStackPosition(float posY)
    {
        if (x0 == 0) goto B3;
        Mysekai.FixtureModel.GetFieldPosition(/* … */);
        Mysekai.FieldPosition.ToVector3(/* … */);
        if (x0 == 0) goto B3;
        Mysekai.FixtureView.SetPosition(/* … */);
        return;

    B3:
        UnresolvedCall();
    }

    public bool CanCleanUp()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (w8 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiFixtureUtility.CanCleanUp);

    B5:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiFixtureUtility.CanCleanUp);

    B6:
        UnresolvedCall();
    }

    private bool CanMoveToLocator(Transform locator, float radius)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B32;
        Mysekai.Site.SiteManager.GetCurrentSite(/* … */);
        if (x0 == 0) goto B32;
        if (x9 == 0) goto B34;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B6;

    B34:
        UnresolvedCall();
        CallIndirect(x9);
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 != 0) goto B11;
        goto B32;

    B36:
        CallIndirect(x9);
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B32;

    B11:
        Mysekai.Site.SiteManager.GetCurrentSite(/* … */);
        if (x0 == 0) goto B32;
        if (x9 == 0) goto B38;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B14;

    B38:
        UnresolvedCall();
        CallIndirect(x9);
        if (x19 != 0) goto B19;
        goto B32;

    B39:
        CallIndirect(x9);
        if (x19 == 0) goto B32;

    B19:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B32;
        _ = UnityEngine.Transform.position;
        if (x21 == 0) goto B32;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B32;
        _ = UnityEngine.Transform.position;
        Mysekai.ValueObjectConvertExtensions.ToGridPosition(/* … */);
        if (x20 == 0) goto B32;
        Mysekai.MysekaiSiteModel.GetTileData(/* … */);
        if (w8 == 0) goto B26;
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) == 0) goto B27;

    B25:
        goto B31;

    B26:
        UnresolvedCall();
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) != 0) goto B25;

    B27:
        _ = UnityEngine.Transform.position;
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if (w0 == 0) goto B31;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        if (x0 == 0) goto B32;
        _ = Mysekai.PlayerAvatarPresenter.Position;
        _ = UnityEngine.AI.NavMeshHit.position;
        Mysekai.MoveUtility.CanNavmeshMoveTargetPosition(/* … */);

    B31:
        return Result();

    B32:
        UnresolvedCall();
    }

    private bool CanMoveToLocator(int index, float radius, MysekaiUniqueID fixtureUId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B58;
        if (x22 == 0) goto B58;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);
        Mysekai.FixtureController.IsUsingActionSlot(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B59:
        return Result();

    B13:
        if (x8 == 0) goto B58;
        if (x22 == 0) goto B58;
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B22;
        goto B58;

    B21:
        CallIndirect(x8);
        if (x0 == 0) goto B58;

    B22:
        if (x0 == 0) goto B58;
        _ = UnityEngine.GameObject.transform;
        Mysekai.FixtureController.CanMoveToLocator(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B46;
        Mysekai.FixtureController.CanMoveToLocatorByFixture(/* … */);
        Mysekai.FixtureController.CanReachLocatorByNavMeshPath(/* … */);
        // cmp w23, #0
        // ccmp w0, #0, #4, ne
        if (ArmCondition.EQ) goto B59;

    B46:
        if (x8 == 0) goto B58;
        if (x21 == 0) goto B58;
        if (x9 == 0) goto B52;

    B50:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B54;
        if (ArmCondition.NE) goto B50;

    B52:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B55;
        goto B58;

    B54:
        CallIndirect(x8);
        if (x0 == 0) goto B58;

    B55:
        if (x0 == 0) goto B58;
        _ = UnityEngine.GameObject.transform;
        Mysekai.FixtureController.CanMoveToLocator(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B63;
        return Result();

    B63:
        Mysekai.FixtureController.CanMoveToLocatorByFixture(/* … */);
        Mysekai.FixtureController.CanReachLocatorByNavMeshPath(/* … */);
        return Result();

    B58:
        UnresolvedCall();
    }

    private bool CanMoveToLocatorByFixture(Transform locator, MysekaiUniqueID fixtureUId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B96;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B96:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B56;
        Mysekai.Site.SiteManager.GetCurrentSite(/* … */);
        if (x0 == 0) goto B56;
        if (x9 == 0) goto B98;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B100;
        if (ArmCondition.NE) goto B6;

    B98:
        UnresolvedCall();
        CallIndirect(x9);
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 != 0) goto B11;
        goto B56;

    B100:
        CallIndirect(x9);
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B56;

    B11:
        Mysekai.Site.SiteManager.GetCurrentSite(/* … */);
        if (x0 == 0) goto B56;
        if (x9 == 0) goto B101;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B102;
        if (ArmCondition.NE) goto B14;

    B101:
        UnresolvedCall();
        CallIndirect(x9);
        if (x20 != 0) goto B19;
        goto B56;

    B102:
        CallIndirect(x9);
        if (x20 == 0) goto B56;

    B19:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B56;
        _ = UnityEngine.Transform.position;
        if (x22 == 0) goto B56;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B56;
        _ = UnityEngine.Transform.position;
        Mysekai.ValueObjectConvertExtensions.ToGridPosition(/* … */);
        if (x21 == 0) goto B56;
        Mysekai.MysekaiSiteModel.GetTileData(/* … */);
        if (w8 == 0) goto B107;
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) == 0) goto B108;
        goto B114;

    B107:
        UnresolvedCall();
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) != 0) goto B114;

    B108:
        if (w8 == 0) goto B111;
        _ = Mysekai.TileData.IsExists;
        if (w0 != 0) goto B52;
        goto B116;

    B111:
        UnresolvedCall();
        _ = Mysekai.TileData.IsExists;
        if (w0 == 0) goto B116;

    B52:
        if (w8 != 0) goto B112;
        UnresolvedCall();

    B112:
        _ = Mysekai.TileData.UId;
        if (w9 == 0) goto B115;
        Mysekai.MysekaiUniqueID.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B116;

    B114:
        return Result();

    B115:
        UnresolvedCall();
        Mysekai.MysekaiUniqueID.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B114;

    B116:
        return Result();

    B56:
        UnresolvedCall();
    }

    private bool CanMoveToLocatorWithFallback(Transform locator, float radius, MysekaiUniqueID fixtureUId)
    {
        Mysekai.FixtureController.CanMoveToLocator(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        Mysekai.FixtureController.CanMoveToLocatorByFixture(/* … */);
        Mysekai.FixtureController.CanReachLocatorByNavMeshPath(/* … */);
        return Result();
    }

    public bool CanPlayerTimelineAction()
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = Mysekai.PlayerAvatarPresenter.NavMeshAgent;
        if (x0 == 0) goto B12;
        _ = UnityEngine.AI.NavMeshAgent.radius;
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>);

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    private bool CanReachLocatorByNavMeshPath(Transform locator)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        _ = UnityEngine.Transform.position;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if (w0 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = Mysekai.PlayerAvatarPresenter.Position;
        _ = UnityEngine.AI.NavMeshHit.position;
        Mysekai.MoveUtility.CanNavmeshMoveTargetPosition(/* … */);

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public bool CanRotation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (w8 == 0) goto B6;
        Mysekai.MysekaiFixtureUtility.IsRoad(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsRoad(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (x8 == 0) goto B11;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        Mysekai.MysekaiFixtureUtility.IsWallSettableType(/* … */);
        return Result();

    B11:
        UnresolvedCall();
    }

    public void ChangeFixtureCharacterEyePattern(string pattern)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.FixtureView.ChangeFixtureCharacterEyePattern);

    B5:
        UnresolvedCall();
    }

    public void ChangeFixtureCharacterMouthPattern(string pattern)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.FixtureView.ChangeFixtureCharacterMouthPattern);

    B5:
        UnresolvedCall();
    }

    public void ChangeFixtureCharacterTalkTimeline(string actionName)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.FixtureView.ChangeFixtureCharacterTalkTimeline);

    B5:
        UnresolvedCall();
    }

    public void ClearStackFixtureUidList()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.FixtureModel.ClearStackFixtureUidList);

    B2:
        return;
    }

    public void ClearUnderFixtureUid()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.FixtureModel.ClearUnderFixtureUid);

    B2:
        return;
    }

    public static FixtureController CreateDummy()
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
        UnresolvedCall();
        CallConstructor<Mysekai.FixtureController>(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        UnityEngine.ScriptableObject.CreateInstance<object>(/* … */);
        UnresolvedCall();
        CallConstructor<CP.D2Array<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CP.D2Array<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CP.D2Array<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B6;
        if ((w8 & (1UL << 0)) == 0) goto B7;
        goto B8;

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B15;
        Mysekai.FixtureController.Initialize(/* … */);
        return Result();

    B14:
        UnresolvedCall();
        goto B30;

    B15:
        UnresolvedCall();
        goto B30;
        goto B24;
        goto B24;
        goto B24;
        goto B24;
        goto B24;
        goto B24;
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CP.LogUtility.LogError(/* … */);
        return Result();

    B29:
        UnresolvedCall();
        UnresolvedCall();

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Destroy()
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

    B2:
        if (x0 == 0) goto B66;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B86;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B86:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B64;
        AssetManager.DisposeImmediate(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        if (x20 == 0) goto B66;
        UnresolvedCall();
        if (w0 == 0) goto B17;
        // cmp w2, #1
        if (ArmCondition.LT) goto B18;
        System.Array.Clear(/* … */);
        goto B18;

    B17:

    B18:
        if (x0 == 0) goto B66;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        if ((w9 & (1UL << 0)) != 0) goto B87;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B87:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B63;
        UnityEngine.RenderTexture.Release(/* … */);
        goto B20;

    B28:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B29:
        if (x20 == 0) goto B66;
        UnresolvedCall();
        if (w0 == 0) goto B33;
        // cmp w2, #1
        if (ArmCondition.LT) goto B34;
        System.Array.Clear(/* … */);
        goto B34;

    B33:

    B34:
        if (x0 == 0) goto B66;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B36:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B43;
        if ((w9 & (1UL << 0)) != 0) goto B88;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B41;
        goto B42;

    B88:
        if ((w9 & (1UL << 0)) != 0) goto B42;

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Resources.UnloadAsset(/* … */);
        goto B36;

    B43:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B44:
        if (x20 == 0) goto B66;
        UnresolvedCall();
        if (w0 == 0) goto B51;
        // cmp w2, #1
        if (ArmCondition.LT) goto B48;
        System.Array.Clear(/* … */);

    B48:
        if (w8 == 0) goto B52;

    B49:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B53;
        goto B62;

    B51:
        if (w8 != 0) goto B49;

    B52:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B62;

    B53:
        if (x0 == 0) goto B66;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B91;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B58;
        goto B62;

    B91:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B62;

    B58:
        if (x0 == 0) goto B66;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B94;
        UnresolvedCall();

    B94:
        UnityEngine.Object.Destroy(/* … */);

    B62:
        return;

    B63:
        UnresolvedCall();
        goto B65;

    B64:
        UnresolvedCall();

    B65:

    B66:
        UnresolvedCall();
        goto B73;
        goto B73;
        goto B73;
        goto B77;
        goto B73;
        goto B77;
        goto B81;

    B73:
        // cmp w1, #1
        if (ArmCondition.NE) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B13;
        goto B83;

    B76:
        UnresolvedCall();
        goto B85;

    B77:
        // cmp w1, #1
        if (ArmCondition.NE) goto B80;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B29;
        goto B83;

    B80:
        UnresolvedCall();
        goto B85;

    B81:
        // cmp w1, #1
        if (ArmCondition.NE) goto B84;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B44;

    B83:
        UnresolvedCall();

    B84:
        UnresolvedCall();

    B85:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void DisableGuideCollider()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.FixtureView.DisableGuideCollider);

    B5:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B2;
        Mysekai.NPCAvatarPresenter.OnReservedFixtureDestroyed(/* … */);

    B13:
        UnresolvedCall();
        if (x19 != 0) goto B18;

    B2:
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        if (x8 == 0) goto B16;
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);

    B16:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        Mysekai.EventDispatcher.Remove(/* … */);
        Mysekai.FixtureController.Destroy(/* … */);
        return;

    B8:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B21;
        UnresolvedCall();
        goto B13;

    B21:
        UnresolvedCall();
        UnresolvedCall();
        goto B23;
        UnresolvedCall();

    B23:
        // cmp w1, w8
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        goto B13;

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private ManagedEffect EmitEffectAsset(int fixtureId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.MysekaiFixtureUtility.IsCraftTool(/* … */);
        if (w0 != 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsCraftTool(/* … */);
        if (w0 == 0) goto B14;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B15;
        Mysekai.EffectManager.Emit(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B15;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B15;
        UnityEngine.Transform.set_localPosition(/* … */);

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    public UniTask<bool> FadeInByDither(CancellationToken ct)
    {
        // Async MoveNext: 668 bytes, 28 blocks, 9 conditional branches.
        // Async call: Sekai.Mysekai.FixtureView.FadeInByDither x1
        // Generated implementations: 2, 760 bytes total.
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

    public UniTask<bool> FadeOutByDither(CancellationToken ct)
    {
        // Async MoveNext: 668 bytes, 28 blocks, 9 conditional branches.
        // Async call: Sekai.Mysekai.FixtureView.FadeOutByDither x1
        // Generated implementations: 2, 760 bytes total.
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

    public void ForceSetPosition(Vector3 vector3)
    {
        Mysekai.ValueObjectConvertExtensions.ToGridPosition(/* … */);
        if (x0 == 0) goto B3;
        Mysekai.FixtureModel.SetCenter(/* … */);
        if (x0 == 0) goto B3;
        Mysekai.FixtureView.SetPosition(/* … */);
        Mysekai.FixtureController.UpdateCollisionBox2DCenter(/* … */);
        Mysekai.FixtureController.UpdateMotionAreaBoundList(/* … */);
        Mysekai.FixtureController.UpdateCutsceneAreaBoundList(/* … */);
        TailCall(Sekai.Mysekai.FixtureController.UpdateAddUsingGridBoundList);

    B3:
        UnresolvedCall();
    }

    public void ForceSetRotate(Direction dir)
    {
        if (x0 == 0) goto B3;
        Mysekai.FixtureModel.SetRotate(/* … */);
        if (x0 == 0) goto B3;
        Mysekai.FixtureView.ForceSetRotation(/* … */);
        Mysekai.FixtureController.UpdateCollisionBox2DCenter(/* … */);
        Mysekai.FixtureController.UpdateMotionAreaBoundList(/* … */);
        Mysekai.FixtureController.UpdateCutsceneAreaBoundList(/* … */);
        TailCall(Sekai.Mysekai.FixtureController.UpdateAddUsingGridBoundList);

    B3:
        UnresolvedCall();
    }

    public List<GridBound> GetAddUsingGridBoundList()
    {
        return Result();
    }

    public int GetColorCount()
    {
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B5;
        return Result();

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    public FixtureColorData[] GetColors()
    {
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B7;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public GridAreaData GetCutsceneArea()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.FixtureModel.GetCurrentCutsceneAreaGridList);

    B5:
        UnresolvedCall();
    }

    public List<GridBound> GetCutsceneAreaBoundList()
    {
        if (x8 == 0) goto B4;
        Mysekai.MysekaiBirthdayPartyUtility.IsWithinBirthdayTimeByFixtureId(/* … */);
        if (w8 == 0) goto B3;

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

    public bool GetEnableCutSceneArea()
    {
        if (x8 == 0) goto B9;
        // cmp w9, #1
        if (ArmCondition.NE) goto B8;
        TailCall(Sekai.Mysekai.MysekaiBirthdayPartyUtility.IsWithinBirthdayTimeByFixtureId);

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public GridPosition GetGridPosition()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    public GridAreaData GetMotionArea()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.FixtureModel.GetCurrentMotionAreaGridList);

    B5:
        UnresolvedCall();
    }

    public List<GridBound> GetMotionAreaBoundList()
    {
        return Result();
    }

    public FixturePlayerActionLocateData GetNearestPlayerLocatorIndex(Vector3 playerPosition, MysekaiUniqueID fixtureUId)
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B120;
        if (x0 == 0) goto B120;
        _ = Mysekai.PlayerAvatarPresenter.NavMeshAgent;
        if (x0 == 0) goto B120;
        _ = UnityEngine.AI.NavMeshAgent.radius;
        if (x8 == 0) goto B70;
        if (x0 == 0) goto B71;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        goto B10;

    B9:
        // fcmp s13, s12
        if (ArmCondition.LT) goto B8;

    B10:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B51;
        if ((w9 & (1UL << 0)) != 0) goto B124;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B124:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B65;
        if (x25 == 0) goto B66;
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        goto B24;

    B23:

    B24:
        CallIndirect(x8);
        if (x0 == 0) goto B63;
        if (x0 == 0) goto B64;
        _ = UnityEngine.GameObject.transform;
        if (x8 == 0) goto B62;
        if (x25 == 0) goto B67;
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x8);
        Mysekai.FixtureController.IsUsingActionSlot(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        Mysekai.FixtureController.CanMoveToLocator(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        UnresolvedCall();
        CallConstructor<UnityEngine.AI.NavMeshPath>(/* … */);
        if (x26 == 0) goto B68;
        _ = UnityEngine.Transform.position;
        UnityEngine.AI.NavMesh.CalculatePath(/* … */);
        if (x25 == 0) goto B69;
        goto B40;

    B125:

    B126:
        if (w8 == 0) goto B50;

    B39:

    B40:
        _ = UnityEngine.AI.NavMeshPath.corners;
        if (x0 == 0) goto B57;
        // cmp x27, w8, sxtw
        if (ArmCondition.GE) goto B9;
        _ = UnityEngine.AI.NavMeshPath.corners;
        if (x0 == 0) goto B59;
        // cmp x27, x8
        if (ArmCondition.HS) goto B58;
        _ = UnityEngine.AI.NavMeshPath.corners;
        if (x0 == 0) goto B61;
        // cmp w9, w8
        if (ArmCondition.HS) goto B60;
        if ((w8 & (1UL << 0)) != 0) goto B126;
        UnresolvedCall();
        goto B125;

    B50:
        UnresolvedCall();
        goto B39;

    B51:

    B52:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B72;
        // cmp w19, #6
        if (ArmCondition.EQ) goto B55;
        if (w19 != 0) goto B56;

    B55:
        System.ValueType.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B73;

    B56:
        return Result();

    B57:
        UnresolvedCall();
        goto B122;

    B58:
        UnresolvedCall();
        goto B122;

    B59:
        UnresolvedCall();
        goto B122;

    B60:
        UnresolvedCall();
        goto B122;

    B61:
        UnresolvedCall();
        goto B122;

    B62:
        UnresolvedCall();
        goto B122;

    B63:
        UnresolvedCall();
        goto B122;

    B64:
        UnresolvedCall();
        goto B122;

    B65:
        UnresolvedCall();
        goto B122;

    B66:
        UnresolvedCall();
        goto B122;

    B67:
        UnresolvedCall();
        goto B122;

    B68:
        UnresolvedCall();
        goto B122;

    B69:
        UnresolvedCall();
        goto B122;

    B70:
        UnresolvedCall();
        goto B122;

    B71:
        UnresolvedCall();
        goto B122;

    B72:
        UnresolvedCall();
        goto B122;

    B73:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Exception>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B122;
        goto B79;
        goto B79;
        goto B78;
        goto B78;

    B78:
        goto B110;

    B79:
        goto B110;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;

    B106:
        // cmp w21, #1
        if (ArmCondition.NE) goto B109;
        UnresolvedCall();
        UnresolvedCall();
        goto B52;

    B109:
        UnresolvedCall();

    B110:
        // cmp w21, #1
        if (ArmCondition.NE) goto B123;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B121;
        UnresolvedCall();
        UnresolvedCall();
        System.ValueType.Equals(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B115;
        if (x21 == 0) goto B120;
        CallIndirect(x9);
        CallIndirect(x9);
        goto B117;

    B115:
        if (x21 == 0) goto B120;
        CallIndirect(x9);
        CallIndirect(x9);

    B117:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Concat(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B119;
        UnresolvedCall();

    B119:
        CP.LogUtility.LogError(/* … */);
        goto B56;

    B120:
        UnresolvedCall();

    B121:
        UnresolvedCall();
        UnresolvedCall();

    B122:
        UnresolvedCall();

    B123:
        UnresolvedCall();
        UnresolvedCall();
    }

    private GridPosition GetRotatedCenterGrid()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        Mysekai.FixtureLayoutData.GetSquareMin(/* … */);
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        Mysekai.SiteLayoutUtility.CalculateRotatedPosition(/* … */);
        Mysekai.GridSize.op_Implicit(/* … */);
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        TailCall(Sekai.Mysekai.SiteLayoutUtility.AdjustRotatePosition);

    B11:
        UnresolvedCall();
    }

    public MysekaiSettableLayoutType GetSettableLayoutType()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public HashSet<MysekaiUniqueID> GetStackFixtureUidList()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.FixtureModel.GetStackFixtureUidList);

    B2:
        return Result();
    }

    public MysekaiUniqueID GetUnderFixtureUid()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.FixtureModel.GetUnderFixtureUid);

    B2:
        return Result();
    }

    public bool HasColors()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B10;
        if (x9 == 0) goto B6;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return Result();

    B6:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        return Result();

    B8:
        if (x19 == 0) goto B10;
        // cmp w8, #1
        return Result();

    B10:
        UnresolvedCall();
    }

    public bool HasCutsceneArea()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        Mysekai.MysekaiBirthdayPartyUtility.IsWithinBirthdayTimeByFixtureId(/* … */);
        if (w0 == 0) goto B6;
        if (x8 == 0) goto B7;
        // cmp w8, #0

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    private bool HasExitNavMeshNearEndLoc(FixtureAttachPoint actionPoint, float siteHeight)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        if (x0 == 0) goto B8;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Transform.position;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    public UniTask HideEffect(string name, CancellationToken ct)
    {
        // Async MoveNext: 2352 bytes, 144 blocks, 57 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x2
        // Async call: UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.ParticleSystem.Stop x1
        // Generated implementations: 4, 2452 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void HideEmoticon()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.FixtureView.DeleteEmoticon);

    B8:
        UnresolvedCall();
    }

    public void HideFixture()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.FixtureController.SetVisible(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B16;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B8:
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;

    B13:
        if (x0 == 0) goto B16;
        _ = UnityEngine.ParticleSystem.main;
        UnityEngine.ParticleSystem.MainModule.set_playOnAwake(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B13;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public void HidePreviewObject()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.FixtureView.VisiblePreviewObject);

    B5:
        UnresolvedCall();
    }

    public void Initialize(GameObject obj, FixtureBundleMeta fixtureBundleMeta, FixtureColorDataCollection fixtureColorDataCollection, string assetBundleName, bool duplicateMaterial, bool destroyMeshRenderer = false)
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
        UnresolvedCall();

    B2:
        if (x26 == 0) goto B60;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;
        goto B44;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B44;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        Mysekai.FixtureController.WaitAddComponent<object>(/* … */);
        Mysekai.FixtureController.WaitAddComponent<object>(/* … */);
        if (x0 == 0) goto B60;
        Mysekai.FixtureView.AttachComponents(/* … */);
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B60;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B67;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B15;
        goto B36;

    B67:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B36;

    B15:
        if (x0 == 0) goto B60;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B19;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B20;
        goto B27;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B27;

    B20:
        if (x26 == 0) goto B60;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B60;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x27 == 0) goto B60;
        UnresolvedCall();
        if (x8 == 0) goto B60;
        if (x0 == 0) goto B60;
        UnityEngine.MeshCollider.set_convex(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B60;
        UnityEngine.GameObject.AddComponent<object>(/* … */);

    B27:
        if (x0 == 0) goto B60;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B60;
        UnityEngine.Transform.Find(/* … */);
        if (x0 == 0) goto B58;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B32;

    B31:
        UnresolvedCall();

    B32:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B36;
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnityEngine.Object.Destroy(/* … */);

    B36:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B54;
        if ((w8 & (1UL << 0)) == 0) goto B55;

    B38:
        if (w8 == 0) goto B56;

    B39:
        if ((w8 & (1UL << 0)) != 0) goto B41;

    B40:
        UnresolvedCall();

    B41:
        if (w8 != 0) goto B69;
        UnresolvedCall();

    B69:
        CP.LogUtility.LogError(/* … */);

    B44:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.FixtureModel>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B60;
        Mysekai.FixtureModel.AttachMeta(/* … */);
        if (x0 == 0) goto B60;
        Mysekai.FixtureView.CacheMaterials(/* … */);
        if (x0 == 0) goto B60;
        UnityEngine.Component.TryGetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B70;
        if (x20 == 0) goto B60;
        if ((w8 & (1UL << 0)) != 0) goto B64;
        UnresolvedCall();

    B64:
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B70:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B60;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B60;
        Mysekai.EventDispatcher.Register(/* … */);
        return;

    B54:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B38;

    B55:
        UnresolvedCall();
        if (w8 != 0) goto B39;

    B56:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B40;
        goto B41;

    B58:
        if (w8 != 0) goto B32;
        goto B31;

    B60:
        UnresolvedCall();
    }

    public bool IsAnyActionSlotUsing()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B42;
        if (x20 == 0) goto B42;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);

    B11:
        if (x20 == 0) goto B39;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if (x21 == 0) goto B40;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        Mysekai.FixtureController.IsUsingActionSlot(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if (x21 != 0) goto B30;
        goto B37;

    B29:
        if (x21 == 0) goto B37;

    B30:
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B36;

    B35:

    B36:
        CallIndirect(x8);

    B37:
        if (x19 != 0) goto B43;
        return Result();

    B39:
        UnresolvedCall();
        goto B41;

    B40:
        UnresolvedCall();

    B41:

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        goto B47;
        goto B47;
        goto B47;
        goto B47;

    B47:
        // cmp w1, #1
        if (ArmCondition.NE) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B30;
        goto B37;

    B51:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool IsBookCharacter(int characterUnitId)
    {
        // Generated implementations: 1, 36 bytes total.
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
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B5:
        UnresolvedCall();
    }

    public bool IsCharacterActionFixture()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool IsCutsceneAreaOverlapWith(IReadOnlyList<FixtureController> otherFixtureList)
    {
        TailCall(Sekai.Mysekai.FixtureAreaOverlapCalculator.IsAreaOverlapping);
    }

    public bool IsInAddUsingGridXZ(Vector2Int targetGrid)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        Mysekai.GridBound.IntersectsXZ(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        return Result();

    B15:
        UnresolvedCall();
        goto B18;
        goto B18;
        goto B18;

    B18:
        // cmp w1, #1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B21;
        goto B14;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool IsMotionAreaOverlapWith(IReadOnlyList<FixtureController> otherFixtureList)
    {
        TailCall(Sekai.Mysekai.FixtureAreaOverlapCalculator.IsAreaOverlapping);
    }

    public bool IsOtherCharacterUsing(List<int> characterIds)
    {
        // Generated implementations: 1, 164 bytes total.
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
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>);

    B5:
        UnresolvedCall();
    }

    public bool IsPlayOneShotGimmick()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (w8 == 0) goto B6;
        Mysekai.MysekaiFixtureUtility.IsOneShotGimmickFixture(/* … */);
        if (w0 != 0) goto B7;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsOneShotGimmickFixture(/* … */);
        if (w0 == 0) goto B5;

    B7:
        if (x8 == 0) goto B9;
        // cmp w8, #2
        return Result();

    B9:
        UnresolvedCall();
    }

    public bool IsPlayableActionPoints()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B42;
        if (x20 == 0) goto B42;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);

    B11:
        if (x20 == 0) goto B39;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if (x21 == 0) goto B40;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        Mysekai.FixtureController.IsUsingActionSlot(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x21 != 0) goto B30;
        goto B37;

    B29:
        if (x21 == 0) goto B37;

    B30:
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B36;

    B35:

    B36:
        CallIndirect(x8);

    B37:
        if (x19 != 0) goto B43;
        return Result();

    B39:
        UnresolvedCall();
        goto B41;

    B40:
        UnresolvedCall();

    B41:

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        goto B47;
        goto B47;
        goto B47;
        goto B47;

    B47:
        // cmp w1, #1
        if (ArmCondition.NE) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B30;
        goto B37;

    B51:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool IsPlayableActionPoints(int actionPoint)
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
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B66;
        if (x8 == 0) goto B66;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B66;
        Mysekai.Site.SiteManager.GetSite(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B46;
        if (x22 == 0) goto B66;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B14;
        goto B66;

    B13:
        CallIndirect(x8);
        if (x0 == 0) goto B66;

    B14:
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B21;
        goto B66;

    B20:
        CallIndirect(x8);
        if (x0 == 0) goto B66;

    B21:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B66;
        _ = UnityEngine.Transform.position;
        if (x8 == 0) goto B66;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B34;
        _ = Mysekai.MysekaiSiteModel.SitePosition;
        if (x0 == 0) goto B66;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B66;
        _ = UnityEngine.Transform.position;
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if (w0 == 0) goto B47;
        _ = UnityEngine.AI.NavMeshHit.position;
        if ((w8 & (1UL << 0)) != 0) goto B68;
        UnresolvedCall();

    B68:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        if (w8 == 0) goto B48;
        _ = Mysekai.MysekaiConstants.HALF_TILE_SIZE;
        // fcmp s8, s0
        if (ArmCondition.GT) goto B46;
        goto B49;

    B34:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B39;
        if ((w8 & (1UL << 0)) != 0) goto B40;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B41;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B42;
        goto B43;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B40:
        if (w8 == 0) goto B37;

    B41:
        if ((w8 & (1UL << 0)) != 0) goto B43;

    B42:
        UnresolvedCall();

    B43:
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        CP.LogUtility.LogError(/* … */);

    B46:

    B47:
        return Result();

    B48:
        UnresolvedCall();
        _ = Mysekai.MysekaiConstants.HALF_TILE_SIZE;
        // fcmp s8, s0
        if (ArmCondition.GT) goto B46;

    B49:
        if (x0 == 0) goto B66;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B66;
        _ = UnityEngine.Transform.position;
        Mysekai.ValueObjectConvertExtensions.ToGridPosition(/* … */);
        if (x21 == 0) goto B66;
        Mysekai.GridData.GetTileData(/* … */);
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) != 0) goto B46;
        if (x0 == 0) goto B66;
        Mysekai.FixtureModel.IsWithInGridPosition(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B60;
        if (w8 != 0) goto B59;
        UnresolvedCall();

    B59:
        _ = Mysekai.TileData.IsExists;
        if ((w0 & (1UL << 0)) != 0) goto B46;

    B60:
        if (x0 == 0) goto B66;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B66;
        _ = UnityEngine.Transform.position;
        Mysekai.ValueObjectConvertExtensions.ToGridPosition(/* … */);
        Mysekai.GridData.GetTileData(/* … */);
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) != 0) goto B46;
        Mysekai.FixtureController.HasExitNavMeshNearEndLoc(/* … */);
        if (w0 == 0) goto B47;
        Mysekai.FixtureController.IsUsingActionSlot(/* … */);
        goto B47;

    B66:
        UnresolvedCall();
    }

    private bool IsUsingActionSlot(FixtureAttachPoint actionPoint)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B13:
        Mysekai.MysekaiTalkUtility.TryParseActionPointNameToSlotId(/* … */);
        if (w0 == 0) goto B16;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B5:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.TryParseActionPointNameToSlotId(/* … */);
        if (w0 == 0) goto B16;

    B6:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B16;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B16:
        return Result();

    B12:
        UnresolvedCall();
    }

    public bool IsUsingActionSlot(int slot)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B11;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B11:
        return Result();

    B9:
        UnresolvedCall();
    }

    public bool IsUsingActionSlotFromLocateIndex(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B30;
        if (x21 == 0) goto B30;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, w20
        if (ArmCondition.LE) goto B37;
        goto B9;

    B32:
        CallIndirect(x8);
        // cmp w0, w20
        if (ArmCondition.LE) goto B37;

    B9:
        if (x8 == 0) goto B30;
        if (x21 == 0) goto B30;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B33;

    B19:

    B33:
        CallIndirect(x8);
        if (w9 == 0) goto B35;
        Mysekai.MysekaiTalkUtility.TryParseActionPointNameToSlotId(/* … */);
        if (w0 == 0) goto B37;
        goto B24;

    B35:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.TryParseActionPointNameToSlotId(/* … */);
        if (w0 == 0) goto B37;

    B24:
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B37;
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B37:
        return Result();

    B30:
        UnresolvedCall();
    }

    public void LookAtToNpc(int npcCharacterUnitId, float deltaTime)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.FixtureView.LookAtToNpc);

    B5:
        UnresolvedCall();
    }

    public void LookAtToPlayer(float deltaTime)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.FixtureView.LookAtToPlayer);

    B5:
        UnresolvedCall();
    }

    private void OnFinishOneShotGimmick()
    {
        if (x0 == 0) goto B3;
        Mysekai.FixtureModel.SetGimmickFixtureStateType(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.FixtureView.SwitchGimmickFixtureAnimation);

    B3:
        UnresolvedCall();
    }

    private void OnFixtureEffectEvent(MysekaiEventDataBase obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x9 == 0) goto B26;
        if (w9 == 0) goto B29;
        Mysekai.MysekaiUniqueID.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B13;

    B29:
        UnresolvedCall();
        Mysekai.MysekaiUniqueID.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B10:
        if (x20 == 0) goto B13;
        // cmp w11, w10
        if (ArmCondition.LO) goto B13;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B14;

    B13:
        return;

    B14:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B30;
        if (w8 != 0) goto B13;
        if (x8 == 0) goto B26;
        Mysekai.FixtureController.EmitEffectAsset(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        TailCall(Unresolved);

    B30:
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;
        if (x0 == 0) goto B26;
        Mysekai.ManagedEffect.Stop(/* … */);
        TailCall(Unresolved);

    B26:
        UnresolvedCall();
    }

    private void OnReceiveChangeAdjustTouchBoxSize(MysekaiEventDataBase eventDataBase)
    {
        return;
    }

    public void PlayPutSound()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMysekaiFixturePutSound(/* … */);
        if (x0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void PlayScaleAnimation()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.FixtureView.PlayScaleAnimation);

    B5:
        UnresolvedCall();
    }

    public void ReleaseActionSlot(int characterUnitId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B25;
        goto B5;

    B4:
        if (x8 == 0) goto B25;

    B5:
        if (x22 == 0) goto B25;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w21, w0
        if (ArmCondition.LT) goto B13;
        goto B24;

    B12:
        CallIndirect(x8);
        // cmp w21, w0
        if (ArmCondition.GE) goto B24;

    B13:
        if (x8 == 0) goto B25;
        if (x22 == 0) goto B25;
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B22;
        goto B25;

    B21:
        CallIndirect(x8);
        if (x0 == 0) goto B25;

    B22:
        // cmp w8, w19
        if (ArmCondition.NE) goto B4;
        Mysekai.FixtureController.SetActionPointUsingState(/* … */);
        goto B4;

    B24:
        return;

    B25:
        UnresolvedCall();
    }

    public void RemoveObjectCollisionTarget()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.FixtureView.RemoveObjectCollisionTarget);

    B5:
        UnresolvedCall();
    }

    public void RemoveStackFixtureUid(MysekaiUniqueID uid)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.FixtureModel.RemoveStackFixtureUid);

    B2:
        return;
    }

    public void ResetDirection(float deltaTime)
    {
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.FixtureView.LookAtToDirection);

    B4:
        UnresolvedCall();
    }

    public void RotateCustomFixtureAttach(float angle)
    {
        if (x0 == 0) goto B8;
        // cmp w8, #3
        if (ArmCondition.GT) goto B12;
        if (w8 == 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B3;

    B7:
        return;

    B12:
        // cmp w8, #4
        if (ArmCondition.EQ) goto B4;
        // cmp w8, #5
        if (ArmCondition.NE) goto B7;

    B3:
        Mysekai.FixtureModel.SetCustomFixtureRotation(/* … */);
        goto B5;

    B4:
        Mysekai.FixtureModel.SetCustomFixtureRotation(/* … */);

    B5:
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x19 == 0) goto B8;
        TailCall(Sekai.Mysekai.FixtureView.SetCustomFixtureRotation);

    B8:
        UnresolvedCall();
    }

    public void RotationSquareToRight()
    {
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        Mysekai.FixtureModel.RotationSquareToRight(/* … */);
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B9;
        Mysekai.FixtureView.RotationToRight(/* … */);
        if (x0 == 0) goto B9;
        Mysekai.FixtureModel.GetFieldPosition(/* … */);
        Mysekai.FieldPosition.ToVector3(/* … */);
        if (x20 == 0) goto B9;
        Mysekai.FixtureView.SetPosition(/* … */);
        Mysekai.FixtureController.UpdateMotionAreaBoundList(/* … */);
        Mysekai.FixtureController.UpdateCutsceneAreaBoundList(/* … */);
        Mysekai.FixtureController.UpdateAddUsingGridBoundList(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    private IReadOnlyList<GridBound> Sekai.Mysekai.IFixtureFootprint.get_AddUsingGridBounds()
    {
        return Result();
    }

    public void SetActionPointUsingState(int characterId, int index, bool isUsing)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w19 & (1UL << 31)) != 0) goto B10;
        if (x8 == 0) goto B40;
        if (x23 == 0) goto B40;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, w19
        if (ArmCondition.GT) goto B12;

    B10:
        return;

    B11:
        CallIndirect(x8);
        // cmp w0, w19
        if (ArmCondition.LE) goto B10;

    B12:
        if (x8 == 0) goto B40;
        if (x23 == 0) goto B40;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B21;
        goto B40;

    B20:
        CallIndirect(x8);
        if (x0 == 0) goto B40;

    B21:
        if (x8 == 0) goto B40;
        if (x23 == 0) goto B40;
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B30;
        goto B40;

    B29:
        CallIndirect(x8);
        if (x0 == 0) goto B40;

    B30:
        Mysekai.FixtureController.SetActionSlotFromLocateIndex(/* … */);
        if ((w21 & (1UL << 0)) != 0) goto B10;
        if (x8 == 0) goto B40;
        if (x20 == 0) goto B40;
        if (x9 == 0) goto B37;

    B35:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B35;

    B37:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B40;

    B38:
        return;

    B39:
        CallIndirect(x8);
        if (x0 != 0) goto B38;

    B40:
        UnresolvedCall();
    }

    public void SetActionSlot(int slot, bool flag)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B8;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void SetActionSlotFromLocateIndex(int locateIndex, bool flag)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        if (x22 == 0) goto B15;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B16;

    B9:

    B16:
        CallIndirect(x8);
        if (w9 == 0) goto B18;
        Mysekai.MysekaiTalkUtility.TryParseActionPointNameToSlotId(/* … */);
        if (w0 != 0) goto B14;

    B12:
        return;

    B18:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.TryParseActionPointNameToSlotId(/* … */);
        if (w0 == 0) goto B12;

    B14:
        Mysekai.FixtureController.SetActionSlot(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    public void SetAnimationTrigger(string trigger)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.FixtureView.SetAnimationTrigger);

    B5:
        UnresolvedCall();
    }

    public void SetColorId(int coloId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B23;
        if (x21 == 0) goto B15;
        MysekaiFixtureColorId.op_Explicit(/* … */);
        Mysekai.FixtureColorDataCollection.Get(/* … */);
        if (x0 == 0) goto B15;
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B17;

    B7:
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B9:
        if (w8 == 0) goto B21;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(CP.LogUtility.LogError);

    B15:
        return;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B17:
        if (x0 == 0) goto B23;
        TailCall(Sekai.Mysekai.FixtureView.SetColor);

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B23:
        UnresolvedCall();
    }

    public void SetDither(float alpha)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.FixtureView.SetDither);

    B5:
        UnresolvedCall();
    }

    public void SetGridPosition(GridPosition grid)
    {
        if (x0 == 0) goto B4;
        Mysekai.FixtureModel.SetCenter(/* … */);
        if (x0 == 0) goto B4;
        Mysekai.FixtureModel.GetFieldPosition(/* … */);
        Mysekai.FieldPosition.ToVector3(/* … */);
        if (x20 == 0) goto B4;
        Mysekai.FixtureView.SetPosition(/* … */);
        Mysekai.FixtureController.UpdateCollisionBox2DCenter(/* … */);
        Mysekai.FixtureController.UpdateMotionAreaBoundList(/* … */);
        Mysekai.FixtureController.UpdateCutsceneAreaBoundList(/* … */);
        Mysekai.FixtureController.UpdateAddUsingGridBoundList(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public void SetLocatedSiteType(MysekaiSiteType siteType)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.FixtureModel.SetLocatedSiteType);

    B5:
        UnresolvedCall();
    }

    public void SetLongPressHighlight(bool on)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (x21 == 0) goto B16;

    B2:
        if (w8 == 0) goto B7;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B2;

    B16:
        Mysekai.MysekaiGraphicsConfigLoader.LoadFromResource(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B8:
        if (w20 == 0) goto B12;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        goto B13;

    B12:

    B13:
        if (x0 == 0) goto B15;
        TailCall(Sekai.Mysekai.FixtureView.SetAdditiveColor);

    B15:
        UnresolvedCall();
    }

    public void SetMusicAssetVariantId(Nullable<int> musicAssetVariantId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B17;
        if (x9 == 0) goto B5;
        return;

    B5:
        System.String.Format(/* … */);
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B7:
        if (w8 == 0) goto B15;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(CP.LogUtility.LogError);

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B17:
        UnresolvedCall();
    }

    public void SetNPCOnlyTalkUsingFlag(bool isUsing, int talkCharacterCharacterUnitId, NPCAvatarAITalkType type)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.FixtureView.SetIsUsingNPC);

    B5:
        UnresolvedCall();
    }

    public void SetParent(Transform parent)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Transform.SetParent);

    B3:
        UnresolvedCall();
    }

    public void SetPlayerActionPointUsingState(int index, bool isUsing)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w19 & (1UL << 31)) != 0) goto B10;
        if (x8 == 0) goto B40;
        if (x22 == 0) goto B40;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, w19
        if (ArmCondition.GT) goto B12;

    B10:
        return;

    B11:
        CallIndirect(x8);
        // cmp w0, w19
        if (ArmCondition.LE) goto B10;

    B12:
        if (x8 == 0) goto B40;
        if (x22 == 0) goto B40;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B21;
        goto B40;

    B20:
        CallIndirect(x8);
        if (x0 == 0) goto B40;

    B21:
        if (x8 == 0) goto B40;
        if (x22 == 0) goto B40;
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B30;
        goto B40;

    B29:
        CallIndirect(x8);
        if (x0 == 0) goto B40;

    B30:
        Mysekai.FixtureController.SetActionSlotFromLocateIndex(/* … */);
        if ((w21 & (1UL << 0)) != 0) goto B10;
        if (x8 == 0) goto B40;
        if (x20 == 0) goto B40;
        if (x9 == 0) goto B37;

    B35:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B35;

    B37:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B40;

    B38:
        return;

    B39:
        CallIndirect(x8);
        if (x0 != 0) goto B38;

    B40:
        UnresolvedCall();
    }

    public void SetPosition(Vector3 position)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.FixtureView.SetPosition);

    B5:
        UnresolvedCall();
    }

    public void SetRendererActive(bool visible)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.FixtureView.SetRendererActive);

    B5:
        UnresolvedCall();
    }

    public void SetRotate(Direction dir)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        Mysekai.FixtureModel.SetRotate(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B5;
        Mysekai.FixtureView.SetRotation(/* … */);
        Mysekai.FixtureController.UpdateMotionAreaBoundList(/* … */);
        Mysekai.FixtureController.UpdateCutsceneAreaBoundList(/* … */);
        TailCall(Sekai.Mysekai.FixtureController.UpdateAddUsingGridBoundList);

    B5:
        UnresolvedCall();
    }

    public void SetUnderFixtureUid(MysekaiUniqueID uid)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.FixtureModel.SetUnderFixtureUid);

    B2:
        return;
    }

    public void SetVisible(bool visible)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B6:
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B9:
        UnresolvedCall();
    }

    public void Setup(int fixtureId, int colorId, MysekaiUniqueID uId, MysekaiLayoutType layoutType)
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
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        Mysekai.FixtureModel.Setup(/* … */);
        if (x0 == 0) goto B38;
        Mysekai.FixtureView.SetupRenderer(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        MasterDataManager.GetMysekaiFixtureTag(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B21;
        UnresolvedCall();
        if (w8 == 0) goto B22;

    B9:
        Mysekai.MysekaiFixtureUtility.IsSystemFixture(/* … */);
        if (w0 == 0) goto B23;

    B10:
        if (x21 == 0) goto B38;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x8 == 0) goto B38;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B38;
        _ = UnityEngine.Transform.position;
        if (w8 == 0) goto B28;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B29;

    B17:
        if (x21 == 0) goto B38;
        Mysekai.HouseView.GetBoxCollider2DCenter(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        goto B30;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B22:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsSystemFixture(/* … */);
        if (w0 != 0) goto B10;

    B23:
        if (x8 == 0) goto B38;
        if (x8 == 0) goto B38;
        Mysekai.GridSize.op_Implicit(/* … */);
        if (x8 == 0) goto B38;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B38;
        Mysekai.FixtureView.Setup(/* … */);
        goto B35;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;

    B29:

    B30:
        if (x8 == 0) goto B38;
        if (x8 == 0) goto B38;
        Mysekai.GridSize.op_Implicit(/* … */);
        if (x8 == 0) goto B38;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B38;
        Mysekai.FixtureView.SetupForHomeFixture(/* … */);

    B35:
        Mysekai.FixtureController.SetupGimmickFixture(/* … */);
        Mysekai.FixtureController.SetupSystemFixture(/* … */);
        Mysekai.FixtureController.SetupFixtureIdleAnimation(/* … */);
        return;

    B38:
        UnresolvedCall();
    }

    public void SetupCanvasData(int cardID, bool isTraining)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public void SetupCharacterFixturePreview(int id, int colorId)
    {
        if (x0 == 0) goto B4;
        Mysekai.FixtureModel.SetupDummy(/* … */);
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.FixtureView.SetupFixtureIdleAnimation);

    B4:
        UnresolvedCall();
    }

    public void SetupCustom(int id, int customFixtureId, MysekaiUniqueID uId, MysekaiLayoutType layoutType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        Mysekai.FixtureModel.SetupCustom(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMysekaiFixtureTag(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        Mysekai.GridSize.op_Implicit(/* … */);
        if (x8 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B10;
        Mysekai.FixtureView.Setup(/* … */);
        Mysekai.FixtureController.SetupGimmickFixture(/* … */);
        Mysekai.FixtureController.SetupSystemFixture(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Sekai.Mysekai.FixtureView.SetupRenderer);

    B10:
        UnresolvedCall();
    }

    public void SetupCustomFixtureAttachBondsHonorData(int bondsHonorId, bool isFullSize, int bondsHonorWordId, bool isInverse, bool isUnitVirtualSinger)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public void SetupCustomFixtureHonorCustomize(int honorBackgroundId, int honorWordId)
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
    }

    public void SetupCustomFixtureResourceId(int resourceId)
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
    }

    public void SetupCustomFixtureTraining(bool isTraining)
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
    }

    public void SetupCustomFixtureView(GameObject attachObject, Transform rotateTransform)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.FixtureView.SetupCustomFixture);

    B5:
        UnresolvedCall();
    }

    public void SetupDummy(int id, int colorId)
    {
        if (x0 == 0) goto B8;
        Mysekai.FixtureModel.SetupDummy(/* … */);
        if (x0 == 0) goto B8;
        Mysekai.FixtureModel.GetCurrentGridSize(/* … */);
        if (x20 == 0) goto B8;
        Mysekai.FixtureView.SetupCollisionBox2D(/* … */);
        if (x0 == 0) goto B8;
        Mysekai.FixtureModel.GetCurrentGridSize(/* … */);
        if (x20 == 0) goto B8;
        Mysekai.FixtureView.SetupTouchCollider(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        Mysekai.FixtureView.SetUniqueID(/* … */);
        TailCall(Sekai.Mysekai.FixtureController.SetupFixtureIdleAnimation);

    B8:
        UnresolvedCall();
    }

    private void SetupFixtureIdleAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        // cmp w9, #7
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B10;
        Mysekai.FixtureView.SetupFixtureIdleAnimation(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.FixtureCharacterBehavior>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void SetupGimmickFixture()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        if (w8 == 0) goto B8;
        Mysekai.MysekaiFixtureUtility.IsGimmickFixture(/* … */);
        if (w0 == 0) goto B9;

    B5:
        if (x0 == 0) goto B10;
        Mysekai.FixtureView.SetActionSensorType(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Sekai.Mysekai.FixtureModel.SetGimmickFixtureStateType);

    B8:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsGimmickFixture(/* … */);
        if (w0 != 0) goto B5;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void SetupLayout(MysekaiSiteType modelSiteType, MysekaiLayoutType layoutDataLayoutType, GridPosition gridPosition, Direction dir)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        Mysekai.FixtureModel.SetLocatedSiteType(/* … */);
        Mysekai.FixtureController.ForceSetRotate(/* … */);
        Mysekai.FixtureController.SetGridPosition(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Mysekai.MysekaiFixtureUtility.AdjustStackPosition);

    B6:
        UnresolvedCall();
    }

    private void SetupSystemFixture()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B16;
        // cmp w8, #5
        if (ArmCondition.NE) goto B33;
        if (x0 == 0) goto B31;
        Mysekai.FixtureView.SetActionSensorType(/* … */);
        UnresolvedCall();

    B8:
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B31;
        TailCall(Unresolved);

    B33:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        MasterDataManager.GetMasterSystemFixture(/* … */);
        if (x0 == 0) goto B16;
        // cmp w8, #3
        if (ArmCondition.GT) goto B40;
        // cmp w8, #1
        if (ArmCondition.GT) goto B45;
        if (w8 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        if (x0 == 0) goto B31;
        TailCall(Sekai.Mysekai.FixtureView.SetActionSensorType);

    B40:
        // cmp w8, #5
        if (ArmCondition.GT) goto B49;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B23;
        // cmp w8, #5
        if (ArmCondition.NE) goto B16;
        if (x0 == 0) goto B31;
        TailCall(Sekai.Mysekai.FixtureView.SetActionSensorType);

    B45:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B25;
        // cmp w8, #3
        if (ArmCondition.NE) goto B16;
        if (x0 == 0) goto B31;
        TailCall(Sekai.Mysekai.FixtureView.SetActionSensorType);

    B49:
        // cmp w8, #6
        if (ArmCondition.EQ) goto B27;
        // cmp w8, #7
        if (ArmCondition.NE) goto B16;
        if (x0 == 0) goto B31;
        TailCall(Sekai.Mysekai.FixtureView.SetActionSensorType);

    B16:
        return;

    B21:
        if (x0 == 0) goto B31;
        TailCall(Sekai.Mysekai.FixtureView.SetActionSensorType);

    B23:
        if (x0 == 0) goto B31;
        Mysekai.FixtureView.SetActionSensorType(/* … */);
        UnresolvedCall();
        goto B8;

    B25:
        if (x0 == 0) goto B31;
        TailCall(Sekai.Mysekai.FixtureView.SetActionSensorType);

    B27:
        if (x0 == 0) goto B31;
        Mysekai.FixtureView.SetActionSensorType(/* … */);
        UnresolvedCall();
        goto B8;

    B31:
        UnresolvedCall();
    }

    public void ShowEffect(string name)
    {
        // Generated implementations: 1, 56 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B46;
        UnresolvedCall();
        if (x0 == 0) goto B46;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B46;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B46;
        if (x9 == 0) goto B59;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B8;

    B59:
        UnresolvedCall();
        goto B60;

    B11:

    B60:
        CallIndirect(x9);

    B13:
        if (x19 == 0) goto B41;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        if (x19 == 0) goto B42;
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B28;

    B27:

    B28:
        CallIndirect(x8);
        if (x0 == 0) goto B44;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B43;
        UnityEngine.GameObject.SetActive(/* … */);
        UnityEngine.ParticleSystem.Play(/* … */);
        goto B13;

    B31:
        if (x20 == 0) goto B39;

    B32:
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        CallIndirect(x8);

    B39:
        if (x19 != 0) goto B47;
        return;

    B41:
        UnresolvedCall();
        goto B45;

    B42:
        UnresolvedCall();
        goto B45;

    B43:
        UnresolvedCall();
        goto B45;

    B44:
        UnresolvedCall();

    B45:

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;

    B61:
        // cmp w1, #1
        if (ArmCondition.NE) goto B63;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B32;
        goto B39;

    B63:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ShowEmoticon(string emoticonName, bool isPlaySe, Camera camera)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        Mysekai.FixtureView.ShowEmoticonAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B8:
        UnresolvedCall();
    }

    public void ShowFixture()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.FixtureController.SetVisible(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B16;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B8:
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;

    B13:
        if (x0 == 0) goto B16;
        _ = UnityEngine.ParticleSystem.main;
        UnityEngine.ParticleSystem.MainModule.set_playOnAwake(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B13;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public void ShowPreviewObject()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.FixtureView.VisiblePreviewObject);

    B5:
        UnresolvedCall();
    }

    public void ShowPutEffect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        Mysekai.BitUtility.HasAnyFlag<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 == 0) goto B13;
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        Mysekai.GridSize.op_Implicit(/* … */);
        if (x0 == 0) goto B23;
        _ = Mysekai.FixtureView.Position;
        if (x8 == 0) goto B23;
        if (x9 == 0) goto B23;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        Mysekai.MysekaiFixtureUtility.ShowWallPutEffect(/* … */);
        goto B22;

    B13:
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        Mysekai.BitUtility.HasAnyFlag<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 == 0) goto B22;
        if (x0 == 0) goto B23;
        Mysekai.FixtureModel.GetCurrentGridSize(/* … */);
        if (x0 == 0) goto B23;
        _ = Mysekai.FixtureView.Position;
        if (x8 == 0) goto B23;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        Mysekai.MysekaiFixtureUtility.ShowFieldPutEffect(/* … */);

    B22:
        return;

    B23:
        UnresolvedCall();
    }

    public void StartLipSync(CriAtomExOutputAnalyzer analyzer)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.FixtureView.StartLipSync);

    B5:
        UnresolvedCall();
    }

    public void StopLipSync()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.FixtureView.StopLipSync);

    B5:
        UnresolvedCall();
    }

    public void SwitchGimmickFixtureState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        // cmp w8, #1
        Mysekai.FixtureModel.SetGimmickFixtureStateType(/* … */);
        if (x0 == 0) goto B17;
        Mysekai.FixtureView.SwitchGimmickFixtureAnimation(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        if (x0 == 0) goto B17;
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        if (x8 == 0) goto B17;
        System.Enum.ToString(/* … */);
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
        return;

    B17:
        UnresolvedCall();
    }

    public bool TryReserve(NPCAvatarPresenter npc)
    {
        if (x1 == 0) goto B3;
        // cmp x8, #0
        // ccmp x8, x1, #4, ne
        if (ArmCondition.NE) goto B3;
        UnresolvedCall();
        return Result();

    B3:
        return Result();
    }

    public void Unreserve(NPCAvatarPresenter npc)
    {
        // cmp x8, x1
        if (ArmCondition.EQ) goto B2;
        return;

    B2:
        TailCall(Unresolved);
    }

    private void UpdateAddUsingGridBoundList()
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
        if (x20 == 0) goto B31;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        Mysekai.FixtureController.GetRotatedCenterGrid(/* … */);
        if (x0 == 0) goto B31;
        Mysekai.FixtureModel.GetCurrentAddUsingGridList(/* … */);
        if (x0 == 0) goto B31;
        if (x0 == 0) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if ((w9 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B43:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B28;
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        Mysekai.GridPosition.op_Addition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        CallConstructor<Mysekai.GridBound>(/* … */);
        if (x0 == 0) goto B29;
        UnresolvedCall();
        goto B11;

    B26:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B27:
        return;

    B28:
        UnresolvedCall();
        goto B30;

    B29:
        UnresolvedCall();

    B30:

    B31:
        UnresolvedCall();
        goto B45;
        goto B45;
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
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B27;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateBoundLists()
    {
        Mysekai.FixtureController.UpdateMotionAreaBoundList(/* … */);
        Mysekai.FixtureController.UpdateCutsceneAreaBoundList(/* … */);
        TailCall(Sekai.Mysekai.FixtureController.UpdateAddUsingGridBoundList);
    }

    private void UpdateCollisionBox2DCenter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B22;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Mysekai.MysekaiFixtureUtility.IsSystemFixture(/* … */);
        if (w8 == 0) goto B12;
        if (x0 == 0) goto B22;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;
        goto B18;

    B12:
        if (x0 == 0) goto B22;
        if (x19 == 0) goto B21;
        _ = Mysekai.FixtureView.Position;
        TailCall(Sekai.Mysekai.MysekaiCollisionBox2D.SetCenter);

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B16:
        if (x20 == 0) goto B22;
        Mysekai.HouseView.GetBoxCollider2DCenter(/* … */);

    B18:
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B21;
        Mysekai.MysekaiCollisionBox2D.SetCenter(/* … */);

    B21:
        return;

    B22:
        UnresolvedCall();
    }

    private void UpdateConvert()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        _ = Mysekai.MysekaiConvertSlotStateDetector.HasProcessingSlot;
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B9;
        TailCall(Sekai.Mysekai.FixtureView.PlayFixtureActivateEffect);

    B7:
        if (x0 == 0) goto B9;
        TailCall(Sekai.Mysekai.FixtureView.StopFixtureActivateEffect);

    B9:
        UnresolvedCall();
    }

    private void UpdateCutsceneAreaBoundList()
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
        if (x20 == 0) goto B31;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        Mysekai.FixtureController.GetRotatedCenterGrid(/* … */);
        if (x0 == 0) goto B31;
        Mysekai.FixtureModel.GetCurrentCutsceneAreaGridList(/* … */);
        if (x0 == 0) goto B31;
        if (x0 == 0) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if ((w9 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B43:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B28;
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        Mysekai.GridPosition.op_Addition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        CallConstructor<Mysekai.GridBound>(/* … */);
        if (x0 == 0) goto B29;
        UnresolvedCall();
        goto B11;

    B26:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B27:
        return;

    B28:
        UnresolvedCall();
        goto B30;

    B29:
        UnresolvedCall();

    B30:

    B31:
        UnresolvedCall();
        goto B45;
        goto B45;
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
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B27;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateCutsceneAreaWithinGrid(GridData gridData)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.FixtureModel.UpdateCutsceneAreaWithinGrid);

    B5:
        UnresolvedCall();
    }

    private void UpdateGate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        Mysekai.MysekaiUtility.IsMysekaiGateActivateTime(/* … */);
        if (w8 == 0) goto B7;

    B3:
        if (x0 == 0) goto B9;
        TailCall(Sekai.Mysekai.FixtureView.PlayFixtureActivateEffect);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        Mysekai.MysekaiUtility.IsMysekaiGateActivateTime(/* … */);
        if (w8 != 0) goto B3;

    B7:
        if (x0 == 0) goto B9;
        TailCall(Sekai.Mysekai.FixtureView.StopFixtureActivateEffect);

    B9:
        UnresolvedCall();
    }

    public void UpdateMotionAreaAndCutsceneArea(IReadOnlyList<FixtureController> otherFixtureList)
    {
        if (x0 == 0) goto B3;
        Mysekai.FixtureModel.UpdateMotionAreaOverlap(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.FixtureModel.UpdateCutsceneAreaOverlap);

    B3:
        UnresolvedCall();
    }

    private void UpdateMotionAreaBoundList()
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
        if (x20 == 0) goto B31;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        Mysekai.FixtureController.GetRotatedCenterGrid(/* … */);
        if (x0 == 0) goto B31;
        Mysekai.FixtureModel.GetCurrentMotionAreaGridList(/* … */);
        if (x0 == 0) goto B31;
        if (x0 == 0) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if ((w9 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B43:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B28;
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        Mysekai.GridPosition.op_Addition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        CallConstructor<Mysekai.GridBound>(/* … */);
        if (x0 == 0) goto B29;
        UnresolvedCall();
        goto B11;

    B26:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B27:
        return;

    B28:
        UnresolvedCall();
        goto B30;

    B29:
        UnresolvedCall();

    B30:

    B31:
        UnresolvedCall();
        goto B45;
        goto B45;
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
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B27;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateMusicPlay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        if (x8 == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B18:
        if ((w9 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        // cmp w20, w21
        if (ArmCondition.NE) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (x0 == 0) goto B17;
        Mysekai.FixtureView.PlayFixtureActivateEffect(/* … */);
        return;

    B15:
        if (x0 == 0) goto B17;
        Mysekai.FixtureView.StopFixtureActivateEffect(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    private T WaitAddComponent<T>(GameObject gameObject)
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        UnityEngine.GameObject.TryGetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B5;
        return Result();

    B5:
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public void add_FixtureTimelineDispose(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    public IReadOnlyList<FixtureAttachPoint> get_ActionPoints()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public string get_AssetBundleName()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public GridBound get_BoundingBox()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.FixtureModel.GetBoundingBox);

    B5:
        UnresolvedCall();
    }

    public FixtureCanvasData get_CanvasData()
    {
        return Result();
    }

    public GridPosition get_Center()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    public MysekaiCollisionBox2D get_CollisionBox()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public ICollisionObject get_CollisionObject()
    {
        return Result();
    }

    public int get_ColorId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public Vector3Int get_CurrentGridSize()
    {
        if (x0 == 0) goto B2;
        Mysekai.FixtureModel.GetCurrentGridSize(/* … */);
        return Result();

    B2:
        UnresolvedCall();
    }

    public FixtureCustomData get_CustomData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public CustomFixtureAttachBondsHonorData get_CustomFixtureAttachBondsHonorData()
    {
        return Result();
    }

    public Direction get_FixtureDirection()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    public MysekaiFixtureHandleType get_FixtureHandleType()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_FixtureId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public IFixtureTimelineView get_FixtureTimelineView()
    {
        return Result();
    }

    public MysekaiFixtureType get_FixtureType()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public Animator get_ForTimelineAnimator()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public Vector3 get_GlobalPosition()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.FixtureView.get_Position);

    B5:
        UnresolvedCall();
    }

    public Vector3Int get_GridSizeOrigin()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        Mysekai.GridSize.op_Implicit(/* … */);
        return Result();

    B3:
        UnresolvedCall();
    }

    public float get_Height()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        Mysekai.GridSize.op_Implicit(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public bool get_IsCutsceneAreaOverlap()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.FixtureModel.get_IsCutsceneAreaOverlap);

    B5:
        UnresolvedCall();
    }

    public bool get_IsCutsceneAreaWithinGrid()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_IsDisposed()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B2:
        if (w8 == 0) goto B11;

    B13:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w8 == 0) goto B15;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;

    B15:
        if (w9 == 0) goto B17;
        TailCall(UnityEngine.Object.op_Equality);

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B11:
        UnresolvedCall();
        goto B13;

    B17:
        UnresolvedCall();
        TailCall(UnityEngine.Object.op_Equality);

    B12:
        UnresolvedCall();
    }

    public bool get_IsMotionAreaOverlap()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.FixtureModel.get_IsMotionAreaOverlap);

    B5:
        UnresolvedCall();
    }

    public bool get_IsReserved()
    {
        // cmp x8, #0
        return Result();
    }

    public FixtureLayoutData get_LayoutData()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public MysekaiSiteType get_LocatedSiteType()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_MaxY()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.FixtureLayoutData.get_MaxY);

    B3:
        UnresolvedCall();
    }

    public bool get_NPCOnlyTalkUsingFlag()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.FixtureView.get_IsUsingNPC);

    B5:
        UnresolvedCall();
    }

    public string get_Name()
    {
        return Result();
    }

    public MysekaiPlayerActionType get_PlayerActionType()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_PutSoundId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public MysekaiFixturePutType get_PutType()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public float get_RawStackHeight()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.FixtureModel.get_StackHeight);

    B5:
        UnresolvedCall();
    }

    public List<StackEnableData> get_StackEnableData()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public float get_StackHeight()
    {
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B7;
        _ = Mysekai.FixtureModel.StackHeight;
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B7;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B14;
        _ = Mysekai.FixtureModel.StackHeight;
        return Result();

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        Mysekai.GridSize.op_Implicit(/* … */);
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    public Nullable<MysekaiSystemFixtureType> get_SystemFixtureType()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public MasterMysekaiFixtureTag get_Tag()
    {
        return Result();
    }

    public MysekaiUniqueID get_UId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public GameObject get_ViewObject()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Component.get_gameObject);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public void remove_FixtureTimelineDispose(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    private void set_CanvasData(FixtureCanvasData value)
    {
        TailCall(Unresolved);
    }

    private void set_CustomFixtureAttachBondsHonorData(CustomFixtureAttachBondsHonorData value)
    {
        TailCall(Unresolved);
    }

    private void set_Name(string value)
    {
        TailCall(Unresolved);
    }

    private void set_Tag(MasterMysekaiFixtureTag value)
    {
        TailCall(Unresolved);
    }

    // Generated implementations without a unique parent method: 1.
}
