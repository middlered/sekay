// Sekai.Mysekai.ScreenLayerMysekaiHUD
namespace Sekai.Mysekai;

class ScreenLayerMysekaiHUD
{
    public ScreenLayerMysekaiHUD()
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer..ctor);
    }

    public void AddMysekaiPlayerHUD(MysekaiPlayerHUD hud)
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

    public ObjectAttentionHeadUpDisplay CreateObjectHeadUpDisplayIcon(MysekaiUniqueID uid, Transform target, Vector3 offset, MysekaiSiteType siteType)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaObjectHeadUpDisplayController.CreateObjectAttentionIcon);

    B5:
        UnresolvedCall();
    }

    public MysekaiTutorialNavigateArrow CreateTutorialNavigateArrow(Transform target, float offsetY)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.ScreenLayerMysekaiHUD.DestroyTutorialNavigateArrow(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B9;
        Mysekai.MysekaiTutorialNavigateArrow.Setup(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    public MysekaiNavigateHeadUpDisplay CreateTutorialNavigateIcon(MysekaiUniqueID uid, Transform target, Vector3 offset, MysekaiSiteType siteType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x0 == 0) goto B16;
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B9:
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        if (x22 == 0) goto B16;
        Mysekai.MysekaiNavigateHeadUpDisplay.Initialize(/* … */);
        Mysekai.MysekaiNavigateHeadUpDisplay.SetupUid(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        return Result();

    B16:
        UnresolvedCall();
    }

    private void DeleteTweet(TweetHUDEvent eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B15;
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.parent;
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Object.Destroy(/* … */);

    B11:
        if (x0 == 0) goto B15;
        Mysekai.TweetHeadUpDisplay.Dispose(/* … */);
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void DeleteTweetIfNPCHiding()
    {
        // Generated implementations: 1, 40 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (w8 == 0) goto B77;
        if (x1 == 0) goto B12;

    B73:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B15;

    B74:
        if (x9 == 0) goto B75;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B78;
        if (ArmCondition.NE) goto B8;

    B75:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B18;
        goto B50;

    B77:
        UnresolvedCall();
        if (x1 != 0) goto B73;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B74;

    B15:
        UnresolvedCall();

    B78:
        CallIndirect(x9);
        if (x0 == 0) goto B50;

    B18:
        goto B20;

    B19:
        if (x20 == 0) goto B50;

    B20:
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
        if ((w0 & (1UL << 0)) == 0) goto B40;
        if (x20 == 0) goto B53;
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
        if (x0 == 0) goto B51;
        if (x0 == 0) goto B52;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if (x0 == 0) goto B55;
        CallIndirect(x9);
        if (x0 == 0) goto B54;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B19;

    B40:
        if (x20 == 0) goto B48;

    B41:
        if (x9 == 0) goto B45;

    B43:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B46;
        if (ArmCondition.NE) goto B43;

    B45:
        UnresolvedCall();
        goto B47;

    B46:

    B47:
        CallIndirect(x8);

    B48:
        if (x19 != 0) goto B57;
        return;

    B50:
        UnresolvedCall();
        goto B56;

    B51:
        UnresolvedCall();
        goto B56;

    B52:
        UnresolvedCall();
        goto B56;

    B53:
        UnresolvedCall();
        goto B56;

    B54:
        UnresolvedCall();
        goto B56;

    B55:
        UnresolvedCall();

    B56:

    B57:
        UnresolvedCall();
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;

    B79:
        // cmp w1, #1
        if (ArmCondition.NE) goto B81;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B41;
        goto B48;

    B81:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void DestroyTutorialNavigateArrow()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B11:
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    public void DestroyTutorialNavigateIcon(MysekaiNavigateHeadUpDisplay icon)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B6:
        if (x19 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B11;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        TailCall(Sekai.Mysekai.MysekaiNavigateHeadUpDisplay.Dispose);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void FilterTutorialNavigateIconBy(MysekaiSiteType siteType)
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
        if (x0 == 0) goto B30;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B45:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B27;
        // cmp w8, w19
        Mysekai.MysekaiNavigateHeadUpDisplay.SetVisible(/* … */);
        goto B5;

    B13:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        if (x0 == 0) goto B30;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B17:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if ((w9 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B46:
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B28;
        // cmp w8, w19
        Mysekai.MysekaiNavigateHeadUpDisplay.SetVisible(/* … */);
        goto B17;

    B25:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B26:
        return;

    B27:
        UnresolvedCall();
        goto B29;

    B28:
        UnresolvedCall();

    B29:

    B30:
        UnresolvedCall();
        goto B36;
        goto B36;
        goto B40;
        goto B40;
        goto B36;
        goto B40;

    B36:
        // cmp w1, #1
        if (ArmCondition.NE) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B26;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        goto B44;

    B40:
        // cmp w1, #1
        if (ArmCondition.NE) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool GetEnableNavigateIcon(MysekaiUniqueID uid)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey);

    B4:
        UnresolvedCall();
    }

    public bool GetEnableTalkIcon(NPCAvatarPresenter npcAvatarPresenter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B7;
        if (x0 != 0) goto B10;
        goto B13;

    B7:
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B12;
        if (x0 == 0) goto B13;

    B10:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        _ = UnityEngine.GameObject.activeSelf;

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    public List<MysekaiPlayerHUD> GetPlayerHUDLayers()
    {
        return Result();
    }

    public UniTask HideAsync(float duration)
    {
        // Async MoveNext: 1520 bytes, 92 blocks, 35 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Async call: UnityEngine.CanvasGroup.set_blocksRaycasts x1
        // Async call: UnityEngine.CanvasGroup.set_interactable x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1532 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void HidePlayerInfo()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.MysekaiPlayerInfo.Close);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void HidePlayerInfo(string userId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B6:
        if (x8 == 0) goto B11;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B10;
        if (x0 == 0) goto B11;
        TailCall(Sekai.Mysekai.MysekaiPlayerInfo.Close);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void InvisibleAllNavigateIcon()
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
        if (x0 == 0) goto B30;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B43:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B27;
        Mysekai.MysekaiNavigateHeadUpDisplay.SetVisible(/* … */);
        goto B5;

    B13:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        if (x0 == 0) goto B30;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B17:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if ((w9 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B44:
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B28;
        Mysekai.MysekaiNavigateHeadUpDisplay.SetVisible(/* … */);
        goto B17;

    B25:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B26:
        return;

    B27:
        UnresolvedCall();
        goto B29;

    B28:
        UnresolvedCall();

    B29:

    B30:
        UnresolvedCall();
        goto B34;
        goto B38;
        goto B34;
        goto B38;

    B34:
        // cmp w1, #1
        if (ArmCondition.NE) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B26;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        goto B42;

    B38:
        // cmp w1, #1
        if (ArmCondition.NE) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void InvisibleNavigateIcon(MysekaiUniqueID uid)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.ScreenLayerMysekaiHUD.VisibleAllNavigateIcon(/* … */);
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B7;
        Mysekai.MysekaiNavigateHeadUpDisplay.SetVisible(/* … */);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void InvisibleTalkIcon(NPCAvatarPresenter npcAvatarPresente)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.ScreenLayerMysekaiHUD.VisibleAllNavigateIcon(/* … */);
        if (x19 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B12;
        Mysekai.MysekaiNavigateHeadUpDisplay.SetVisible(/* … */);

    B7:
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B11;
        if (x0 == 0) goto B12;
        Mysekai.MysekaiNavigateHeadUpDisplay.SetVisible(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    protected override void OnExited()
    {
        if (x0 == 0) goto B3;
        Mysekai.MysekaFixtureHeadUpDisplayController.Dispose(/* … */);
        if (x0 == 0) goto B3;
        Mysekai.MysekaObjectHeadUpDisplayController.Dispose(/* … */);
        TailCall(Sekai.ScreenLayer.OnExited);

    B3:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        TailCall(Sekai.Mysekai.EventDispatcher.Register);

    B7:
        UnresolvedCall();
    }

    private void OnReceiveHideTweetsEvent(MysekaiEventDataBase eventDataBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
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
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        goto B4;

    B17:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        goto B23;
        goto B23;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B18;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnReceiveShowTweetsEvent(MysekaiEventDataBase eventDataBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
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
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        goto B4;

    B17:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        goto B23;
        goto B23;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B18;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnReceiveTweetEvent(MysekaiEventDataBase dataBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B9;

    B5:
        return;

    B9:
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        Mysekai.ScreenLayerMysekaiHUD.ShowTweet(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B8:
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHUD.DeleteTweet);
    }

    private void OnUIScreenShotMode(MysekaiEventDataBase eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        // cmp w8, #2
        if (ArmCondition.NE) goto B10;
        if (x0 == 0) goto B13;
        UnityEngine.CanvasGroup.set_ignoreParentGroups(/* … */);
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.CanvasGroup.set_ignoreParentGroups);

    B10:
        if (x0 == 0) goto B13;
        UnityEngine.CanvasGroup.set_ignoreParentGroups(/* … */);
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.CanvasGroup.set_ignoreParentGroups);

    B13:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B7;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B13;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B13;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B7:
        UnresolvedCall();
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B13;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B13;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B13;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B13;
        Mysekai.EventDispatcher.Remove(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B13:
        UnresolvedCall();
    }

    public void RemoveMysekaiPlayerHUD(MysekaiPlayerHUD hud)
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

    public void RemoveObjectHeadUpDisplayIcon(ObjectAttentionHeadUpDisplay hud)
    {
        if (x1 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.MysekaObjectHeadUpDisplayController.RemoveObjectAttentionIcon);

    B3:
        UnresolvedCall();
    }

    public void RemoveTalkIcon(NPCAvatarPresenter npcAvatarPresenter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B16;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B15;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B13;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B10:
        if (x21 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);

    B13:
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public void SetEnableTalkIcon(NPCAvatarPresenter npcAvatarPresenter, bool enable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w21 == 0) goto B13;
        if (x19 == 0) goto B29;
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B19;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = Mysekai.NPCAvatarPresenter.CurrentSiteType;
        if (x20 == 0) goto B29;
        Mysekai.MysekaiNavigateHeadUpDisplay.SetSiteType(/* … */);
        if (x0 == 0) goto B29;
        Mysekai.MysekaiNavigateHeadUpDisplay.SetVisible(/* … */);
        Mysekai.NPCAvatarPresenter.GetViewTransform(/* … */);
        if (x20 == 0) goto B29;
        Mysekai.MysekaiNavigateHeadUpDisplay.SetFollowTarget(/* … */);

    B12:
        return;

    B13:
        if (x19 == 0) goto B29;
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B12;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B19:
        if (x0 == 0) goto B29;
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnityEngine.Object.Instantiate<object>(/* … */);
        Mysekai.NPCAvatarPresenter.GetViewTransform(/* … */);
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B29;
        _ = Mysekai.NPCAvatarPresenter.CurrentSiteType;
        if (x21 == 0) goto B29;
        Mysekai.MysekaiNavigateHeadUpDisplay.Initialize(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return;

    B29:
        UnresolvedCall();
    }

    public void SetEnableTutorialTalkIcon(NPCAvatarPresenter npcAvatarPresenter, bool enable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w21 == 0) goto B12;
        if (x19 == 0) goto B28;
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B18;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = Mysekai.NPCAvatarPresenter.CurrentSiteType;
        if (x20 == 0) goto B28;
        Mysekai.MysekaiNavigateHeadUpDisplay.SetSiteType(/* … */);
        if (x0 == 0) goto B28;
        Mysekai.MysekaiNavigateHeadUpDisplay.SetVisible(/* … */);

    B11:
        return;

    B12:
        if (x19 == 0) goto B28;
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B11;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B18:
        if (x0 == 0) goto B28;
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnityEngine.Object.Instantiate<object>(/* … */);
        Mysekai.NPCAvatarPresenter.GetViewTransform(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B28;
        _ = Mysekai.NPCAvatarPresenter.CurrentSiteType;
        if (x21 == 0) goto B28;
        Mysekai.MysekaiNavigateHeadUpDisplay.Initialize(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return;

    B28:
        UnresolvedCall();
    }

    private void SetSiblingTweetHUD()
    {
        // Generated implementations: 2, 1152 bytes total.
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
        if (x0 == 0) goto B34;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, #2
        if (ArmCondition.LT) goto B30;
        UnresolvedCall();
        CallConstructor<Mysekai.ScreenLayerMysekaiHUD.<>c__DisplayClass51_0>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        if (x20 == 0) goto B34;
        UnresolvedCall();
        if (w8 == 0) goto B9;
        if (x21 != 0) goto B13;
        goto B10;

    B9:
        UnresolvedCall();
        if (x21 != 0) goto B13;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if ((w9 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B45:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B46:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B32;
        UnityEngine.Transform.SetSiblingIndex(/* … */);
        goto B15;

    B29:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B30:
        return;

    B31:
        UnresolvedCall();
        goto B33;

    B32:
        UnresolvedCall();

    B33:

    B34:
        UnresolvedCall();
        goto B47;
        goto B47;
        goto B47;
        goto B47;
        goto B47;
        goto B47;

    B47:
        // cmp w1, #1
        if (ArmCondition.NE) goto B50;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B30;
        UnresolvedCall();

    B50:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public MysekaiPlayerHUD SetupPlayerName(MysekaiAudienceAvatarInfo info, PlayerAvatarView playerView)
    {
        // Generated implementations: 4, 964 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B22;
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

    B22:
        UnresolvedCall();
        CallConstructor<Mysekai.ScreenLayerMysekaiHUD.<>c__DisplayClass40_0>(/* … */);
        if (x21 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B21;
        _ = UnityEngine.GameObject.transform;
        if (x8 == 0) goto B21;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B23;
        goto B20;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B23:
        UnresolvedCall();
        CallConstructor<Mysekai.ScreenLayerMysekaiHUD.<>c__DisplayClass40_1>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        Mysekai.AvatarDataStore.FindPlayer(/* … */);
        if (x22 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B21;
        _ = Avatar.AvatarInfoBase.NickName;
        if (x8 == 0) goto B21;
        if (x9 == 0) goto B21;
        if (x10 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B21;
        Mysekai.MysekaiPlayerHUD.Setup(/* … */);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.MysekaiPlayerHUD.SetupBusy(/* … */);

    B20:
        return Result();

    B21:
        UnresolvedCall();
    }

    public UniTask ShowAsync(float duration)
    {
        // Async MoveNext: 1536 bytes, 95 blocks, 36 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Async call: UnityEngine.CanvasGroup.set_blocksRaycasts x1
        // Async call: UnityEngine.CanvasGroup.set_interactable x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1548 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void ShowChatBalloon(PlayerAvatarPresenter player, PlayerAvatarView playerView, string message)
    {
        // Generated implementations: 1, 164 bytes total.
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
        if (x21 == 0) goto B30;
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        if (x23 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B10;
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        if (x23 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B12;
        goto B14;

    B10:
        goto B14;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B12:
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        if (x24 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B14:
        if (w8 == 0) goto B19;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B20;

    B16:
        if (w8 == 0) goto B22;

    B17:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B23;
        goto B30;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B16;

    B20:
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        if (x24 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (w8 != 0) goto B17;

    B22:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B30;

    B23:
        ScreenManager.GetUICamera(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        if (x8 == 0) goto B30;
        if (x22 == 0) goto B30;
        if (x9 == 0) goto B30;
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        _ = Mysekai.PlayerAvatarPresenter.CurrentState;
        if (x23 == 0) goto B30;
        // cmp w0, #0x1c
        Mysekai.MysekaiChatBalloon.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B29:
        return;

    B30:
        UnresolvedCall();
    }

    public void ShowPlayerInfo(MysekaiAudienceAvatarInfo info, PlayerAvatarView player)
    {
        // Generated implementations: 1, 108 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<Mysekai.ScreenLayerMysekaiHUD.<>c__DisplayClass43_0>(/* … */);
        if (x21 == 0) goto B26;
        UnresolvedCall();
        if (w9 == 0) goto B34;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B17;

    B5:
        if (w8 == 0) goto B20;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B35;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B26;
        if (x0 == 0) goto B26;
        Mysekai.AvatarDataStore.FindPlayer(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B26;
        if (x9 == 0) goto B33;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B13;

    B33:
        UnresolvedCall();
        goto B36;

    B34:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B5;

    B17:
        if (x0 == 0) goto B26;
        _ = UnityEngine.GameObject.transform;
        if (x22 == 0) goto B26;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B35:
        return;

    B22:

    B36:
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B26;
        TailCall(Sekai.Mysekai.MysekaiPlayerInfo.Open);

    B26:
        UnresolvedCall();
    }

    public void ShowStamp(PlayerAvatarPresenter player, PlayerAvatarView playerView, int stampId)
    {
        // Generated implementations: 1, 164 bytes total.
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
        if (x21 == 0) goto B28;
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        if (x23 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B9;
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        if (x23 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B11;
        goto B13;

    B9:
        goto B13;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B11:
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        if (x24 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B13:
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B19;

    B15:
        if (w8 == 0) goto B21;

    B16:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B22;
        goto B28;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B15;

    B19:
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        if (x24 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (w8 != 0) goto B16;

    B21:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B28;

    B22:
        ScreenManager.GetUICamera(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        if (x8 == 0) goto B28;
        if (x22 == 0) goto B28;
        if (x9 == 0) goto B28;
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        _ = Mysekai.PlayerAvatarPresenter.CurrentState;
        if (x23 == 0) goto B28;
        // cmp w0, #0x1c
        Mysekai.MysekaiStamp.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return;

    B28:
        UnresolvedCall();
    }

    private bool ShowTweet(TweetHUDEvent eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x0 == 0) goto B12;
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B12;
        Mysekai.TweetHeadUpDisplay.Initialize(/* … */);
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.ScreenLayerMysekaiHUD.DeleteTweetIfNPCHiding(/* … */);
        Mysekai.ScreenLayerMysekaiHUD.SetSiblingTweetHUD(/* … */);
        if (x0 == 0) goto B11;

    B4:
        // cmp w20, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B11;
        Mysekai.MysekaiPlayerHUD.UpdateHud(/* … */);
        if (x0 != 0) goto B4;

    B11:
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B11;
        Mysekai.MysekaFixtureHeadUpDisplayController.Refresh(/* … */);
        if (x0 == 0) goto B11;
        Mysekai.MysekaObjectHeadUpDisplayController.Refresh(/* … */);
        return;
    }

    public void VisibleAllNavigateIcon()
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
        if (x0 == 0) goto B49;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B49;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B77;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B77:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B42;
        if (x20 == 0) goto B43;
        // cmp w8, w9
        Mysekai.MysekaiNavigateHeadUpDisplay.SetVisible(/* … */);
        goto B5;

    B14:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        if (x0 == 0) goto B49;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B49;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B18:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if ((w9 & (1UL << 0)) != 0) goto B78;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B78:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B44;
        if (x20 == 0) goto B45;
        // cmp w8, w9
        Mysekai.MysekaiNavigateHeadUpDisplay.SetVisible(/* … */);
        goto B18;

    B27:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B28:
        if (x0 == 0) goto B49;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B49;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B31:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        if ((w9 & (1UL << 0)) != 0) goto B79;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B36;
        goto B37;

    B79:
        if ((w9 & (1UL << 0)) != 0) goto B37;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B46;
        if (x19 == 0) goto B47;
        // cmp w8, w9
        Mysekai.MysekaiNavigateHeadUpDisplay.SetVisible(/* … */);
        goto B31;

    B40:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B41:
        return;

    B42:
        UnresolvedCall();
        goto B48;

    B43:
        UnresolvedCall();
        goto B48;

    B44:
        UnresolvedCall();
        goto B48;

    B45:
        UnresolvedCall();
        goto B48;

    B46:
        UnresolvedCall();
        goto B48;

    B47:
        UnresolvedCall();

    B48:

    B49:
        UnresolvedCall();
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B64;
        goto B68;
        goto B72;

    B64:
        // cmp w1, #1
        if (ArmCondition.NE) goto B67;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B41;
        UnresolvedCall();

    B67:
        UnresolvedCall();
        goto B76;

    B68:
        // cmp w1, #1
        if (ArmCondition.NE) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B28;
        goto B74;

    B71:
        UnresolvedCall();
        goto B76;

    B72:
        // cmp w1, #1
        if (ArmCondition.NE) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B15;

    B74:
        UnresolvedCall();

    B75:
        UnresolvedCall();

    B76:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void VisibleTutorialNavigation(bool isVisible)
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
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        UnresolvedCall();
    }

    public HarvestPlayerHeadUpDisplay get_HarvestPlayerHeadUpDisplay()
    {
        return Result();
    }

    public Action<long> get_OnUpdateBlockList()
    {
        return Result();
    }

    public void set_OnUpdateBlockList(Action<long> value)
    {
        TailCall(Unresolved);
    }

}
