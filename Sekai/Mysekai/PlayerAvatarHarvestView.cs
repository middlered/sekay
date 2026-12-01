// Sekai.Mysekai.PlayerAvatarHarvestView
namespace Sekai.Mysekai;

class PlayerAvatarHarvestView
{
    public PlayerAvatarHarvestView(PlayerAvatarView view)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    private GameObject CreateBulkHarvestModel()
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B15;

    B6:
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B8:
        if (w8 == 0) goto B19;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B15:
        if (x8 == 0) goto B20;
        TailCall(CP.GameObjectUtility.Instantiate);

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B19:
        UnresolvedCall();
        goto B9;

    B20:
        UnresolvedCall();
    }

    private GameObject CreateToolModel(ToolDataModel toolDataModel, Transform parent)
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
        if (x20 == 0) goto B24;
        if (x8 == 0) goto B24;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B24;
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B19;

    B9:
        if (x8 == 0) goto B24;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B12:
        if (w8 == 0) goto B22;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B19:
        TailCall(CP.GameObjectUtility.Instantiate);

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B24:
        UnresolvedCall();
    }

    public void HideBulkHarvestToolModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        UnresolvedCall();
    }

    public void HideToolModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B5;

    B13:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        UnresolvedCall();
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        goto B18;
        goto B18;

    B18:
        // cmp w1, #1
        if (ArmCondition.NE) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void LoadOrCreateToolModel(ToolDataModel toolDataModel)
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
        if (x0 == 0) goto B26;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B32:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B5;

    B13:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        if (x20 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B24;

    B20:
        if (x8 == 0) goto B26;
        Mysekai.PlayerAvatarHarvestView.CreateToolModel(/* … */);
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B24:
        return;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        goto B28;
        goto B28;

    B28:
        // cmp w1, #1
        if (ArmCondition.NE) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnCollisionEnter(ICollisionObject mysekaiCollisionObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B34;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B10;
        goto B41;

    B9:
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.NE) goto B41;

    B10:
        // cmp w11, w10
        if (ArmCondition.LO) goto B12;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B25;

    B12:
        UnresolvedCall();
        if (x0 == 0) goto B18;
        if (x9 == 0) goto B37;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B15;

    B37:
        goto B40;

    B18:
        UnresolvedCall();
        if (x0 == 0) goto B41;
        if (x9 == 0) goto B39;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B44;
        if (ArmCondition.NE) goto B21;

    B39:

    B40:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B41:
        return;

    B25:
        _ = Mysekai.HarvestObjectDataManager.Instance;
        if (x0 == 0) goto B34;
        Mysekai.HarvestObjectDataManager.GetMysekaiDropItemModel(/* … */);
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x20 == 0) goto B34;
        if (x0 == 0) goto B34;
        Mysekai.HarvestUserDataManager.CanCollectResource(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B30;
        Mysekai.HarvestUtility.NoticeCollectItem(/* … */);

    B30:
        _ = Mysekai.MysekaiDropItemManager.Instance;
        if (x0 == 0) goto B34;
        TailCall(Sekai.Mysekai.MysekaiDropItemManager.AddDropItem);

    B43:
        TailJumpIndirect(x2);

    B44:
        TailJumpIndirect(x2);

    B34:
        UnresolvedCall();
    }

    public void OnCollisionExit(ICollisionObject mysekaiCollisionObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B19;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B11;
        if (x9 == 0) goto B25;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B8;

    B25:
        goto B28;

    B11:
        UnresolvedCall();
        if (x0 == 0) goto B30;
        if (x9 == 0) goto B27;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B14;

    B27:

    B28:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B29:
        TailJumpIndirect(x2);

    B30:
        return;

    B19:
        _ = Mysekai.MysekaiDropItemManager.Instance;
        if (x0 == 0) goto B22;
        TailCall(Sekai.Mysekai.MysekaiDropItemManager.RemoveDropItem);

    B32:
        TailJumpIndirect(x2);

    B22:
        UnresolvedCall();
    }

    public UniTask PlayAnimation(HarvestObjectPresenter targetObject, ToolDataModel selectTool, HarvestToolState harvestToolState = (HarvestToolState)3, CancellationToken cancellationToken)
    {
        // Async MoveNext: 1440 bytes, 93 blocks, 37 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Mysekai.HarvestObjectPresenter.get_MysekaiSiteHarvestFixtureType x2
        // Async call: Sekai.Mysekai.HarvestObjectPresenter.get_Position x1
        // Async call: Sekai.Mysekai.HarvestUtility.GetHarvestAnimationName x1
        // Async call: Sekai.Mysekai.PlayerAvatarHarvestView.RotatePlayerForCamera x1
        // Async call: Sekai.Mysekai.PlayerAvatarHarvestView.RotatePlayerForTargetObject x1
        // Async call: Sekai.Mysekai.PlayerAvatarView.PlayAnimation x1
        // Async call: System.ArgumentOutOfRangeException..ctor x1
        // Async call: System.String.IsNullOrEmpty x1
        // Generated implementations: 2, 1452 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void PlayHarvestAnimation(MysekaiSiteHarvestFixtureType mysekaiSiteHarvestFixtureType, ToolDataModel toolDataModel, HarvestToolState harvestToolState = (HarvestToolState)3)
    {
        Mysekai.HarvestUtility.GetHarvestAnimationName(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.PlayerAvatarView.PlayAnimation);

    B4:
        UnresolvedCall();
    }

    private void RotatePlayerForCamera(CancellationToken token)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Transform.eulerAngles;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Transform.position;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Transform.position;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x20 == 0) goto B18;
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DORotate(/* … */);
        TailCall(Sekai.TweenAwaiterExtention.ToAwaiter);

    B18:
        UnresolvedCall();
    }

    private UniTask RotatePlayerForTargetObject(Vector3 targetObjectPosition, CancellationToken token)
    {
        // Async MoveNext: 916 bytes, 53 blocks, 16 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions.DORotate x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: UnityEngine.Component.get_transform x3
        // Async call: UnityEngine.Quaternion.Internal_MakePositive x1
        // Async call: UnityEngine.Quaternion.Internal_ToEulerRad x1
        // Async call: UnityEngine.Quaternion.LookRotation x1
        // Async call: UnityEngine.Transform.get_position x2
        // Generated implementations: 2, 928 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask RotateTargetObject(Vector3 targetObjectPosition, CancellationToken token)
    {
        // Async MoveNext: 1900 bytes, 106 blocks, 41 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions.DORotateQuaternion x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToUniTask x1
        // Async call: UnityEngine.Component.get_transform x4
        // Async call: UnityEngine.Quaternion.Internal_FromEulerRad x1
        // Async call: UnityEngine.Transform.get_forward x1
        // Async call: UnityEngine.Transform.get_position x1
        // Async call: UnityEngine.Transform.get_rotation x1
        // Generated implementations: 2, 1912 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SetAnimationSpeed(float animationSpeed)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.PlayerAvatarView.UpdateAnimationSpeed);

    B5:
        UnresolvedCall();
    }

    public void ShowBulkHarvestToolModel()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if (w0 != 0) goto B5;

    B2:
        if (x0 == 0) goto B6;

    B3:
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if (w0 == 0) goto B2;

    B5:
        Mysekai.PlayerAvatarHarvestView.CreateBulkHarvestModel(/* … */);
        UnresolvedCall();
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void ShowToolModel(ToolDataModel toolDataModel, MysekaiSiteHarvestFixtureType mysekaiSiteHarvestFixtureType)
    {
        if (x1 == 0) goto B8;
        if (w8 == 0) goto B8;
        // cmp w2, #2
        if (ArmCondition.LO) goto B9;
        // cmn w8, #8
        if (ArmCondition.LO) goto B10;

    B8:
        return;

    B9:
        TailCall(Sekai.Mysekai.PlayerAvatarHarvestView.LoadOrCreateToolModel);

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask WaitAnimationEnd(ToolDataModel toolDataModel, MysekaiSiteHarvestFixtureType fixtureType, CancellationToken cancellationToken, HarvestToolState harvestToolState = (HarvestToolState)3)
    {
        // Async MoveNext: 996 bytes, 57 blocks, 24 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.Mysekai.HarvestUtility.GetHarvestActionTime x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 1008 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public GameObject get_BulkHarvestModelObject()
    {
        return Result();
    }

}
