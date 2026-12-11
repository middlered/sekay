// Sekai.UIUtility
namespace Sekai;

class UIUtility
{
    static UIUtility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public UIUtility()
    {
        TailCall(System.Object..ctor);
    }

    public static Tweener BlinkImage(Graphic image, float interval, int count, float delay, Action onFinished)
    {
        // Generated implementations: 3, 92 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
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

    B10:
        UnresolvedCall();
        CallConstructor<UIUtility.<>c__DisplayClass25_0>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetLoops<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    public static void ClearDisableUnLockType()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 == 0) goto B6;

    B3:
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void DestroyLiveTransition()
    {
        _ = LiveTransitioner.Exists;
        if (w0 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B6;
        TailCall(Sekai.LiveTransitioner.Destroy);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private static void DestroyMysekaiBlackTransition()
    {
        _ = Mysekai.MysekaiBlackTransitioner.Exists;
        if (w0 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.MysekaiBlackTransitioner.DestroyInstance);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private static void DestroyMysekaiTransition()
    {
        _ = Mysekai.MysekaiTransitioner.Exists;
        if (w0 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.MysekaiTransitioner.DestroyInstance);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private static void DrawWireCircle(Vector3 center, float radius, int vertexCount = 60)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // tst w19, #1
        if ((w19 & (1UL << 31)) != 0) goto B9;
        goto B11;

    B4:
        // cmp w21, w19
        if (ArmCondition.GT) goto B9;

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if (w21 == 0) goto B4;
        UnityEngine.Gizmos.DrawLine(/* … */);
        goto B4;

    B9:
        return;
    }

    public static void ExecuteTopicAPI(MasterTopic topic)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<PutTopicAPI>(/* … */);
        _ = APIExecutor.Instance;
        if (x0 == 0) goto B5;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public static Tweener FadeAlpha(Graphic image, float target, float duration, float delay, Action onFinished)
    {
        // Generated implementations: 3, 92 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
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

    B10:
        UnresolvedCall();
        CallConstructor<UIUtility.<>c__DisplayClass26_0>(/* … */);
        if (x19 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    public static Canvas GetBelongedCanvas(Transform transform)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x19 == 0) goto B12;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        goto B15;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B15:
        _ = UnityEngine.Transform.parent;
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UIUtility.GetBelongedCanvas(/* … */);
        return Result();

    B12:
        UnresolvedCall();
    }

    public static Canvas GetBelongedCanvas(UIBehaviour ui)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Transform.parent;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UIUtility.GetBelongedCanvas(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    public static Vector2 GetHoldedAspectScaleSize(Vector2 scaleTargetSize, Vector2 fittingSize, bool toSmaller = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B29;
        if ((w8 & (1UL << 0)) == 0) goto B7;
        goto B8;

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        // fcmp s1, s0
        if (ArmCondition.LE) goto B32;
        // fcmp s2, s14
        if (ArmCondition.GT) goto B17;

    B12:
        if ((w19 & (1UL << 0)) != 0) goto B19;
        goto B19;

    B32:
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        // fcmp s2, s14
        if (ArmCondition.LE) goto B12;

    B17:
        if ((w19 & (1UL << 0)) != 0) goto B19;

    B19:
        return Result();
    }

    public static Sprite GetSharedSprite(SpriteAtlas atlas, string spriteName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B6;
        goto B48;

    B4:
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 == 0) goto B48;

    B6:
        _ = UnityEngine.Object.name;
        if (x21 == 0) goto B48;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B25;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = UnityEngine.Object.name;
        if (x21 == 0) goto B48;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B48;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B25;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = UnityEngine.Object.name;
        if (x21 == 0) goto B48;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B48;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w9 == 0) goto B51;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        _ = UnityEngine.Object.name;
        if (x21 == 0) goto B48;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B48;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B47;

    B51:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B19;

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        _ = UnityEngine.Object.name;
        if (x21 == 0) goto B48;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B33;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        _ = UnityEngine.Object.name;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B48;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B33:
        UnityEngine.U2D.SpriteAtlas.GetSprite(/* … */);
        if (w8 == 0) goto B36;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B37;
        goto B47;

    B36:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B47;

    B37:
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        _ = UnityEngine.Object.name;
        if (x22 == 0) goto B48;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B48;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B47;
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        _ = UnityEngine.Object.name;
        if (x22 == 0) goto B48;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B48;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B47:
        return Result();

    B48:
        UnresolvedCall();
    }

    public static void GizmosDrawCircle(Vector3 worldCenterPosition, float radius, Canvas canvas)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Transform.localToWorldMatrix;
        UnityEngine.Gizmos.set_matrix(/* … */);
        UnityEngine.Transform.InverseTransformPoint(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UIUtility.DrawWireCircle(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public static LiveTransitioner PlayLiveTransition(LiveTransitioner.TransitionType type, Action onFinished, string seName = "SE_AREA_TRANSITION_SEKAI", bool showsLoading = false, float timeout = 0, float delay = 1, float duration = 1)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = LiveTransitioner.Exists;
        if (w0 != 0) goto B13;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = LiveTransitioner.Exists;
        if (w0 == 0) goto B10;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B12;
        LiveTransitioner.Destroy(/* … */);

    B10:
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B12;
        LiveTransitioner.Play(/* … */);
        return Result();

    B12:
        UnresolvedCall();
    }

    public static void PlayMysekaiBlackTransition(Action onFinished, string seName = "SE_AREA_TRANSITION_SEKAI")
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = Mysekai.MysekaiBlackTransitioner.Exists;
        if (w0 != 0) goto B13;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = Mysekai.MysekaiBlackTransitioner.Exists;
        if (w0 == 0) goto B10;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B12;
        Mysekai.MysekaiBlackTransitioner.DestroyInstance(/* … */);

    B10:
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B12;
        TailCall(Sekai.Mysekai.MysekaiBlackTransitioner.Play);

    B12:
        UnresolvedCall();
    }

    public static ColorFader PlayMysekaiTransition(Action onFinished, float fadeOutDelayTime = 15, string seName = "SE_AREA_TRANSITION_SEKAI")
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = Mysekai.MysekaiTransitioner.Exists;
        if (w0 != 0) goto B13;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = Mysekai.MysekaiTransitioner.Exists;
        if (w0 == 0) goto B10;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B12;
        Mysekai.MysekaiTransitioner.DestroyInstance(/* … */);

    B10:
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B12;
        TailCall(Sekai.Mysekai.MysekaiTransitioner.Play);

    B12:
        UnresolvedCall();
    }

    public static void SetDisableUnLockType(DisableUnLockType type)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 == 0) goto B6;

