// Sekai.WorldMapBalloon
namespace Sekai;

class WorldMapBalloon
{
    public WorldMapBalloon()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        TailCall(Sekai.WorldMapBalloon.Initialize);
    }

    public void ChangeTo(int[] characterIds, bool isNew)
    {
        // Generated implementations: 2, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        DG.Tweening.DOTween.To(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);
    }

    private UniTask<List<IUIPartsCharacterIconConfiguration>> CreateSubGameCharacterIconConfigurations(int[] areaCharacterIds)
    {
        // Async MoveNext: 1580 bytes, 72 blocks, 25 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.AssetBundleNames.GetUIPartsCharacterIconAssetBundleName x1
        // Async call: Sekai.AssetBundleUtility.LoadOrDownloadAsset_Old<object> x1
        // Async call: Sekai.Character2DModel..ctor x1
        // Async call: Sekai.Character2DModel.get_CharacterIconAssetBundleName x2
        // Async call: Sekai.UIPartsCharacterIconConfigurationFactory.Create x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.String.Concat x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1672 bytes total.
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
        return Result();
    }

    private void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        return;

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B10;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B10;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        UnresolvedCall();
    }

    private void OnFinishFadeOut()
    {
        // Generated implementations: 2, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        DG.Tweening.DOTween.To(/* … */);
        return;
    }

    public UniTask Setup(int[] areaCharacterIds, bool isNew)
    {
        // Async MoveNext: 3016 bytes, 181 blocks, 63 conditional branches.
        // Async call: CP.GameObjectUtility.Instantiate<object> x1
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.UIPartsCharacterIcon.Setup x1
        // Async call: Sekai.UIPartsCharacterIcon.set_IconSize x1
        // Async call: Sekai.WorldMapBalloon.CreateSubGameCharacterIconConfigurations x1
        // Async call: Sekai.WorldMapBalloon.Initialize x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x3
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x4
        // Async call: System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x2
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x2
        // Async call: System.String.Format x1
        // Async call: UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Component.get_transform x2
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.RectTransform.set_sizeDelta x3
        // Async call: UnityEngine.Transform.SetParent x2
        // Async call: UnityEngine.UI.Graphic.get_rectTransform x1
        // Generated implementations: 6, 3200 bytes total.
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

    public void SetupRealityCollaboWorldView()
    {
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.Transform.set_localPosition);

    B6:
        UnresolvedCall();
    }

}
