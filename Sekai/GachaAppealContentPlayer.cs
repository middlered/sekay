// Sekai.GachaAppealContentPlayer
namespace Sekai;

class GachaAppealContentPlayer
{
    public GachaAppealContentPlayer()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void ClearAutoProgressSuspension()
    {
        TailCall(Unresolved);
    }

    public void Create(AssetBundleLoader assetLoader, GachaAssetMeta meta, MasterGacha master, CustomButton memorialButtonPrefab)
    {
        if ((w8 & (1UL << 0)) != 0) goto B38;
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

    B38:
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B36;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        if (x22 == 0) goto B36;
        UnresolvedCall();
        CallIndirect(x8);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B36;
        UnityEngine.Transform.Find(/* … */);
        if (w9 == 0) goto B41;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B11;
        goto B16;

    B41:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B16;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B36;
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B36;
        UnityEngine.Transform.Find(/* … */);
        CP.GameObjectUtility.Instantiate(/* … */);

    B16:
        if (x8 == 0) goto B36;
        if (x22 == 0) goto B54;
        goto B49;

    B23:
        UnresolvedCall();

    B24:
        if (x8 == 0) goto B36;

    B49:
        // cmp x26, x9
        if (ArmCondition.GE) goto B58;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;
        if (x8 == 0) goto B36;
        // cmp x26, x9
        if (ArmCondition.HS) goto B37;
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 == 0) goto B36;
        // cmp x26, x9
        if (ArmCondition.HS) goto B37;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B36;
        UnresolvedCall();
        GachaAppealContentPlayer.CreateMemorialButton(/* … */);
        ScreenGachaUniqueContainer.AttachMemorialButton(/* … */);
        if (x0 != 0) goto B23;
        goto B36;

    B54:

    B55:
        // cmp x21, x9
        if (ArmCondition.GE) goto B58;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B45;
        if (x8 != 0) goto B55;
        goto B36;

    B58:
        return;

