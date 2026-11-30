// Sekai.TutorialUtility
namespace Sekai;

class TutorialUtility
{
    public TutorialUtility()
    {
        TailCall(System.Object..ctor);
    }

    public static UIPartsTutorialCursor CreateTutorialCursor(DisplayLayerType displayLayer, Vector3 worldPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.GetLayerObject(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.GameObject.transform;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B9;
        UnityEngine.Transform.set_position(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    public static bool IsUnreadRuleSlideTopic(string type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        UserDataManager.GetUnreadRuleSlideTopics(/* … */);
        if (x0 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x24 == 0) goto B13;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterRuleSlide(/* … */);
        if (x0 == 0) goto B13;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        // cmp w21, w8
        if (ArmCondition.LT) goto B6;

    B11:
        return Result();

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    public static void PlayStory(string scenarioId, Action onStart, Action onFinished)
    {
        // Generated implementations: 2, 24 bytes total.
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
        if (x19 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleNames.GetTutorialStoryVoiceBundleName(/* … */);
        ScenarioUtility.PlayScenario(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    public static void ShowTutorialGuideByNavigationType(TutorialManager.NavigatinType navigatinType, GameObject obj, Vector2 balloonPositionOffset, Action onFinished)
    {
        // Generated implementations: 1, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x21 == 0) goto B12;
        UnresolvedCall();
        UnityEngine.Resources.Load(/* … */);
        if (x0 == 0) goto B10;
        // cmp x9, x8
        if (w8 != 0) goto B6;

    B5:
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        ScreenManager.GetLayerObject(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.GameObject.transform;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B12;
        TailCall(Sekai.TutorialGuide.Setup);

    B10:
        if (w8 != 0) goto B6;
        goto B5;

    B12:
        UnresolvedCall();
    }

    public static void ShowTutorialSlide(string bundleName, Action onFinished)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        TutorialUtility.ShowTutorialSlideDialog(/* … */);
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x21 == 0) goto B8;
        TailCall(Sekai.TutorialSlideDialog.Setup);

    B5:
        UnresolvedCall();
        TutorialUtility.ShowTutorialSlideDialog(/* … */);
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

    public static bool ShowTutorialSlideByType(string slideType, Action onFinished, bool ignoreTopic = false)
    {
        // Generated implementations: 2, 212 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B33;
        UnresolvedCall();
        if (w21 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        MasterDataManager.GetMasterRuleSlideByType(/* … */);
        TutorialUtility.ShowTutorialSlideDialog(/* … */);
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;
        goto B21;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        UserDataManager.GetUnreadRuleSlideTopics(/* … */);
        if (x0 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;

    B12:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B33;
        UnresolvedCall();
        // cmp x24, x8
        if (ArmCondition.HS) goto B34;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        MasterDataManager.GetMasterRuleSlide(/* … */);
        if (x0 == 0) goto B33;
        System.String.op_Equality(/* … */);
        if (w0 != 0) goto B27;
        // cmp x24, x8
        if (ArmCondition.LT) goto B12;

    B19:
        goto B26;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B21:
        if (x21 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B33;

    B24:
        TutorialSlideDialog.Setup(/* … */);

    B25:

    B26:
        return Result();

    B27:
        TutorialUtility.ShowTutorialSlideDialog(/* … */);
        if (w8 == 0) goto B30;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;
        goto B31;

    B30:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B31:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B33;
        goto B24;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
    }

    private static TutorialSlideDialog ShowTutorialSlideDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.Show2ButtonDialog<object>);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

}
