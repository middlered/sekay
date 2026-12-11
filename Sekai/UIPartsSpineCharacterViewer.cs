// Sekai.UIPartsSpineCharacterViewer
namespace Sekai;

class UIPartsSpineCharacterViewer
{
    public UIPartsSpineCharacterViewer()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        return;
    }

    public void ChangeMotion(int trackIndex, string motionName, bool isLoop, AnimationState.TrackEntryDelegate onComplete)
    {
        // cmp w8, #6
        if (ArmCondition.NE) goto B4;
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.SpineModel.ChangeAnimation);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void Destroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (x0 == 0) goto B9;
        UI.SpineRenderStudio.Destroy(/* … */);
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void Initialize()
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
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B7:
        if (w8 == 0) goto B24;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        goto B21;

    B13:
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B26;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B40;

    B15:
        if (x8 == 0) goto B34;
        if ((w8 & (1UL << 0)) == 0) goto B35;

    B17:
        if (w8 == 0) goto B36;

    B18:
        if ((w8 & (1UL << 0)) == 0) goto B37;

    B19:
        if (w8 == 0) goto B38;

    B20:

    B21:
        TailCall(CP.LogUtility.LogError);

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B26:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B15;

    B40:
        UnresolvedCall();
        CallConstructor<UIPartsSpineCharacterViewer.LoadElement>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B39;
        UI.SpineRenderStudio.Initialize(/* … */);
        if (x0 == 0) goto B39;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B39;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B39;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        return;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B35:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B37:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B38:
        UnresolvedCall();
        goto B20;

    B39:
        UnresolvedCall();
    }

    private void OnFinishDownload(AssetManager.BundleElement element)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B14;
        // cmp w8, #8
        if (ArmCondition.NE) goto B7;
        if (x9 == 0) goto B14;
        // cmp w8, w9
        if (ArmCondition.GE) goto B9;
        return;

    B7:
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B9:
        if (x1 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.UIPartsSpineCharacterViewer.StartDownload);

    B11:
        if (x8 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B14;
        TailCall(Sekai.UI.SpineRenderStudio.LoadModel);

    B14:
        UnresolvedCall();
    }

    private void OnLoadModelFinished(bool isSucccess)
    {
        // Generated implementations: 2, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x1 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.UIPartsSpineCharacterViewer.StartDownload);

    B4:
        if (x0 == 0) goto B8;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        DG.Tweening.DOTween.To(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public void OnPointerClick()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if (w8 == 0) goto B6;
        TailCall(UnityEngine.Object.op_Inequality);

    B5:
        return;

    B6:
        UnresolvedCall();
        TailCall(UnityEngine.Object.op_Inequality);
    }

    public void Setup(int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B19;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterCharacter2D(/* … */);
        if (x0 == 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x22 == 0) goto B19;
        MasterDataManager.GetMasterCostume2d(/* … */);
        if (x0 != 0) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x22 == 0) goto B19;
        MasterDataManager.GetMasterCostume2d(/* … */);
        if (x0 == 0) goto B19;

    B20:
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        AssetBundleNames.GetAreaSDName(/* … */);
        goto B18;

    B17:

    B18:
        TailCall(Sekai.UIPartsSpineCharacterViewer.Setup);

    B19:
        UnresolvedCall();
    }

    public void Setup(int characterId, string costumeBundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w9, #2
        if (ArmCondition.LO) goto B6;
        // cmp w8, #2
        // ccmp w8, #4, #4, ne
        if (ArmCondition.NE) goto B8;
        UnresolvedCall();
        CallConstructor<UIPartsSpineCharacterViewer.LoadElement>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B9;
        TailCall(Unresolved);

    B6:
        if (x0 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.UIPartsSpineCharacterViewer.StartDownload);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void Setup(string abName)
    {
        TailCall(Sekai.UIPartsSpineCharacterViewer.Setup);
    }

    private void StartDownload()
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
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B25:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B16;
        AssetManager.DownloadAssetBundle(/* … */);
        goto B6;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        goto B26;
        goto B26;
        goto B26;
        goto B26;

    B26:
        // cmp w1, #1
        if (ArmCondition.NE) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B15;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public UIPartsSpineCharacterViewer.Status get_CurrentStatus()
    {
        return Result();
    }

    public bool get_EnableTap()
    {
        return Result();
    }

    public SpineModelCharacter get_Model()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_ModelFlip()
    {
        // cmp w8, #6
        if (ArmCondition.NE) goto B4;
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.SpineModel.get_FlipX);

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    public ExposedList<Animation> get_Motions()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B6:
        if (x8 == 0) goto B17;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        goto B16;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B11:
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        return Result();

    B16:
        UnresolvedCall();
        CallConstructor<Spine.ExposedList<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B17:
        UnresolvedCall();
    }

    public void set_EnableTap(bool value)
    {
        return;
    }

    public void set_ModelFlip(bool value)
    {
        // cmp w8, #6
        if (ArmCondition.NE) goto B4;
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.SpineModel.set_FlipX);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

}
