// Sekai.UIUtility
namespace Sekai;

class UIUtility
{
    static UIUtility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        // Generated implementations: 3, 96 bytes total.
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
        if (w8 != 0) goto B3;
        UnresolvedCall();

    B3:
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
        if (w8 != 0) goto B3;
        UnresolvedCall();

    B3:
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
        if (w8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.MysekaiTransitioner.DestroyInstance);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private static void DrawWireCircle(Vector3 center, float radius, int vertexCount = 60)
    {
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        // tst w19, #1
        if ((w19 & (1UL << 31)) != 0) goto B9;
        goto B5;

    B4:
        // cmp w21, w19
        if (ArmCondition.GT) goto B9;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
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
        // Generated implementations: 3, 96 bytes total.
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
        CallConstructor<System.Object>(/* … */);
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
        if (x19 == 0) goto B14;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B11:
        _ = UnityEngine.Transform.parent;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UIUtility.GetBelongedCanvas(/* … */);
        return Result();

    B14:
        UnresolvedCall();
    }

    public static Canvas GetBelongedCanvas(UIBehaviour ui)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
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
        if (x0 == 0) goto B11;
        _ = UnityEngine.Transform.parent;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UIUtility.GetBelongedCanvas(/* … */);
        return Result();

    B11:
        UnresolvedCall();
    }

    public static Vector2 GetHoldedAspectScaleSize(Vector2 scaleTargetSize, Vector2 fittingSize, bool toSmaller = true)
    {
        if (w8 == 0) goto B20;
        if (w8 == 0) goto B21;

    B2:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B5;
        if (w8 != 0) goto B8;
        goto B7;

    B5:
        if (w8 == 0) goto B22;
        if (w8 != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        // fcmp s1, s0
        if (ArmCondition.LE) goto B14;
        // fcmp s2, s14
        if (ArmCondition.GT) goto B17;

    B12:
        if ((w19 & (1UL << 0)) != 0) goto B19;
        goto B19;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        // fcmp s2, s14
        if (ArmCondition.LE) goto B12;

    B17:
        if ((w19 & (1UL << 0)) != 0) goto B19;

    B19:
        return Result();

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B21:
        UnresolvedCall();
        goto B2;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B8;
        goto B7;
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
        if (w8 == 0) goto B24;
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

    B24:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B7;
        _ = UnityEngine.Transform.localToWorldMatrix;
        UnityEngine.Gizmos.set_matrix(/* … */);
        UnityEngine.Transform.InverseTransformPoint(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UIUtility.DrawWireCircle(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public static LiveTransitioner PlayLiveTransition(LiveTransitioner.TransitionType type, Action onFinished, string seName = "SE_AREA_TRANSITION_SEKAI", bool showsLoading = false, float timeout = 0)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = LiveTransitioner.Exists;
        if (w0 != 0) goto B6;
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

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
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
        if (w0 != 0) goto B6;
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

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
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
        if (w0 != 0) goto B6;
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

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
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
        // Generated implementations: 3, 212 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B30;
        UnresolvedCall();
        if (x8 == 0) goto B30;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B14;
        // cmp w8, #3
        if (ArmCondition.NE) goto B25;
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

    B14:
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

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B30;
        ScreenManager.Show2ButtonDialog<object>(/* … */);

    B29:
        return;

    B30:
        UnresolvedCall();
    }

    private static void ShowMysekaiGetResourceSubWindowDialog(ChainDialogPlayer chainDialogPlayer, List<UserResource> resources, string messageBodyKey)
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
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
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
        if ((w9 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B15:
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
        if ((w9 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B34;
        goto B35;

    B33:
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
        if ((w9 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B45;
        goto B46;

    B44:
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
        if ((w9 & (1UL << 0)) != 0) goto B129;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B130;
        goto B131;

    B129:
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
        CallConstructor<System.Object>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B144;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B145;
        goto B146;

    B144:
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

    B2:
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
        // cmp w9, #1
        if (ArmCondition.NE) goto B6;
        if (w8 == 0) goto B7;
        if (x19 != 0) goto B11;
        goto B8;

    B6:
        goto B12;

    B7:
        UnresolvedCall();
        if (x19 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);

    B12:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B83;
        // cmp w8, #1
        if (ArmCondition.LT) goto B83;
        goto B18;

    B15:
        if (w8 == 0) goto B82;

    B16:
        CP.LogUtility.LogError(/* … */);

    B17:
        // cmp w27, w8
        if (ArmCondition.GE) goto B83;

    B18:
        if (x22 == 0) goto B601;
        <PrivateImplementationDetails>.ComputeStringHash(/* … */);
        // cmp w0, w20
        if (ArmCondition.HS) goto B26;
        // cmp w0, w8
        if (ArmCondition.HS) goto B32;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B47;
        // cmp w0, w8
        if (ArmCondition.NE) goto B58;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B58;
        if (x0 == 0) goto B676;
        UnresolvedCall();
        goto B17;

    B26:
        // cmp w0, w8
        if (ArmCondition.HI) goto B42;
        if (ArmCondition.EQ) goto B48;
        // cmp w0, w8
        if (ArmCondition.NE) goto B58;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B58;
        if (x0 == 0) goto B672;
        UnresolvedCall();
        goto B17;

    B32:
        // cmp w0, w8
        if (ArmCondition.EQ) goto B51;
        // cmp w0, w8
        if (ArmCondition.NE) goto B58;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B58;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B675;
        MasterDataManager.GetMasterCostume3D(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x24 == 0) goto B674;
        if (x0 == 0) goto B673;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w8 == 0) goto B60;
        // cmp w8, #1
        if (ArmCondition.NE) goto B67;
        if (x0 == 0) goto B704;
        UnresolvedCall();
        goto B17;

    B42:
        // cmp w0, w8
        if (ArmCondition.EQ) goto B52;
        // cmp w0, w8
        if (ArmCondition.NE) goto B58;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B58;
        if (x0 == 0) goto B670;
        UnresolvedCall();
        goto B17;

    B47:
        System.String.op_Equality(/* … */);
        goto B49;

    B48:
        System.String.op_Equality(/* … */);

    B49:
        if ((w0 & (1UL << 0)) != 0) goto B17;
        goto B58;

    B51:
        System.String.op_Equality(/* … */);
        goto B58;

    B52:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B58;
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiItemModel>(/* … */);
        if (x19 == 0) goto B671;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B63;
        // cmp w8, #2
        if (ArmCondition.NE) goto B65;
        if (x0 == 0) goto B702;
        UnresolvedCall();
        goto B17;

    B58:
        if (x0 == 0) goto B612;
        UnresolvedCall();
        goto B17;

    B60:
        // cmp w8, #3
        if (ArmCondition.NE) goto B70;
        if (x0 == 0) goto B711;
        UnresolvedCall();
        goto B17;

    B63:
        if (x0 == 0) goto B703;
        UnresolvedCall();
        goto B17;

    B65:
        if (x0 == 0) goto B701;
        UnresolvedCall();
        goto B17;

    B67:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B76;
        if ((w8 & (1UL << 0)) == 0) goto B77;
        goto B78;

    B70:
        if (x26 == 0) goto B710;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B709;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x0 == 0) goto B722;
        UnresolvedCall();
        if (x0 == 0) goto B721;
        UnresolvedCall();
        goto B17;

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

    B83:
        if (x20 == 0) goto B273;
        // cmp w8, #1
        if (ArmCondition.LT) goto B273;
        goto B89;

    B86:
        if (w8 == 0) goto B180;

    B87:
        CP.LogUtility.LogError(/* … */);

    B88:
        // cmp w27, w8
        if (ArmCondition.GE) goto B273;

    B89:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B602;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B95;
        if (w8 == 0) goto B105;
        if (w8 == 0) goto B106;

    B93:
        if (x22 != 0) goto B110;
        goto B107;

    B95:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B100;
        if (w8 == 0) goto B128;
        if (w8 == 0) goto B129;

    B98:
        if (x22 != 0) goto B133;
        goto B130;

    B100:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B113;
        if (w8 == 0) goto B141;
        if (w8 == 0) goto B142;

    B103:
        if (x22 != 0) goto B146;
        goto B143;

    B105:
        UnresolvedCall();
        if (w8 != 0) goto B93;

    B106:
        UnresolvedCall();
        if (x22 != 0) goto B110;

    B107:
        if (w9 != 0) goto B109;
        UnresolvedCall();

    B109:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B110:
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B88;
        if (x26 == 0) goto B634;
        UnresolvedCall();
        goto B88;

    B113:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B136;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B664;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        if (x0 == 0) goto B149;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B679;
        MasterDataManager.GetMasterEventStoryEpisode(/* … */);
        if (x0 == 0) goto B152;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B689;
        MasterDataManager.GetMasterEventStory(/* … */);
        if (x0 == 0) goto B171;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B699;
        MasterDataManager.GetMasterEvent(/* … */);
        if (x22 == 0) goto B700;
        UnresolvedCall();
        if (x8 == 0) goto B181;
        _ = MasterReleaseCondition.ReleaseConditionType;
        // cmp w0, #0x15
        if (ArmCondition.NE) goto B201;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x24 == 0) goto B717;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B238;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B239;
        goto B240;

    B128:
        UnresolvedCall();
        if (w8 != 0) goto B98;

    B129:
        UnresolvedCall();
        if (x22 != 0) goto B133;

    B130:
        if (w9 != 0) goto B132;
        UnresolvedCall();

    B132:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B133:
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B88;
        if (x0 == 0) goto B652;
        UnresolvedCall();
        goto B88;

    B136:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B88;
        if (w8 == 0) goto B155;
        if (w8 == 0) goto B156;

    B139:
        if (x22 != 0) goto B160;
        goto B157;

    B141:
        UnresolvedCall();
        if (w8 != 0) goto B103;

    B142:
        UnresolvedCall();
        if (x22 != 0) goto B146;

    B143:
        if (w9 != 0) goto B145;
        UnresolvedCall();

    B145:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B146:
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B88;
        if (x0 == 0) goto B665;
        UnresolvedCall();
        goto B88;

    B149:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B174;
        if ((w8 & (1UL << 0)) == 0) goto B175;
        goto B176;

    B152:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B192;
        if ((w8 & (1UL << 0)) == 0) goto B193;
        goto B194;

    B155:
        UnresolvedCall();
        if (w8 != 0) goto B139;

    B156:
        UnresolvedCall();
        if (x22 != 0) goto B160;

    B157:
        if (w9 != 0) goto B159;
        UnresolvedCall();

    B159:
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
        if (x19 == 0) goto B712;
        if (x0 == 0) goto B713;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x0 == 0) goto B714;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B88;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B723;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x0 == 0) goto B724;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B88;
        if (x0 == 0) goto B728;
        UnresolvedCall();
        goto B88;

    B171:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B223;
        if ((w8 & (1UL << 0)) == 0) goto B224;
        goto B225;

    B174:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B176;

    B175:
        UnresolvedCall();

    B176:
        if (w8 != 0) goto B178;
        UnresolvedCall();

    B178:
        if ((w8 & (1UL << 0)) != 0) goto B86;
        UnresolvedCall();
        goto B86;

    B180:
        UnresolvedCall();
        goto B87;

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
        if (x0 == 0) goto B725;
        MasterDataManager.GetMasterWorldBloomAll(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B205;
        UnresolvedCall();

    B205:
        if (x24 != 0) goto B209;
        if (w9 != 0) goto B208;
        UnresolvedCall();

    B208:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B209:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B726;
        if (x9 == 0) goto B727;
        if (w8 != 0) goto B213;
        UnresolvedCall();

    B213:
        if ((w8 & (1UL << 0)) != 0) goto B215;
        UnresolvedCall();

    B215:
        if (w8 != 0) goto B217;
        UnresolvedCall();

    B217:
        if ((w8 & (1UL << 0)) != 0) goto B219;
        UnresolvedCall();

    B219:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B715;
        _ = UnityEngine.Time.realtimeSinceStartup;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B715;
        // fcmp s0, s1
        System.Int64.Equals(/* … */);
        if (w0 == 0) goto B259;
        System.Int64.Equals(/* … */);
        goto B256;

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
        if (x8 == 0) goto B730;
        if (w8 != 0) goto B236;
        UnresolvedCall();

    B236:
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B88;
        goto B262;

    B238:
        if ((w9 & (1UL << 0)) != 0) goto B240;

    B239:
        UnresolvedCall();

    B240:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B718;
        MasterDataManager.GetMasterWorldBloomAll(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B719;
        if (x8 == 0) goto B720;
        if (x9 == 0) goto B716;
        if (w8 != 0) goto B246;
        UnresolvedCall();

    B246:
        if ((w8 & (1UL << 0)) != 0) goto B248;
        UnresolvedCall();

    B248:
        if (w8 != 0) goto B250;
        UnresolvedCall();

    B250:
        if ((w8 & (1UL << 0)) != 0) goto B252;
        UnresolvedCall();

    B252:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B708;
        _ = UnityEngine.Time.realtimeSinceStartup;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B708;
        // fcmp s0, s1
        System.Int64.Equals(/* … */);
        if (w0 == 0) goto B259;
        System.Int64.Equals(/* … */);

    B256:
        if ((w0 & (1UL << 0)) != 0) goto B260;
        // cmp x8, x20
        if (ArmCondition.GT) goto B88;
        goto B262;

    B259:
        // cmp x20, x19
        if (ArmCondition.GE) goto B261;

    B260:
        goto B88;

    B261:
        // cmp x8, x20
        if (ArmCondition.LE) goto B88;

    B262:
        if (w8 != 0) goto B264;
        UnresolvedCall();

    B264:
        if (w8 != 0) goto B266;
        UnresolvedCall();

    B266:
        if (x22 != 0) goto B270;
        if (w9 != 0) goto B269;
        UnresolvedCall();

    B269:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B270:
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B88;
        if (x0 == 0) goto B729;
        UnresolvedCall();
        goto B88;

    B273:
        if (x8 != 0) goto B278;
        if (w8 != 0) goto B276;
        UnresolvedCall();

    B276:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B682;
        ScreenManager.CreateChainDialogPlayer(/* … */);

    B278:
        if (w8 == 0) goto B281;
        if (x19 != 0) goto B285;
        goto B282;

    B281:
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
        if (x22 != 0) goto B292;
        goto B289;

    B288:
        UnresolvedCall();
        if (x22 != 0) goto B292;

    B289:
        if (w9 != 0) goto B291;
        UnresolvedCall();

    B291:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B292:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Except<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B295;
        if (x19 != 0) goto B299;
        goto B296;

    B295:
        UnresolvedCall();
        if (x19 != 0) goto B299;

    B296:
        if (w9 != 0) goto B298;
        UnresolvedCall();

    B298:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B299:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B302;
        if (x24 != 0) goto B306;
        goto B303;

    B302:
        UnresolvedCall();
        if (x24 != 0) goto B306;

    B303:
        if (w9 != 0) goto B305;
        UnresolvedCall();

    B305:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B306:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Except<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B657;
        if (x22 == 0) goto B658;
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
        if ((w0 & (1UL << 0)) == 0) goto B339;
        if (w8 != 0) goto B321;
        UnresolvedCall();

    B321:
        if ((w8 & (1UL << 0)) != 0) goto B323;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B323:
        if (x8 == 0) goto B683;
        ChainDialogPlayer.ChainSubWindowDialog<object>(/* … */);
        if (w8 != 0) goto B326;
        UnresolvedCall();

    B326:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B339;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x22 == 0) goto B683;
        CommonRewardSubWindowDialog.Setup(/* … */);
        goto B339;

    B329:
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B331;
        UnresolvedCall();

    B331:
        if ((w8 & (1UL << 0)) != 0) goto B333;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B333:
        if (x8 == 0) goto B666;
        ChainDialogPlayer.Chain1ButtonDialog<object>(/* … */);
        if (w8 != 0) goto B336;
        UnresolvedCall();

    B336:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B339;
        if (x25 == 0) goto B666;
        CommonRewardVerticalListDialog.Setup(/* … */);

    B339:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B343;
        if (w8 != 0) goto B342;
        UnresolvedCall();

    B342:
        UIUtility.ShowMysekaiGetResourceSubWindowDialog(/* … */);

    B343:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B347;
        if (w8 != 0) goto B346;
        UnresolvedCall();

    B346:
        UIUtility.ShowMysekaiGetResourceSubWindowDialog(/* … */);

    B347:
        if (x26 == 0) goto B660;
        // cmp w8, #1
        if (ArmCondition.LT) goto B362;
        // cmp w8, #5
        if (ArmCondition.LS) goto B356;
        if (x0 == 0) goto B684;
        ChainDialogPlayer.Chain1ButtonDialog<object>(/* … */);
        if (w8 != 0) goto B353;
        UnresolvedCall();

    B353:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B362;
        if (x22 == 0) goto B705;
        CommonRewardVerticalListDialog.Setup(/* … */);
        goto B362;

    B356:
        if (x0 == 0) goto B685;
        ChainDialogPlayer.ChainSubWindowDialog<object>(/* … */);
        if (w8 != 0) goto B359;
        UnresolvedCall();

    B359:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B362;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x22 == 0) goto B706;
        CommonRewardSubWindowDialog.Setup(/* … */);

    B362:
        if (x8 == 0) goto B661;
        // cmp w8, #1
        if (ArmCondition.LT) goto B370;
        if (x0 == 0) goto B668;
        ChainDialogPlayer.ChainSubWindowDialog<object>(/* … */);
        if (w8 != 0) goto B367;
        UnresolvedCall();

    B367:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B370;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x22 == 0) goto B686;
        CommonRewardSubWindowDialog.Setup(/* … */);

    B370:
        if (x23 == 0) goto B662;
        // cmp w8, #1
        if (ArmCondition.LT) goto B394;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x8 == 0) goto B389;

    B374:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B387;
        if ((w9 & (1UL << 0)) != 0) goto B378;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B379;
        goto B380;

    B378:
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
        if (x22 == 0) goto B617;
        HonorRewardSubWindowDialog.Setup(/* … */);
        goto B374;

    B387:

    B388:
        goto B391;

    B389:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B691;

    B391:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B669;
        // cmp w19, #0x44
        if (ArmCondition.EQ) goto B394;
        if (w19 != 0) goto B597;

    B394:
        if (x8 == 0) goto B663;
        // cmp w8, #1
        if (ArmCondition.LT) goto B433;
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
        CallConstructor<System.Object>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B403;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B404;
        goto B405;

    B403:
        if ((w9 & (1UL << 0)) != 0) goto B405;

    B404:
        UnresolvedCall();

    B405:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B599;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B600;
        if (x0 == 0) goto B598;
        MasterDataManager.GetMasterUnitStoryEpisode(/* … */);
        if (x0 == 0) goto B418;
        UnresolvedCall();
        if (x0 == 0) goto B611;
        if (x24 == 0) goto B412;
        UnresolvedCall();
        if (x0 == 0) goto B624;

    B412:
        if (w8 == 0) goto B609;
        UnresolvedCall();
        if (w8 != 0) goto B415;
        UnresolvedCall();

    B415:
        WordingManager.GetFormat(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x0 == 0) goto B608;
        ChainDialogPlayer.ChainSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B610;
        StoryUnlockDialog.Setup(/* … */);
        goto B399;

    B418:
        if (x8 == 0) goto B625;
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
        if (x0 != 0) goto B678;
        // cmp w19, #0x47
        if (ArmCondition.EQ) goto B433;
        if (w19 != 0) goto B597;

    B433:
        if (x20 == 0) goto B667;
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
        if ((w9 & (1UL << 0)) != 0) goto B442;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B443;
        goto B444;

    B442:
        if ((w9 & (1UL << 0)) != 0) goto B444;

    B443:
        UnresolvedCall();

    B444:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B603;
        if (x0 == 0) goto B604;
        MasterDataManager.GetMasterShopItem(/* … */);
        if (x0 == 0) goto B455;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B616;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B438;
        MasterResourceBox.IsExistDetails(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B438;
        if (x8 == 0) goto B632;
        if (w9 == 0) goto B651;
        if (x8 == 0) goto B632;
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

    B466:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B681;
        // cmp w20, #0x4b
        if (ArmCondition.EQ) goto B469;
        if (w20 != 0) goto B597;

    B469:
        if (x8 == 0) goto B677;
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
        CallConstructor<System.Object>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B478;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B479;
        goto B480;

    B478:
        if ((w9 & (1UL << 0)) != 0) goto B480;

    B479:
        UnresolvedCall();

    B480:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B606;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B607;
        if (x0 == 0) goto B605;
        MasterDataManager.GetMasterMusicDifficulty(/* … */);
        if (x0 == 0) goto B487;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x0 == 0) goto B623;
        ChainDialogPlayer.ChainSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B622;
        MusicDifficultyUnlockSubWindowDialog.Setup(/* … */);
        goto B474;

    B487:
        if (x8 == 0) goto B633;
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

    B499:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B688;
        // cmp w19, #0x51
        if (ArmCondition.EQ) goto B502;
        if (w19 != 0) goto B597;

    B502:
        if (x8 == 0) goto B680;
        // cmp w8, #1
        if (ArmCondition.LT) goto B560;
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
        CallConstructor<System.Object>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B511;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B512;
        goto B513;

    B511:
        if ((w9 & (1UL << 0)) != 0) goto B513;

    B512:
        UnresolvedCall();

    B513:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B613;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B614;
        if (x0 == 0) goto B615;
        MasterDataManager.GetMasterEventStoryEpisode(/* … */);
        if (x0 == 0) goto B532;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B627;
        MasterDataManager.GetMasterEventStory(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B628;
        if (x0 == 0) goto B626;
        MasterDataManager.GetMasterEvent(/* … */);
        if (x0 == 0) goto B629;
        MasterEvent.IsWorldBloomEvent(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B536;
        WorldBloomChapterUtility.GetChapterEpisodeTitle(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B647;
        if (x24 == 0) goto B525;
        UnresolvedCall();
        if (x0 == 0) goto B655;

    B525:
        if (w8 == 0) goto B648;
        UnresolvedCall();
        if (x24 == 0) goto B528;
        UnresolvedCall();
        if (x0 == 0) goto B653;

    B528:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B645;
        UnresolvedCall();
        if (w8 != 0) goto B531;
        UnresolvedCall();

    B531:
        WordingManager.GetFormat(/* … */);
        goto B546;

    B532:
        if (x8 == 0) goto B644;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B549;
        if ((w8 & (1UL << 0)) == 0) goto B550;
        goto B551;

    B536:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B646;
        if (x0 == 0) goto B539;
        UnresolvedCall();
        if (x0 == 0) goto B656;

    B539:
        if (w8 == 0) goto B649;
        UnresolvedCall();
        if (x24 == 0) goto B542;
        UnresolvedCall();
        if (x0 == 0) goto B654;

    B542:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B650;
        UnresolvedCall();
        if (w8 != 0) goto B545;
        UnresolvedCall();

    B545:
        WordingManager.GetFormat(/* … */);

    B546:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x0 == 0) goto B630;
        ChainDialogPlayer.ChainSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B631;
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

    B557:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B690;
        // cmp w19, #0x55
        if (ArmCondition.EQ) goto B560;
        if (w19 != 0) goto B597;

    B560:
        if (x8 == 0) goto B687;
        // cmp w8, #1
        if (ArmCondition.LT) goto B594;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B563:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B590;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B567;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B568;
        goto B569;

    B567:
        if ((w9 & (1UL << 0)) != 0) goto B569;

    B568:
        UnresolvedCall();

    B569:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B618;
        UnresolvedCall();
        if (x8 == 0) goto B619;
        if (x19 == 0) goto B620;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B580;
        if (w8 != 0) goto B575;
        UnresolvedCall();

    B575:
        if ((w8 & (1UL << 0)) != 0) goto B577;
        UnresolvedCall();
        UnresolvedCall();

    B577:
        if (x26 == 0) goto B621;
        UnresolvedCall();
        CallConstructor<PutTopicAPI>(/* … */);
        _ = APIExecutor.Instance;
        if (x0 == 0) goto B621;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        goto B563;

    B580:
        if (x26 == 0) goto B635;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B636;
        if (x0 == 0) goto B637;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        if (x0 == 0) goto B638;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x0 == 0) goto B639;
        ChainDialogPlayer.ChainSubWindowDialog<object>(/* … */);
        if (x9 == 0) goto B640;
        if (w8 == 0) goto B642;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B643;
        if (x0 == 0) goto B641;
        InGameCutInCharacterUnlockDialog.Setup(/* … */);
        goto B563;

    B590:

    B591:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B698;
        // cmp w19, #0x5b
        if (ArmCondition.EQ) goto B594;
        if (w19 != 0) goto B597;

    B594:
        if ((w8 & (1UL << 0)) == 0) goto B597;
        if (x0 == 0) goto B707;
        ChainDialogPlayer.Play(/* … */);

    B597:
        return Result();

    B598:
        UnresolvedCall();
        goto B1150;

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

    B623:
        UnresolvedCall();
        goto B1150;

    B624:
        UnresolvedCall();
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

    B680:
        UnresolvedCall();
        goto B1150;

    B681:
        UnresolvedCall();
        goto B1150;

    B682:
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

    B698:
        UnresolvedCall();
        goto B1150;

    B699:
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
        goto B1092;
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
        goto B1131;
        goto B929;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1092;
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
        goto B929;
        goto B929;
        goto B929;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;

    B913:
        goto B1144;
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

    B929:
        goto B1144;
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
        goto B1065;
        goto B1065;
        goto B1065;
        goto B1051;
        goto B1051;
        goto B1051;
        goto B1051;
        goto B1051;
        goto B1051;
        goto B1051;
        goto B1051;
        goto B1051;
        goto B1051;
        goto B1051;
        goto B1051;
        goto B1051;
        goto B1051;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;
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
        goto B1065;
        goto B1065;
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
        goto B1105;
        goto B1105;
        goto B1105;
        goto B1131;
        goto B1081;
        goto B1081;
        goto B1081;
        goto B1081;
        goto B1108;
        goto B1051;
        goto B1051;
        goto B1051;
        goto B1051;
        goto B1051;
        goto B1092;
        goto B1092;

    B1051:
        goto B1109;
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
        goto B1117;
        goto B1131;
        goto B1131;
        goto B1116;
        goto B1116;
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
        goto B1134;
        goto B1133;
        goto B1133;
        goto B1108;
        goto B1092;
        goto B1092;
        goto B1092;
        goto B1097;
        goto B1097;
        goto B1097;
        goto B1097;

    B1092:
        goto B1122;
        goto B1131;
        goto B1131;
        goto B1131;
        goto B1131;

    B1097:
        goto B1127;
        goto B1126;
        goto B1116;
        goto B1105;
        goto B1105;
        goto B1105;
        goto B1105;
        goto B1105;

    B1105:
        goto B1140;
        goto B1108;
        goto B1139;

    B1108:

    B1109:
        // cmp w19, #1
        if (ArmCondition.NE) goto B1112;
        UnresolvedCall();
        UnresolvedCall();
        goto B591;

    B1112:
        UnresolvedCall();
        goto B1144;
        goto B1139;
        goto B1139;
        goto B1133;

    B1116:

    B1117:
        // cmp w19, #1
        if (ArmCondition.NE) goto B1120;
        UnresolvedCall();
        UnresolvedCall();
        goto B557;

    B1120:
        UnresolvedCall();
        goto B1144;

    B1121:

    B1122:
        // cmp w19, #1
        if (ArmCondition.NE) goto B1125;
        UnresolvedCall();
        UnresolvedCall();
        goto B388;

    B1125:
        UnresolvedCall();
        goto B1144;

    B1126:

    B1127:
        // cmp w19, #1
        if (ArmCondition.NE) goto B1130;
        UnresolvedCall();
        UnresolvedCall();
        goto B466;

    B1130:
        UnresolvedCall();
        goto B1144;

    B1131:
        goto B1144;
        goto B1139;

    B1133:

    B1134:
        // cmp w19, #1
        if (ArmCondition.NE) goto B1137;
        UnresolvedCall();
        UnresolvedCall();
        goto B499;

    B1137:
        UnresolvedCall();
        goto B1144;
        goto B1139;

    B1139:

    B1140:
        // cmp w19, #1
        if (ArmCondition.NE) goto B1143;
        UnresolvedCall();
        UnresolvedCall();
        goto B430;

    B1143:
        UnresolvedCall();

    B1144:
        // cmp w19, #1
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
        goto B597;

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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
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
        if ((w9 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B12:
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
        if ((w9 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B21:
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
        if ((w9 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B17:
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
        if (w9 == 0) goto B11;
        if (w8 != 0) goto B24;
        if (x0 == 0) goto B25;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B25;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s8, s2
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 == 0) goto B17;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;
        goto B24;

    B11:
        if (w8 == 0) goto B24;
        if (x0 == 0) goto B25;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B25;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s8, s3
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;
        goto B24;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B24;

    B18:
        if (x0 != 0) goto B22;
        goto B25;

    B20:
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

    // Generated implementations without a unique parent method: 18.
}