    B3:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void SetDisableUnLockTypeList(List<DisableUnLockType> types)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B4;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach);

    B4:
        UnresolvedCall();
    }

    public static AdditionalDownloadConfirmDialog ShowAllMVDownloadConfirmDialog(long dlSize, string messageKey, Action onOK, Action onCancel, DisplayLayerType layer = (DisplayLayerType)4)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;

    B6:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        System.Math.Round(/* … */);
        System.Double.ToString(/* … */);
        if (x21 == 0) goto B10;
        AdditionalDownloadConfirmDialog.Setup(/* … */);
        return Result();

    B10:
        UnresolvedCall();
    }

    private static void ShowCommonRewardHorizonDialog(string rewardBodyText, DialogBase.OpenSE se, ChainDialogPlayer chainDialogPlayer, List<UserResource> commonResources, bool isForceShowInnerText)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x23 == 0) goto B10;
        ChainDialogPlayer.ChainSubWindowDialog<object>(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B5:
        if (x22 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x23 == 0) goto B10;
        TailCall(Sekai.CommonRewardSubWindowDialog.Setup);

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private static void ShowCommonRewardVerticalDialog(string rewardTitleKey, DialogBase.OpenSE se, ChainDialogPlayer chainDialogPlayer, List<UserResource> commonResources)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B9;
        ChainDialogPlayer.Chain1ButtonDialog<object>(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B5:
        if (x21 == 0) goto B9;
        TailCall(Sekai.CommonRewardVerticalListDialog.Setup);

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public static AdditionalDownloadConfirmDialog ShowDownloadConfirmDialog(long dlSize, string messageKey, Action onOK, Action onCancel, DisplayLayerType layer = (DisplayLayerType)4)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;

    B6:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        System.Math.Round(/* … */);
        System.Double.ToString(/* … */);
        if (x21 == 0) goto B10;
        AdditionalDownloadConfirmDialog.Setup(/* … */);
        return Result();

    B10:
        UnresolvedCall();
    }

    public static void ShowDownloadErrorDialog(AssetBundleManager.DownloadInfo downloadInfo, Action onCancel)
    {
        // Generated implementations: 3, 208 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B39;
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

    B39:
        UnresolvedCall();
        CallConstructor<UIUtility.<>c__DisplayClass35_0>(/* … */);
        if (x21 == 0) goto B30;
        UnresolvedCall();
        if (x8 == 0) goto B30;
        // cmp w9, #4
        if (ArmCondition.EQ) goto B35;
        // cmp w9, #3
        if (ArmCondition.NE) goto B36;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x23 != 0) goto B23;
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        goto B22;

    B35:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x23 != 0) goto B23;
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);

    B22:
        UnresolvedCall();

    B23:
        if (x19 == 0) goto B30;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        goto B29;

    B36:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B30;
        ScreenManager.Show2ButtonDialog<object>(/* … */);

    B29:
        return;

    B30:
        UnresolvedCall();
    }

    public static void ShowMysekaiGetResourceSubWindowDialog(ChainDialogPlayer chainDialogPlayer, List<UserResource> resources, string messageBodyKey)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B16;

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B40:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        ChainDialogPlayer.ChainSubWindowDialog<object>(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x22 == 0) goto B19;
        Mysekai.MysekaiGetResourceSubWindowDialog.Setup(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        goto B5;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B21;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();
        goto B26;

    B20:
        UnresolvedCall();

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();

    B26:
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;

    B36:
        // cmp w1, #1
        if (ArmCondition.NE) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B18;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void ShowNewReleaseConditionDialog(Action onFinished)
    {
        // Generated implementations: 1, 36 bytes total.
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
        if (x0 == 0) goto B163;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B118;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B115;
        goto B7;

    B6:
        // cmp x28, x8
        if (ArmCondition.GE) goto B115;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B163;
        MasterDataManager.GetMasterChallengeLiveCharacterMap(/* … */);
        if (x0 == 0) goto B163;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B163;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x24 == 0) goto B70;

    B11:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B67;
        if ((w9 & (1UL << 0)) != 0) goto B211;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B211:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B89;
        // cmp w8, w9
        if (ArmCondition.NE) goto B26;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B80;
        UserDataManager.GetReleaseCondition(/* … */);
        if (x0 != 0) goto B23;
        if (x0 == 0) goto B82;
        UnresolvedCall();

    B23:
        if (x23 == 0) goto B81;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B26:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B77;
        MasterDataManager.GetMasterChallengeLiveDecks(/* … */);
        if (x0 == 0) goto B78;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B40;

    B29:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B49;
        if ((w9 & (1UL << 0)) != 0) goto B212;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B34;
        goto B35;

    B212:
        if ((w9 & (1UL << 0)) != 0) goto B35;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        if (x1 == 0) goto B54;
        // cmp w8, w9
        if (ArmCondition.NE) goto B29;
        UnresolvedCall();
        if (x23 == 0) goto B55;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B29;

    B40:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 == 0) goto B49;
        if ((w9 & (1UL << 0)) != 0) goto B213;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B45;
        goto B46;

    B213:
        if ((w9 & (1UL << 0)) != 0) goto B46;

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B54;
        // cmp w8, w9
        if (ArmCondition.NE) goto B40;
        UnresolvedCall();
        goto B177;

    B49:

    B50:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B79;
        // cmp w25, #5
        if (ArmCondition.EQ) goto B11;
        if (w25 == 0) goto B11;
        goto B68;

    B54:
        UnresolvedCall();
        goto B177;

    B55:
        UnresolvedCall();
        goto B177;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;

    B65:
        // cmp w1, #1
        if (ArmCondition.NE) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        goto B50;

    B67:

    B68:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x24 == 0) goto B72;
        goto B114;

    B70:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B83;
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x24 != 0) goto B114;

    B72:
        // cmp w25, #0xb
        if (ArmCondition.EQ) goto B6;
        if (w25 == 0) goto B6;
        goto B159;

    B75:

    B76:
        UnresolvedCall();
        goto B112;

    B77:
        UnresolvedCall();
        goto B177;

    B78:
        UnresolvedCall();
        goto B177;

    B79:
        UnresolvedCall();
        goto B177;

    B80:
        UnresolvedCall();
        goto B177;

    B81:
        UnresolvedCall();
        goto B177;

    B82:
        UnresolvedCall();
        goto B177;

    B83:
        if ((w9 & (1UL << 0)) != 0) goto B85;
        UnresolvedCall();
        goto B86;

    B85:

    B86:
        if ((w9 & (1UL << 0)) != 0) goto B88;
        UnresolvedCall();

    B88:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B90;

    B89:
        UnresolvedCall();
        goto B177;

    B90:
        UnresolvedCall();
        goto B177;
        goto B76;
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
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;

    B112:
        // cmp w1, #1
        if (ArmCondition.NE) goto B178;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x24 == 0) goto B72;

    B114:
        UnresolvedCall();

    B115:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B163;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x22 == 0) goto B163;
        UnresolvedCall();

    B118:
        if (w8 != 0) goto B120;
        UnresolvedCall();

    B120:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B163;
        ScreenManager.CreateChainDialogPlayer(/* … */);
        if (x23 == 0) goto B163;
        // cmp w8, #1
        if (ArmCondition.LT) goto B137;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x22 == 0) goto B160;

    B125:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B134;
        if ((w9 & (1UL << 0)) != 0) goto B214;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B130;
        goto B131;

    B214:
        if ((w9 & (1UL << 0)) != 0) goto B131;

    B130:
        UnresolvedCall();

    B131:
        UnresolvedCall();
        UnresolvedCall();
        ChainDialogPlayer.ChainSubWindowDialog<object>(/* … */);
        if (x21 == 0) goto B166;
        if (x0 == 0) goto B167;
        ChallengeLiveUnlockSubWindowDialog.Setup(/* … */);
        goto B125;

    B134:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B162;

    B135:
        // cmp w19, #0xc
        if (ArmCondition.EQ) goto B137;
        if (w19 != 0) goto B159;

    B137:
        if (x20 == 0) goto B163;
        // cmp w8, #1
        if (ArmCondition.LT) goto B157;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B140:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B154;
        UnresolvedCall();
        CallConstructor<UIUtility.<>c__DisplayClass23_0>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B216;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B145;
        goto B146;

    B216:
        if ((w9 & (1UL << 0)) != 0) goto B146;

    B145:
        UnresolvedCall();

    B146:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B164;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B165;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Exists(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B140;
        if (x22 == 0) goto B168;
        ChainDialogPlayer.ChainSubWindowDialog<object>(/* … */);
        if (x8 == 0) goto B169;
        if (x0 == 0) goto B170;
        ChallengeLiveUnlockSubWindowDialog.Setup(/* … */);
        if (x8 == 0) goto B171;
        UnresolvedCall();
        goto B140;

    B154:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B207;

    B155:
        // cmp w19, #0xf
        if (ArmCondition.EQ) goto B157;
        if (w19 != 0) goto B159;

    B157:
        if (x22 == 0) goto B163;
        ChainDialogPlayer.Play(/* … */);

    B159:
        return;

    B160:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B172;
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B135;

    B162:
        UnresolvedCall();

    B163:
        UnresolvedCall();

    B164:
        UnresolvedCall();
        goto B177;

    B165:
        UnresolvedCall();
        goto B177;

    B166:
        UnresolvedCall();
        goto B177;

    B167:
        UnresolvedCall();
        goto B177;

    B168:
        UnresolvedCall();
        goto B177;

    B169:
        UnresolvedCall();
        goto B177;

    B170:
        UnresolvedCall();
        goto B177;

    B171:
        UnresolvedCall();
        goto B177;

    B172:
        if ((w8 & (1UL << 0)) != 0) goto B174;
        UnresolvedCall();

    B174:
        if ((w8 & (1UL << 0)) != 0) goto B176;
        UnresolvedCall();

    B176:
        UnresolvedCall();
        UnresolvedCall();

    B177:
        UnresolvedCall();

    B178:
        UnresolvedCall();

    B179:
        UnresolvedCall();
        goto B198;
        goto B198;
        goto B198;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B198;
        goto B198;
        goto B198;
        goto B198;
        goto B198;
        goto B205;
        goto B205;
        goto B205;
        goto B205;

    B198:
        // cmp w1, #1
        if (ArmCondition.NE) goto B202;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B135;
        goto B162;

    B202:
        UnresolvedCall();
        goto B179;
        goto B205;
        goto B205;

    B205:
        // cmp w1, #1
        if (ArmCondition.NE) goto B208;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B155;

    B207:
        UnresolvedCall();

    B208:
        UnresolvedCall();
        goto B179;
        UnresolvedCall();
    }

    public static ChainDialogPlayer ShowRewardDialog(UserResource[] userResources, MasterTopic[] unlockTopics, Action onFinished, int[] pairCharacterIds, DialogBase.OpenSE se = (DialogBase.OpenSE)1, bool isForceShowInnerText = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UIUtility.ShowRewardDialog(/* … */);
        return Result();
    }

    public static ChainDialogPlayer ShowRewardDialog(UserResource[] userResources, string rewardTitleKey, string rewardBodyText, MasterTopic[] unlockTopics, Action onFinished, int[] pairCharacterIds, DialogBase.OpenSE se = (DialogBase.OpenSE)1, ChainDialogPlayer chainDialogPlayer, bool shouldPlayDialog = true, bool isForceShowInnerText = false, GachaExtraResourceDisplayType displayType = (GachaExtraResourceDisplayType)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B1310;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B1310:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w20, #1
        if (ArmCondition.NE) goto B1311;
        if (w8 == 0) goto B1153;
        if (x19 != 0) goto B11;
        goto B8;

    B1153:
        UnresolvedCall();
        if (x19 != 0) goto B11;

    B8:
        if (w9 != 0) goto B1155;
        UnresolvedCall();

    B1155:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);

    B1311:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B1338;
        // cmp w8, #1
        if (ArmCondition.LT) goto B1338;
        goto B1314;

    B15:
        if (w8 == 0) goto B82;

    B16:
        CP.LogUtility.LogError(/* … */);

    B1313:
        // cmp w24, w8
        if (ArmCondition.GE) goto B1338;

    B1314:
        if (x25 == 0) goto B602;
        <PrivateImplementationDetails>.ComputeStringHash(/* … */);
        // cmp w0, w26
        if (ArmCondition.HS) goto B26;
        // cmp w0, w8
        if (ArmCondition.HS) goto B32;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B1325;
        // cmp w0, w8
        if (ArmCondition.NE) goto B1327;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B1327;
        if (x0 == 0) goto B675;
        UnresolvedCall();
        goto B1313;

    B26:
        // cmp w0, w8
        if (ArmCondition.HI) goto B42;
        if (ArmCondition.EQ) goto B48;
        // cmp w0, w8
        if (ArmCondition.NE) goto B1327;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B1327;
        if (x20 == 0) goto B671;
        UnresolvedCall();
        goto B1313;

    B32:
        // cmp w0, w8
        if (ArmCondition.EQ) goto B51;
        // cmp w0, w8
        if (ArmCondition.NE) goto B1327;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B1327;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B674;
        MasterDataManager.GetMasterCostume3D(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B673;
        if (x0 == 0) goto B672;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        UnresolvedCall();
        CallConstructor<UIUtility.<>c__DisplayClass18_0>(/* … */);
        if (w8 == 0) goto B60;
        // cmp w8, #1
        if (ArmCondition.NE) goto B1333;
        if (x0 == 0) goto B704;
        UnresolvedCall();
        goto B1313;

    B42:
        // cmp w0, w8
        if (ArmCondition.EQ) goto B52;
        // cmp w0, w8
        if (ArmCondition.NE) goto B1327;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B1327;
        if (x0 == 0) goto B669;
        UnresolvedCall();
        goto B1313;

    B1325:
        System.String.op_Equality(/* … */);
        goto B49;

    B48:
        System.String.op_Equality(/* … */);

    B49:
        if ((w0 & (1UL << 0)) != 0) goto B1313;
        goto B1327;

    B51:
        System.String.op_Equality(/* … */);
        goto B1327;

    B52:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B1327;
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiItemModel>(/* … */);
        if (x19 == 0) goto B670;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B61;
        // cmp w8, #2
        if (ArmCondition.NE) goto B1331;
        if (x0 == 0) goto B702;
        UnresolvedCall();
        goto B1313;

    B1327:
        if (x27 == 0) goto B613;
        UnresolvedCall();
        goto B1313;

    B60:
        // cmp w8, #3
        if (ArmCondition.NE) goto B1334;
        if (x20 == 0) goto B710;
        UnresolvedCall();
        goto B1313;

    B61:
        if (x0 == 0) goto B703;
        UnresolvedCall();
        goto B1313;

    B1331:
        if (x27 == 0) goto B701;
        UnresolvedCall();
        goto B1313;

    B1333:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B76;
        if ((w8 & (1UL << 0)) == 0) goto B77;
        goto B78;

    B1334:
        if (x27 == 0) goto B709;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B708;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B1313;
        if (x0 == 0) goto B719;
        UnresolvedCall();
        if (x0 == 0) goto B718;
        UnresolvedCall();
        goto B1313;

    B76:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B78;

    B77:
        UnresolvedCall();

    B78:
        if (w8 != 0) goto B80;
        UnresolvedCall();

    B80:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        goto B15;

    B82:
        UnresolvedCall();
        goto B16;

    B1338:
        if (x26 == 0) goto B1386;
        // cmp w8, #1
        if (ArmCondition.LT) goto B1386;
        goto B1340;

    B86:
        if (w8 == 0) goto B1372;

    B87:
        CP.LogUtility.LogError(/* … */);

    B88:
        // cmp w27, w8
        if (ArmCondition.GE) goto B1386;

    B1340:
        UnresolvedCall();
        CallConstructor<UIUtility.<>c__DisplayClass18_1>(/* … */);
        if (x22 == 0) goto B603;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B95;
        if (w8 != 0) goto B1184;
        UnresolvedCall();

    B1184:
        if (w8 == 0) goto B1344;
        if (x23 != 0) goto B133;
        goto B107;

    B95:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B100;
        if (w8 != 0) goto B1187;
        UnresolvedCall();

    B1187:
        if (w8 == 0) goto B1347;
        if (x23 != 0) goto B1209;
        goto B1206;

    B100:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B136;
        if (w8 != 0) goto B1190;
        UnresolvedCall();

    B1190:
        if (w8 == 0) goto B1349;
        if (x23 != 0) goto B146;
        goto B143;

    B1344:
        UnresolvedCall();
        if (x23 != 0) goto B133;

    B107:
        if (w9 != 0) goto B1193;
        UnresolvedCall();

    B1193:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B133:
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B88;
        if (x0 == 0) goto B632;
        UnresolvedCall();
        goto B88;

    B136:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B1212;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B665;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        if (x0 == 0) goto B149;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B678;
        MasterDataManager.GetMasterEventStoryEpisode(/* … */);
        if (x0 == 0) goto B152;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B689;
        MasterDataManager.GetMasterEventStory(/* … */);
        if (x0 == 0) goto B1363;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B700;
        MasterDataManager.GetMasterEvent(/* … */);
        if (x24 == 0) goto B1464;
        UnresolvedCall();
        if (x8 == 0) goto B181;
        _ = MasterReleaseCondition.ReleaseConditionType;
        // cmp w0, #0x15
        if (ArmCondition.NE) goto B201;
        UnresolvedCall();
        CallConstructor<UIUtility.<>c__DisplayClass18_2>(/* … */);
        if (x23 == 0) goto B713;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B1232;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B239;
        goto B1233;

    B1347:
        UnresolvedCall();
        if (x23 != 0) goto B1209;

    B1206:
        if (w9 != 0) goto B1208;
        UnresolvedCall();

    B1208:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B1209:
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B88;
        if (x0 == 0) goto B652;
        UnresolvedCall();
        goto B88;

    B1212:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B1350;
        if (w8 != 0) goto B1215;
        UnresolvedCall();

    B1215:
        if (w8 == 0) goto B1356;
        if (x23 != 0) goto B1360;
        goto B1357;

    B1349:
        UnresolvedCall();
        if (x23 != 0) goto B146;

    B143:
        if (w9 != 0) goto B1218;
        UnresolvedCall();

    B1218:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B146:
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B88;
        if (x0 == 0) goto B664;
        UnresolvedCall();
        goto B88;

    B1350:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B88;
        if (w8 != 0) goto B1353;
        UnresolvedCall();

    B1353:
        if (w8 == 0) goto B1373;
        if (x23 != 0) goto B160;
        goto B157;

    B149:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B1366;
        if ((w8 & (1UL << 0)) == 0) goto B1367;
        goto B1368;

    B152:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B192;
        if ((w8 & (1UL << 0)) == 0) goto B193;
        goto B194;

    B1356:
        UnresolvedCall();
        if (x23 != 0) goto B1360;

    B1357:
        if (w9 != 0) goto B1359;
        UnresolvedCall();

    B1359:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B1360:
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B88;
        WorldBloomPairUtility.TryResolveUnlockPairStory(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B88;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B711;
        UnresolvedCall();
        goto B88;

    B1363:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B223;
        if ((w8 & (1UL << 0)) == 0) goto B224;
        goto B225;

    B1366:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B1368;

    B1367:
        UnresolvedCall();

    B1368:
        if (w8 != 0) goto B1370;
        UnresolvedCall();

    B1370:
        if ((w8 & (1UL << 0)) != 0) goto B86;
        UnresolvedCall();
        goto B86;

    B1372:
        UnresolvedCall();
        goto B87;

    B1373:
        UnresolvedCall();
        if (x23 != 0) goto B160;

    B157:
        if (w9 != 0) goto B1221;
        UnresolvedCall();

    B1221:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B160:
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B88;
        ReleaseConditionUtility.GetMasterInGameCutInCharacter(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B88;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B721;
        if (x0 == 0) goto B720;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x0 == 0) goto B722;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B88;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B727;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x0 == 0) goto B728;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B88;
        if (x0 == 0) goto B730;
        UnresolvedCall();
        goto B88;

    B181:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 != 0) goto B183;
        UnresolvedCall();

    B183:
        if ((w8 & (1UL << 0)) != 0) goto B185;
        UnresolvedCall();

    B185:
        if (w8 != 0) goto B187;
        UnresolvedCall();

    B187:
        if ((w8 & (1UL << 0)) != 0) goto B189;
        UnresolvedCall();

    B189:
        if (w8 != 0) goto B191;
        UnresolvedCall();

    B191:
        CP.LogUtility.LogError(/* … */);
        goto B88;

    B192:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B194;

    B193:
        UnresolvedCall();

    B194:
        if (w8 != 0) goto B196;
        UnresolvedCall();

    B196:
        if ((w8 & (1UL << 0)) != 0) goto B198;
        UnresolvedCall();

    B198:
        if (w8 != 0) goto B200;
        UnresolvedCall();

    B200:
        CP.LogUtility.LogError(/* … */);
        goto B88;

    B201:
        _ = MasterReleaseCondition.ReleaseConditionType;
        // cmp w0, #0x17
        if (ArmCondition.NE) goto B232;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B723;
        MasterDataManager.GetMasterWorldBloomAll(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B1375;
        UnresolvedCall();

    B1375:
        if (x24 != 0) goto B1227;
        if (w9 != 0) goto B1226;
        UnresolvedCall();

    B1226:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B1227:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B724;
        if (x9 == 0) goto B725;
        if (w8 != 0) goto B1229;
        UnresolvedCall();

    B1229:
        TimeUtility.IsWithinCurrentTime(/* … */);
        goto B1231;

    B223:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B225;

    B224:
        UnresolvedCall();

    B225:
        if (w8 != 0) goto B227;
        UnresolvedCall();

    B227:
        if ((w8 & (1UL << 0)) != 0) goto B229;
        UnresolvedCall();

    B229:
        if (w8 != 0) goto B231;
        UnresolvedCall();

    B231:
        CP.LogUtility.LogError(/* … */);
        goto B88;

    B232:
        _ = MasterReleaseCondition.ReleaseConditionType;
        // cmp w0, #0x16
        if (ArmCondition.NE) goto B262;
        if (x8 == 0) goto B729;
        if (w8 != 0) goto B1230;
        UnresolvedCall();

    B1230:
        TimeUtility.IsWithinCurrentTime(/* … */);

    B1231:
        if ((w0 & (1UL << 0)) == 0) goto B88;
        goto B262;

    B1232:
        if ((w9 & (1UL << 0)) != 0) goto B1233;

    B239:
        UnresolvedCall();

    B1233:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B716;
        MasterDataManager.GetMasterWorldBloomAll(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B714;
        if (x8 == 0) goto B717;
        if (x9 == 0) goto B715;
        if (w8 != 0) goto B246;
        UnresolvedCall();

    B246:
        if ((w8 & (1UL << 0)) != 0) goto B1380;
        UnresolvedCall();

    B1380:
        if (w8 != 0) goto B1235;
        UnresolvedCall();

    B1235:
        TimeUtility.GetCurrentTimestamp(/* … */);
        System.Int64.Equals(/* … */);
        if (w0 == 0) goto B1382;
        System.Int64.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B1383;
        // cmp x8, x19
        if (ArmCondition.GT) goto B88;
        goto B262;

    B1382:
        // cmp x19, x20
        if (ArmCondition.GE) goto B1384;

    B1383:
        goto B88;

    B1384:
        // cmp x8, x19
        if (ArmCondition.LE) goto B88;

    B262:
        if (w8 != 0) goto B1240;
        UnresolvedCall();

    B1240:
        if (w8 != 0) goto B1385;
        UnresolvedCall();

    B1385:
        if (x23 != 0) goto B270;
        if (w9 != 0) goto B1243;
        UnresolvedCall();

    B1243:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B270:
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B88;
        if (x0 == 0) goto B726;
        UnresolvedCall();
        goto B88;

    B1386:
        if (x27 == 0) goto B274;
        if (w8 == 0) goto B295;

    B1388:
        if (x19 != 0) goto B285;
        goto B282;

    B274:
        if (w8 != 0) goto B276;
        UnresolvedCall();

    B276:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B683;
        ScreenManager.CreateChainDialogPlayer(/* … */);
        if (w8 != 0) goto B1388;

    B295:
        UnresolvedCall();
        if (x19 != 0) goto B285;

    B282:
        if (w9 != 0) goto B284;
        UnresolvedCall();

    B284:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B285:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B288;
        if (x22 != 0) goto B1393;
        goto B289;

    B288:
        UnresolvedCall();
        if (x22 != 0) goto B1393;

    B289:
        if (w9 != 0) goto B1392;
        UnresolvedCall();

    B1392:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B1393:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Except<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B1394;
        if (x19 != 0) goto B1395;
        goto B296;

    B1394:
        UnresolvedCall();
        if (x19 != 0) goto B1395;

    B296:
        if (w9 != 0) goto B1251;
        UnresolvedCall();

    B1251:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B1395:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B1397;
        if (x22 != 0) goto B1398;
        goto B303;

    B1397:
        UnresolvedCall();
        if (x22 != 0) goto B1398;

    B303:
        if (w9 != 0) goto B1255;
        UnresolvedCall();

    B1255:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B1398:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Except<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B657;
        if (x25 == 0) goto B658;
        if (x0 == 0) goto B659;
        // cmp w8, #6
        if (ArmCondition.GE) goto B329;
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B314;
        if (w8 != 0) goto B313;
        UnresolvedCall();

    B313:
        UIUtility.ShowMysekaiGetResourceSubWindowDialog(/* … */);

    B314:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B318;
        if (w8 != 0) goto B317;
        UnresolvedCall();

    B317:
        UIUtility.ShowMysekaiGetResourceSubWindowDialog(/* … */);

    B318:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B1401;
        if (w8 != 0) goto B1259;
        UnresolvedCall();

    B1259:
        UIUtility.ShowCommonRewardHorizonDialog(/* … */);
        goto B1401;

    B329:
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B1260;
        UnresolvedCall();

    B1260:
        UIUtility.ShowCommonRewardVerticalDialog(/* … */);

    B1401:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B1262;
        if (w8 != 0) goto B342;
        UnresolvedCall();

    B342:
        UIUtility.ShowMysekaiGetResourceSubWindowDialog(/* … */);

    B1262:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B1263;
        if (w8 != 0) goto B346;
        UnresolvedCall();

    B346:
        UIUtility.ShowMysekaiGetResourceSubWindowDialog(/* … */);

    B1263:
        if (x21 == 0) goto B660;
        // cmp w8, #1
        if (ArmCondition.LT) goto B362;
        // cmp w8, #5
        if (ArmCondition.LS) goto B1405;
        if (x27 == 0) goto B684;
        ChainDialogPlayer.Chain1ButtonDialog<object>(/* … */);
        if (w8 != 0) goto B353;
        UnresolvedCall();

    B353:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B362;
        if (x19 == 0) goto B705;
        CommonRewardVerticalListDialog.Setup(/* … */);
        goto B362;

    B1405:
        if (x27 == 0) goto B685;
        ChainDialogPlayer.ChainSubWindowDialog<object>(/* … */);
        if (w8 != 0) goto B359;
        UnresolvedCall();

    B359:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B362;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x19 == 0) goto B706;
        CommonRewardSubWindowDialog.Setup(/* … */);

    B362:
        if (x8 == 0) goto B661;
        // cmp w8, #1
        if (ArmCondition.LT) goto B1409;
        if (x27 == 0) goto B667;
        ChainDialogPlayer.ChainSubWindowDialog<object>(/* … */);
        if (w8 != 0) goto B367;
        UnresolvedCall();

    B367:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B1409;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x19 == 0) goto B686;
        CommonRewardSubWindowDialog.Setup(/* … */);

    B1409:
        if (x0 == 0) goto B662;
        // cmp w8, #1
        if (ArmCondition.LT) goto B394;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x27 == 0) goto B389;

    B374:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B390;
        if ((w9 & (1UL << 0)) != 0) goto B1272;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B379;
        goto B380;

    B1272:
        if ((w9 & (1UL << 0)) != 0) goto B380;

    B379:
        UnresolvedCall();

    B380:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B382;
        UnresolvedCall();

    B382:
        WordingManager.Get(/* … */);
        ChainDialogPlayer.ChainSubWindowDialog<object>(/* … */);
        if (w8 != 0) goto B384;
        UnresolvedCall();

    B384:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B374;
        if (x22 == 0) goto B618;
        HonorRewardSubWindowDialog.Setup(/* … */);
        goto B374;

    B389:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B691;

    B390:

    B391:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B668;
        // cmp w19, #0x46
        if (ArmCondition.EQ) goto B394;
        if (w19 != 0) goto B1300;

    B394:
        if (x8 == 0) goto B663;
        // cmp w8, #1
        if (ArmCondition.LT) goto B1275;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B399;

    B397:
        if (w8 == 0) goto B428;

    B398:
        CP.LogUtility.LogError(/* … */);

    B399:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B429;
        UnresolvedCall();
        CallConstructor<UIUtility.<>c__DisplayClass18_3>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B1274;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B404;
        goto B405;

    B1274:
        if ((w9 & (1UL << 0)) != 0) goto B405;

    B404:
        UnresolvedCall();

    B405:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B600;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B601;
        if (x0 == 0) goto B599;
        MasterDataManager.GetMasterUnitStoryEpisode(/* … */);
        if (x0 == 0) goto B418;
        UnresolvedCall();
        if (x0 == 0) goto B612;
        if (x24 == 0) goto B412;
        UnresolvedCall();
        if (x0 == 0) goto B1457;

    B412:
        if (w8 == 0) goto B610;
        UnresolvedCall();
        if (w8 != 0) goto B415;
        UnresolvedCall();

    B415:
        WordingManager.GetFormat(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x0 == 0) goto B609;
        ChainDialogPlayer.ChainSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B611;
        StoryUnlockDialog.Setup(/* … */);
        goto B399;

    B418:
        if (x8 == 0) goto B623;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B422;
        if ((w8 & (1UL << 0)) == 0) goto B423;
        goto B424;

    B422:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B424;

    B423:
        UnresolvedCall();

    B424:
        if (w8 != 0) goto B426;
        UnresolvedCall();

    B426:
        if ((w8 & (1UL << 0)) != 0) goto B397;
        UnresolvedCall();
        goto B397;

    B428:
        UnresolvedCall();
        goto B398;

    B429:

    B430:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B677;
        // cmp w19, #0x49
        if (ArmCondition.EQ) goto B1275;
        if (w19 != 0) goto B1300;

    B1275:
        if (x8 == 0) goto B666;
        // cmp w8, #1
        if (ArmCondition.LT) goto B469;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B438;

    B436:
        if (w8 == 0) goto B464;

    B437:
        CP.LogUtility.LogError(/* … */);

    B438:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B465;
        if ((w9 & (1UL << 0)) != 0) goto B1276;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B443;
        goto B1277;

    B1276:
        if ((w9 & (1UL << 0)) != 0) goto B1277;

    B443:
        UnresolvedCall();

    B1277:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B604;
        if (x0 == 0) goto B605;
        MasterDataManager.GetMasterShopItem(/* … */);
        if (x0 == 0) goto B455;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B617;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B438;
        MasterResourceBox.IsExistDetails(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B438;
        if (x8 == 0) goto B630;
        if (w9 == 0) goto B651;
        if (x8 == 0) goto B630;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B438;
        System.String.op_Equality(/* … */);
        goto B438;

    B455:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B458;
        if ((w8 & (1UL << 0)) == 0) goto B459;
        goto B460;

    B458:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B460;

    B459:
        UnresolvedCall();

    B460:
        if (w8 != 0) goto B462;
        UnresolvedCall();

    B462:
        if ((w8 & (1UL << 0)) != 0) goto B436;
        UnresolvedCall();
        goto B436;

    B464:
        UnresolvedCall();
        goto B437;

    B465:

    B1279:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B681;
        // cmp w20, #0x4d
        if (ArmCondition.EQ) goto B469;
        if (w20 != 0) goto B1300;

    B469:
        if (x8 == 0) goto B676;
        // cmp w8, #1
        if (ArmCondition.LT) goto B502;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B474;

    B472:
        if (w8 == 0) goto B497;

    B473:
        CP.LogUtility.LogError(/* … */);

    B474:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B498;
        UnresolvedCall();
        CallConstructor<UIUtility.<>c__DisplayClass18_4>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B1281;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B479;
        goto B480;

    B1281:
        if ((w9 & (1UL << 0)) != 0) goto B480;

    B479:
        UnresolvedCall();

    B480:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B607;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B608;
        if (x0 == 0) goto B606;
        MasterDataManager.GetMasterMusicDifficulty(/* … */);
        if (x0 == 0) goto B487;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x0 == 0) goto B622;
        ChainDialogPlayer.ChainSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B621;
        MusicDifficultyUnlockSubWindowDialog.Setup(/* … */);
        goto B474;

    B487:
        if (x8 == 0) goto B631;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B491;
        if ((w8 & (1UL << 0)) == 0) goto B492;
        goto B493;

    B491:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B493;

    B492:
        UnresolvedCall();

    B493:
        if (w8 != 0) goto B495;
        UnresolvedCall();

    B495:
        if ((w8 & (1UL << 0)) != 0) goto B472;
        UnresolvedCall();
        goto B472;

    B497:
        UnresolvedCall();
        goto B473;

    B498:

    B1282:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B688;
        // cmp w19, #0x53
        if (ArmCondition.EQ) goto B502;
        if (w19 != 0) goto B1300;

    B502:
        if (x8 == 0) goto B679;
        // cmp w8, #1
        if (ArmCondition.LT) goto B1422;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B507;

    B505:
        if (w8 == 0) goto B555;

    B506:
        CP.LogUtility.LogError(/* … */);

    B507:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B556;
        UnresolvedCall();
        CallConstructor<UIUtility.<>c__DisplayClass18_5>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B1284;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B512;
        goto B513;

    B1284:
        if ((w9 & (1UL << 0)) != 0) goto B513;

    B512:
        UnresolvedCall();

    B513:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B615;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B616;
        if (x0 == 0) goto B614;
        MasterDataManager.GetMasterEventStoryEpisode(/* … */);
        if (x0 == 0) goto B532;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B627;
        MasterDataManager.GetMasterEventStory(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B625;
        if (x0 == 0) goto B1461;
        MasterDataManager.GetMasterEvent(/* … */);
        if (x0 == 0) goto B626;
        MasterEvent.IsWorldBloomEvent(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B536;
        WorldBloomChapterUtility.GetChapterEpisodeTitle(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B647;
        if (x24 == 0) goto B525;
        UnresolvedCall();
        if (x0 == 0) goto B655;

    B525:
        if (w8 == 0) goto B649;
        UnresolvedCall();
        if (x24 == 0) goto B528;
        UnresolvedCall();
        if (x0 == 0) goto B654;

    B528:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B646;
        UnresolvedCall();
        if (w8 != 0) goto B531;
        UnresolvedCall();

    B531:
        WordingManager.GetFormat(/* … */);
        goto B1419;

    B532:
        if (x8 == 0) goto B635;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B549;
        if ((w8 & (1UL << 0)) == 0) goto B550;
        goto B551;

    B536:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B645;
        if (x0 == 0) goto B539;
        UnresolvedCall();
        if (x0 == 0) goto B656;

    B539:
        if (w8 == 0) goto B648;
        UnresolvedCall();
        if (x24 == 0) goto B542;
        UnresolvedCall();
        if (x0 == 0) goto B653;

    B542:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B650;
        UnresolvedCall();
        if (w8 != 0) goto B545;
        UnresolvedCall();

    B545:
        WordingManager.GetFormat(/* … */);

    B1419:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x0 == 0) goto B629;
        ChainDialogPlayer.ChainSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B628;
        StoryUnlockDialog.Setup(/* … */);
        goto B507;

    B549:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B551;

    B550:
        UnresolvedCall();

    B551:
        if (w8 != 0) goto B553;
        UnresolvedCall();

    B553:
        if ((w8 & (1UL << 0)) != 0) goto B505;
        UnresolvedCall();
        goto B505;

    B555:
        UnresolvedCall();
        goto B506;

    B556:

    B1285:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B1462;
        // cmp w19, #0x57
        if (ArmCondition.EQ) goto B1422;
        if (w19 != 0) goto B1300;

    B1422:
        if (x8 == 0) goto B687;
        // cmp w8, #1
        if (ArmCondition.LT) goto B560;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B1427;

    B1425:
        if (w8 == 0) goto B1450;

    B1426:
        CP.LogUtility.LogError(/* … */);

    B1427:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B1451;
        UnresolvedCall();
        CallConstructor<UIUtility.<>c__DisplayClass18_6>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B1431;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B1432;
        goto B1433;

    B1431:
        if ((w9 & (1UL << 0)) != 0) goto B1433;

    B1432:
        UnresolvedCall();

    B1433:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B619;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x0 == 0) goto B620;
        ChainDialogPlayer.ChainSubWindowDialog<object>(/* … */);
        if (w8 != 0) goto B1437;
        UnresolvedCall();

    B1437:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B1442;
        if (x8 == 0) goto B633;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B1444;
        if ((w8 & (1UL << 0)) == 0) goto B1445;
        goto B1446;

    B1442:
        if (x19 == 0) goto B634;
        StoryUnlockDialog.Setup(/* … */);
        goto B1427;

    B1444:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B1446;

    B1445:
        UnresolvedCall();

    B1446:
        if (w8 != 0) goto B1448;
        UnresolvedCall();

    B1448:
        if ((w8 & (1UL << 0)) != 0) goto B1425;
        UnresolvedCall();
        goto B1425;

    B1450:
        UnresolvedCall();
        goto B1426;

    B1451:

    B1452:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B1463;
        // cmp w19, #0x5d
        if (ArmCondition.EQ) goto B560;
        if (w19 != 0) goto B1300;

    B560:
        if (x8 == 0) goto B690;
        // cmp w8, #1
        if (ArmCondition.LT) goto B594;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B563;

    B1287:
        if (w8 == 0) goto B1296;

    B1288:
        UIUtility.ExecuteTopicAPI(/* … */);

    B563:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B590;
        UnresolvedCall();
        CallConstructor<UIUtility.<>c__DisplayClass18_7>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B1290;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B568;
        goto B1291;

    B1290:
        if ((w9 & (1UL << 0)) != 0) goto B1291;

    B568:
        UnresolvedCall();

    B1291:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B1459;
        UnresolvedCall();
        if (x8 == 0) goto B1460;
        if (x19 == 0) goto B1458;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B1287;
        if (x24 == 0) goto B639;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B644;
        if (x0 == 0) goto B637;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        if (x0 == 0) goto B642;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x0 == 0) goto B641;
        ChainDialogPlayer.ChainSubWindowDialog<object>(/* … */);
        if (x9 == 0) goto B640;
        if (w8 == 0) goto B638;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B643;
        if (x0 == 0) goto B636;
        InGameCutInCharacterUnlockDialog.Setup(/* … */);
        goto B563;

    B1296:
        UnresolvedCall();
        goto B1288;

    B590:

    B1297:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B707;
        // cmp w19, #0x61
        if (ArmCondition.EQ) goto B594;
        if (w19 != 0) goto B1300;

    B594:
        if ((w8 & (1UL << 0)) == 0) goto B1300;
        if (x27 == 0) goto B712;
        ChainDialogPlayer.Play(/* … */);

    B1300:
        return Result();

    B599:
        UnresolvedCall();
        goto B1150;

    B600:
        UnresolvedCall();
        goto B1150;

    B601:
        UnresolvedCall();
        goto B1150;

    B602:
        UnresolvedCall();
        goto B1150;

    B603:
        UnresolvedCall();
        goto B1150;

    B604:
        UnresolvedCall();
        goto B1150;

    B605:
        UnresolvedCall();
        goto B1150;

    B606:
        UnresolvedCall();
        goto B1150;

    B607:
        UnresolvedCall();
        goto B1150;

    B608:
        UnresolvedCall();
        goto B1150;

    B609:
        UnresolvedCall();
        goto B1150;

    B610:
        UnresolvedCall();
        goto B1150;

    B611:
        UnresolvedCall();
        goto B1150;

    B612:
        UnresolvedCall();
        goto B1150;

    B613:
        UnresolvedCall();
        goto B1150;

    B614:
        UnresolvedCall();
        goto B1150;

    B615:
        UnresolvedCall();
        goto B1150;

    B616:
        UnresolvedCall();
        goto B1150;

    B617:
        UnresolvedCall();
        goto B1150;

    B618:
        UnresolvedCall();
        goto B1150;

    B619:
        UnresolvedCall();
        goto B1150;

    B620:
        UnresolvedCall();
        goto B1150;

    B621:
        UnresolvedCall();
        goto B1150;

    B622:
        UnresolvedCall();
        goto B1150;

    B1457:
        UnresolvedCall();
        UnresolvedCall();
        goto B1150;

    B623:
        UnresolvedCall();
        goto B1150;

    B1458:
        UnresolvedCall();
        goto B1150;

    B1459:
        UnresolvedCall();
        goto B1150;

    B1460:
        UnresolvedCall();
        goto B1150;

    B1461:
        UnresolvedCall();
        goto B1150;

    B625:
        UnresolvedCall();
        goto B1150;

    B626:
        UnresolvedCall();
        goto B1150;

    B627:
        UnresolvedCall();
        goto B1150;

    B628:
        UnresolvedCall();
        goto B1150;

    B629:
        UnresolvedCall();
        goto B1150;

    B630:
        UnresolvedCall();
        goto B1150;

    B631:
        UnresolvedCall();
        goto B1150;

    B632:
        UnresolvedCall();
        goto B1150;

    B633:
        UnresolvedCall();
        goto B1150;

    B634:
        UnresolvedCall();
        goto B1150;

    B635:
        UnresolvedCall();
        goto B1150;

    B636:
        UnresolvedCall();
        goto B1150;

    B637:
        UnresolvedCall();
        goto B1150;

    B638:
        UnresolvedCall();
        goto B1150;

    B639:
        UnresolvedCall();
        goto B1150;

    B640:
        UnresolvedCall();
        goto B1150;

    B641:
        UnresolvedCall();
        goto B1150;

    B642:
        UnresolvedCall();
        goto B1150;

    B643:
        UnresolvedCall();
        goto B1150;

    B644:
        UnresolvedCall();
        goto B1150;

    B645:
        UnresolvedCall();
        goto B1150;

    B646:
        UnresolvedCall();
        goto B1150;

    B647:
        UnresolvedCall();
        goto B1150;

    B648:
        UnresolvedCall();
        goto B1150;

    B649:
        UnresolvedCall();
        goto B1150;

    B650:
        UnresolvedCall();
        goto B1150;

    B651:
        UnresolvedCall();
        goto B1150;

    B652:
        UnresolvedCall();
        goto B1150;

    B653:
        UnresolvedCall();
        UnresolvedCall();
        goto B1150;

    B654:
        UnresolvedCall();
        UnresolvedCall();
        goto B1150;

    B655:
        UnresolvedCall();
        UnresolvedCall();
        goto B1150;

    B656:
        UnresolvedCall();
        UnresolvedCall();
        goto B1150;

    B657:
        UnresolvedCall();
        goto B1150;

    B658:
        UnresolvedCall();
        goto B1150;

    B659:
        UnresolvedCall();
        goto B1150;

    B660:
        UnresolvedCall();
        goto B1150;

    B661:
        UnresolvedCall();
        goto B1150;

    B662:
        UnresolvedCall();
        goto B1150;

    B663:
        UnresolvedCall();
        goto B1150;

    B664:
        UnresolvedCall();
        goto B1150;

    B665:
        UnresolvedCall();
        goto B1150;

    B666:
        UnresolvedCall();
        goto B1150;

    B667:
        UnresolvedCall();
        goto B1150;

    B668:
        UnresolvedCall();
        goto B1150;

    B669:
        UnresolvedCall();
        goto B1150;

    B670:
        UnresolvedCall();
        goto B1150;

    B671:
        UnresolvedCall();
        goto B1150;

    B672:
        UnresolvedCall();
        goto B1150;

    B673:
        UnresolvedCall();
        goto B1150;

    B674:
        UnresolvedCall();
        goto B1150;

    B675:
        UnresolvedCall();
        goto B1150;

    B676:
        UnresolvedCall();
        goto B1150;

    B677:
        UnresolvedCall();
        goto B1150;

    B678:
        UnresolvedCall();
        goto B1150;

    B679:
        UnresolvedCall();
        goto B1150;

    B681:
        UnresolvedCall();
        goto B1150;

    B683:
        UnresolvedCall();
        goto B1150;

    B684:
        UnresolvedCall();
        goto B1150;

    B685:
        UnresolvedCall();
        goto B1150;

    B686:
        UnresolvedCall();
        goto B1150;

    B687:
        UnresolvedCall();
        goto B1150;

    B688:
        UnresolvedCall();
        goto B1150;

    B689:
        UnresolvedCall();
        goto B1150;

    B690:
        UnresolvedCall();
        goto B1150;

    B1462:
        UnresolvedCall();
        goto B1150;

    B691:
        if ((w8 & (1UL << 0)) != 0) goto B693;
        UnresolvedCall();

    B693:
        if ((w8 & (1UL << 0)) != 0) goto B695;
        UnresolvedCall();

    B695:
        UnresolvedCall();
        if (w8 != 0) goto B697;
        UnresolvedCall();

    B697:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        goto B1150;

    B1463:
        UnresolvedCall();
        goto B1150;

    B1464:
        UnresolvedCall();
        goto B1150;

    B700:
        UnresolvedCall();
        goto B1150;

    B701:
        UnresolvedCall();
        goto B1150;

    B702:
        UnresolvedCall();
        goto B1150;

    B703:
        UnresolvedCall();
        goto B1150;

    B704:
        UnresolvedCall();
        goto B1150;

    B705:
        UnresolvedCall();
        goto B1150;

    B706:
        UnresolvedCall();
        goto B1150;

    B707:
        UnresolvedCall();
        goto B1150;

    B708:
        UnresolvedCall();
        goto B1150;

    B709:
        UnresolvedCall();
        goto B1150;

    B710:
        UnresolvedCall();
        goto B1150;

    B711:
        UnresolvedCall();
        goto B1150;

    B712:
        UnresolvedCall();
        goto B1150;

    B713:
        UnresolvedCall();
        goto B1150;

    B714:
        UnresolvedCall();
        goto B1150;

    B715:
        UnresolvedCall();
        goto B1150;

    B716:
        UnresolvedCall();
        goto B1150;

    B717:
        UnresolvedCall();
        goto B1150;

    B718:
        UnresolvedCall();
        goto B1150;

    B719:
        UnresolvedCall();
        goto B1150;

    B720:
        UnresolvedCall();
        goto B1150;

    B721:
        UnresolvedCall();
        goto B1150;

    B722:
        UnresolvedCall();
        goto B1150;

    B723:
        UnresolvedCall();
        goto B1150;

    B724:
        UnresolvedCall();
        goto B1150;

    B725:
        UnresolvedCall();
        goto B1150;

    B726:
        UnresolvedCall();
        goto B1150;

    B727:
        UnresolvedCall();
        goto B1150;

    B728:
        UnresolvedCall();
        goto B1150;

    B729:
        UnresolvedCall();
        goto B1150;

    B730:
        UnresolvedCall();
        goto B1150;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1092;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1092;
        goto B1092;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B929;
        goto B929;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B929;
        goto B929;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1121;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B929;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1092;
        goto B929;
        goto B929;
        goto B929;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B929;
        goto B929;
        goto B929;
        goto B1131;
        goto B1131;
        goto B929;
        goto B929;
        goto B929;
        goto B929;
        goto B929;
        goto B929;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B913;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B929;
        goto B929;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B929;
        goto B929;
        goto B929;
        goto B929;
        goto B929;
        goto B929;
        goto B929;
        goto B929;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B929;
        goto B929;
        goto B929;
        goto B929;
        goto B929;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;

    B913:
        goto B1508;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B929;
        goto B1131;
        goto B1131;
        goto B929;
        goto B929;
        goto B929;
        goto B929;
        goto B929;
        goto B929;

    B929:
        goto B1508;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1097;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1051;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1097;
        goto B1097;
        goto B1065;
        goto B1065;
        goto B1065;
        goto B1065;
        goto B1065;
        goto B1480;
        goto B1480;
        goto B1480;
        goto B1480;
        goto B1480;
        goto B1480;
        goto B1480;
        goto B1480;
        goto B1480;
        goto B1480;
        goto B1480;
        goto B1480;
        goto B1480;
        goto B1480;
        goto B1065;
        goto B1065;
        goto B1065;
        goto B1051;
        goto B1051;
        goto B1051;
        goto B1051;
        goto B1051;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1497;
        goto B1081;
        goto B1081;
        goto B1081;
        goto B1116;
        goto B1116;
        goto B1116;
        goto B1092;
        goto B1092;
        goto B1097;
        goto B1097;
        goto B1131;
        goto B1097;
        goto B1097;
        goto B1065;
        goto B1065;
        goto B1116;
        goto B1116;
        goto B1065;
        goto B1065;
        goto B1065;
        goto B1065;
        goto B1065;
        goto B1065;
        goto B1065;
        goto B1065;
        goto B1065;
        goto B1065;
        goto B1065;
        goto B1497;
        goto B1480;
        goto B1480;
        goto B1480;
        goto B1480;

    B1480:
        goto B1498;
        goto B1105;
        goto B1105;
        goto B1105;
        goto B1131;
        goto B1081;
        goto B1081;
        goto B1081;
        goto B1081;
        goto B1051;
        goto B1051;
        goto B1051;
        goto B1051;
        goto B1051;
        goto B1092;
        goto B1092;

    B1051:
        goto B1493;
        goto B1116;
        goto B1116;
        goto B1116;
        goto B1131;
        goto B1131;
        goto B1097;
        goto B1097;
        goto B1097;
        goto B1065;
        goto B1065;
        goto B1065;
        goto B1065;
        goto B1065;

    B1065:
        goto B1502;
        goto B1131;
        goto B1131;
        goto B1116;
        goto B1492;
        goto B1116;
        goto B1497;
        goto B1105;
        goto B1105;
        goto B1105;
        goto B1105;
        goto B1105;
        goto B1105;
        goto B1081;
        goto B1081;
        goto B1081;
        goto B1081;
        goto B1081;

    B1081:
        goto B1506;
        goto B1133;
        goto B1133;
        goto B1492;
        goto B1492;

    B1492:

    B1493:
        // cmp w23, #1
        if (ArmCondition.NE) goto B1496;
        UnresolvedCall();
        UnresolvedCall();
        goto B1452;

    B1496:
        UnresolvedCall();
        goto B1508;
        goto B1092;
        goto B1092;
        goto B1092;
        goto B1097;
        goto B1097;
        goto B1097;
        goto B1097;

    B1092:
        goto B1503;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;

    B1097:
        goto B1505;
        goto B1126;

    B1497:

    B1498:
        // cmp w23, #1
        if (ArmCondition.NE) goto B1501;
        UnresolvedCall();
        UnresolvedCall();
        goto B1297;

    B1501:
        UnresolvedCall();
        goto B1508;
        goto B1116;
        goto B1105;
        goto B1105;
        goto B1105;
        goto B1105;
        goto B1105;

    B1105:
        goto B1507;
        goto B1139;
        goto B1139;
        goto B1139;
        goto B1133;

    B1116:

    B1502:
        // cmp w23, #1
        if (ArmCondition.NE) goto B1120;
        UnresolvedCall();
        UnresolvedCall();
        goto B1285;

    B1120:
        UnresolvedCall();
        goto B1508;

    B1121:

    B1503:
        // cmp w23, #1
        if (ArmCondition.NE) goto B1125;
        UnresolvedCall();
        UnresolvedCall();
        goto B391;

    B1125:
        UnresolvedCall();
        goto B1508;

    B1126:

    B1505:
        // cmp w23, #1
        if (ArmCondition.NE) goto B1130;
        UnresolvedCall();
        UnresolvedCall();
        goto B1279;

    B1130:
        UnresolvedCall();
        goto B1508;

    B1131:
        goto B1508;
        goto B1139;

    B1133:

    B1506:
        // cmp w23, #1
        if (ArmCondition.NE) goto B1137;
        UnresolvedCall();
        UnresolvedCall();
        goto B1282;

    B1137:
        UnresolvedCall();
        goto B1508;
        goto B1139;

    B1139:

    B1507:
        // cmp w23, #1
        if (ArmCondition.NE) goto B1143;
        UnresolvedCall();
        UnresolvedCall();
        goto B430;

    B1143:
        UnresolvedCall();

    B1508:
        // cmp w23, #1
        if (ArmCondition.NE) goto B1151;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B1149;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B1148;
        UnresolvedCall();

    B1148:
        CP.LogUtility.LogException(/* … */);
        CP.SystemUtility.SafeCallback(/* … */);
        goto B1300;

    B1149:
        UnresolvedCall();
        UnresolvedCall();

    B1150:
        UnresolvedCall();

    B1151:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void ShowRewardDialog(MasterResourceBox box, string rewardBodyKey, Action onFinish, int exchangeCount, bool isForceShowInnerText = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();

    B13:
        Utility.ResourceBoxUtility.GetResources(/* … */);
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (w8 == 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B5:
        if (w8 == 0) goto B9;

    B6:
        UIUtility.ShowRewardDialog(/* … */);
        return;

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        goto B6;

    B10:
        UnresolvedCall();
    }

    public static void ShowRewardDialog(UserResource[] userResources, string rewardBodyKey, MasterTopic[] unlockTopics, Action onFinished, int[] pairCharacterIds, DialogBase.OpenSE se = (DialogBase.OpenSE)1, bool isForceShowInnerText = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UIUtility.ShowRewardDialog(/* … */);
        return;
    }

    public static void ShowRewardDialog(int resourceBoxId, string rewardBodyKey, string purpose, Action onFinish, bool isForceShowInnerText = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();

    B13:
        Utility.ResourceBoxUtility.GetResources(/* … */);
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (w8 == 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B5:
        if (w8 == 0) goto B9;

    B6:
        UIUtility.ShowRewardDialog(/* … */);
        return;

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        goto B6;

    B10:
        UnresolvedCall();
    }

    public static void ShowRewardDialog(int resourceBoxId, string rewardBodyKey, string purpose, Action onFinish, int exchangeCount, bool isForceShowInnerText = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();

    B13:
        Utility.ResourceBoxUtility.GetResources(/* … */);
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (w8 == 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B5:
        if (w8 == 0) goto B9;

    B6:
        UIUtility.ShowRewardDialog(/* … */);
        return;

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        goto B6;

    B10:
        UnresolvedCall();
    }

    public static void UnloadSharedSprites()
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B45;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B45;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B8;

    B7:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);

    B8:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        if ((w9 & (1UL << 0)) != 0) goto B60;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B60:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B42;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B43;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B17:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B61;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B61:
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Resources.UnloadAsset(/* … */);
        goto B17;

    B24:

    B25:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B41;
        // cmp w21, #6
        if (ArmCondition.EQ) goto B7;
        if (w21 == 0) goto B7;
        goto B33;
        goto B30;

    B30:
        // cmp w1, #1
        if (ArmCondition.NE) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        goto B25;

    B32:

    B33:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B58;

    B34:
        // cmp w21, #7
        if (ArmCondition.EQ) goto B36;
        if (w21 != 0) goto B40;

    B36:
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        if (x0 == 0) goto B45;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);

    B40:
        return;

    B41:
        UnresolvedCall();
        goto B44;

    B42:
        UnresolvedCall();
        goto B44;

    B43:
        UnresolvedCall();

    B44:

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        goto B54;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B53;

    B53:

    B54:
        goto B56;
        goto B56;

    B56:
        // cmp w1, #1
        if (ArmCondition.NE) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B34;

    B58:
        UnresolvedCall();

    B59:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void UnloadSharedSprites(string atlasName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B27;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B27;

    B6:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B26;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B27;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B13:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B32:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Resources.UnloadAsset(/* … */);
        goto B13;

    B20:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);

    B26:
        return;

    B27:
        UnresolvedCall();
        goto B28;

    B28:
        // cmp w1, #1
        if (ArmCondition.NE) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B21;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void UpdateEnalbeScroll(ScrollRect scrollRect)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B25;
        if (w8 == 0) goto B24;
        // cmp w9, #1
        if (ArmCondition.NE) goto B30;
        if ((w8 & (1UL << 0)) != 0) goto B24;
        if (x0 == 0) goto B25;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B25;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s8, s2
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w9 == 0) goto B33;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;
        goto B24;

    B30:
        if ((w8 & (1UL << 0)) == 0) goto B24;
        if (x0 == 0) goto B25;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B25;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s8, s3
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w9 == 0) goto B34;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;
        goto B24;

    B33:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B24;

    B18:
        if (x0 != 0) goto B22;
        goto B25;

    B34:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B24;

    B21:
        if (x0 == 0) goto B25;

    B22:
        _ = UnityEngine.Component.gameObject;
        _ = UnityEngine.Behaviour.enabled;
        if (x20 == 0) goto B25;
        TailCall(UnityEngine.GameObject.SetActive);

    B24:
        return;

    B25:
        UnresolvedCall();
    }

    public static bool get_IsShowCostumeInfo()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public static void set_IsShowCostumeInfo(bool value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return;
    }

    // Generated implementations without a unique parent method: 20.
}