    B45:
        if (x8 == 0) goto B36;
        // cmp w21, w8
        if (ArmCondition.HS) goto B37;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
    }

    private CustomButton CreateMemorialButton(ScreenGachaUniqueContainer content, CustomButton memorialButtonPrefab)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return Result();

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (x20 == 0) goto B12;
        _ = UnityEngine.Component.transform;
        TailCall(CP.GameObjectUtility.Instantiate<object>);

    B12:
        UnresolvedCall();
    }

    public void Destroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B22:
        UnresolvedCall();
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B21:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        ScreenGachaUniqueContainer.Destory(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        goto B17;
        goto B17;

    B17:
        // cmp w1, #1
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void OnFinishContent(ScreenGachaUniqueContainer content)
    {
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B36:
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        TailCall(Unresolved);

    B2:
        if (x0 == 0) goto B25;
        if (ArmCondition.LE) goto B8;
        // cmp w8, w10
        if (ArmCondition.GE) goto B40;
        if ((w8 & (1UL << 31)) == 0) goto B42;
        goto B41;

    B8:
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w0, w1
        if (ArmCondition.GE) goto B31;
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B25;
        ScreenGachaUniqueContainer.Reset(/* … */);
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B25;
        ScreenGachaUniqueContainer.Play(/* … */);

    B31:
        return;

    B40:

    B41:

    B42:
        if (x9 == 0) goto B43;
        CallIndirect(x8);
        if (x0 == 0) goto B25;

    B43:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;
        if (x21 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        ScreenGachaUniqueContainer.Reset(/* … */);
        ScreenGachaUniqueContainer.Play(/* … */);
        GachaAppealContentPlayer.SwitchContent(/* … */);
        return;

    B25:
        UnresolvedCall();
    }

    public void Play()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        GachaAppealContentPlayer.Prepare(/* … */);
        if (x0 == 0) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B6;
        ScreenGachaUniqueContainer.Play(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private void Prepare()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B39:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B26;
        ScreenGachaUniqueContainer.SetUp(/* … */);
        ScreenGachaUniqueContainer.set_Alpha(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B4;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        if (x0 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B29;
        ScreenGachaUniqueContainer.set_Alpha(/* … */);

    B21:
        if (x0 == 0) goto B42;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B42:
        if (x0 == 0) goto B43;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B43:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B45:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B53;
        if ((w9 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B50;
        goto B51;

    B49:
        if ((w9 & (1UL << 0)) != 0) goto B51;

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B55;
        ScreenGachaUniqueContainer.SetMemorialButtonInteractable(/* … */);
        goto B45;

    B53:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B54:
        return;

    B55:
        UnresolvedCall();
        goto B28;

    B26:
        UnresolvedCall();
        goto B28;

    B27:
        UnresolvedCall();

    B28:

    B29:
        UnresolvedCall();
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B59;
        goto B35;
        goto B59;
        goto B35;

    B35:
        // cmp w1, #1
        if (ArmCondition.NE) goto B58;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();

    B58:
        UnresolvedCall();
        goto B63;

    B59:
        // cmp w1, #1
        if (ArmCondition.NE) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B54;
        UnresolvedCall();

    B62:
        UnresolvedCall();

    B63:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ResumeAllContents()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        if (x19 == 0) goto B17;
        ScreenGachaUniqueContainer.ResumePresentation(/* … */);
        goto B4;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();
        goto B22;
        goto B22;
        goto B22;
        goto B22;
        goto B22;

    B22:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B16;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ResumeAutoProgress()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        GachaAppealContentPlayer.ResumeAllContents(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B10;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B7:
        if (x8 == 0) goto B10;
        // cmp w8, #2
        if (ArmCondition.LT) goto B10;
        TailCall(Sekai.GachaAppealContentPlayer.OnFinishContent);

    B10:
        return;
    }

    public void Skip(int progressVector = 1)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B5;
        ScreenGachaUniqueContainer.Skip(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public void Stop()
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B23:
        UnresolvedCall();
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B15;
        ScreenGachaUniqueContainer.Unload(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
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
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SuspendAllContents()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        if (x19 == 0) goto B17;
        ScreenGachaUniqueContainer.SuspendPresentation(/* … */);
        goto B4;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();
        goto B22;
        goto B22;
        goto B22;
        goto B22;
        goto B22;

    B22:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B16;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SuspendAutoProgress()
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        TailCall(Sekai.GachaAppealContentPlayer.SuspendAllContents);
    }

    public void SwitchContent(ScreenGachaUniqueContainer prev, ScreenGachaUniqueContainer next)
    {
        // Generated implementations: 5, 264 bytes total.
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
        if (x20 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B6;
        ScreenGachaUniqueContainer.SetMemorialButtonInteractable(/* … */);
        if (x0 == 0) goto B6;
        ScreenGachaUniqueContainer.SetMemorialButtonInteractable(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        DG.Tweening.DOTween.To(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOTween.To(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    public int get_ContentCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        return Result();

    B4:
        return Result();
    }

    public int get_ContentIndex()
    {
        return Result();
    }

    public GachaAppealContentPlayer.Status get_CurrentStatus()
    {
        return Result();
    }

    public MasterGacha get_MasterGacha()
    {
        return Result();
    }

    public GachaAssetMeta get_MetaData()
    {
        return Result();
    }

    public Action<int> get_OnChangeContant()
    {
        return Result();
    }

    public Action<int> get_OnRequestMemorialAnimation()
    {
        return Result();
    }

    public int get_ProgressVector()
    {
        return Result();
    }

    private void set_CurrentStatus(GachaAppealContentPlayer.Status value)
    {
        return;
    }

    private void set_MasterGacha(MasterGacha value)
    {
        TailCall(Unresolved);
    }

    private void set_MetaData(GachaAssetMeta value)
    {
        TailCall(Unresolved);
    }

    public void set_OnChangeContant(Action<int> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnRequestMemorialAnimation(Action<int> value)
    {
        TailCall(Unresolved);
    }

    private void set_ProgressVector(int value)
    {
        return;
    }

}
