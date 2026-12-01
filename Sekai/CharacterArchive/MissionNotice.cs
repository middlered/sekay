// Sekai.CharacterArchive.MissionNotice
namespace Sekai.CharacterArchive;

class MissionNotice
{
    public MissionNotice()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B5:
        UnresolvedCall();
    }

    public void Hide()
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #0
        // ccmp w8, #3, #4, ne
        if (ArmCondition.NE) goto B4;
        return;

    B4:
        if (x0 == 0) goto B6;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B6:
        if (x0 == 0) goto B8;
        UnityEngine.Transform.set_localPosition(/* … */);
        DG.Tweening.ShortcutExtensions.DOLocalMoveX(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    private void OnClick()
    {
        TailCall(Sekai.CharacterArchive.MissionNotice.Hide);
    }

    public void Setup(int characterId, CharacterMissionType missionType)
    {
        // Generated implementations: 2, 60 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B59;
        // cmp w21, #0x12
        if (ArmCondition.NE) goto B5;
        CharacterArchive.MissionNotice.Hide(/* … */);
        goto B56;

    B5:
        CharacterArchiveMissionUtility.GetCharacterMissions(/* … */);
        if (x0 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        goto B8;

    B7:

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Enum.ToString(/* … */);
        if (x21 == 0) goto B59;
        UserDataManager.GetCharacterMission(/* … */);
        if (x26 == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B59;
        MasterDataManager.GetCharacterMissionV2ParameterGroup(/* … */);
        if (w8 == 0) goto B15;
        if (x22 != 0) goto B19;
        goto B16;

    B14:
        goto B51;

    B15:
        UnresolvedCall();
        if (x22 != 0) goto B19;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B19:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B30;
        // cmp w9, #1
        if (ArmCondition.LT) goto B30;
        if (x20 == 0) goto B57;
        if (x8 == 0) goto B59;
        // cmp w9, #1
        // ccmp w22, w21, #0, ne
        if (ArmCondition.GT) goto B28;

    B25:
        if (x8 == 0) goto B59;
        // cmp w9, #0
        if (w9 == 0) goto B28;
        // cmp w22, w21
        if (ArmCondition.LE) goto B25;

    B28:
        if (x0 != 0) goto B31;
        goto B59;

    B30:
        if (x0 == 0) goto B59;

    B31:
        CallIndirect(x9);
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x23 == 0) goto B59;
        CallIndirect(x9);
        CharacterArchiveMissionUtility.ReplaceMissionSentence(/* … */);
        if (x23 == 0) goto B59;
        CallIndirect(x9);
        // cmp w21, w22
        if ((w8 & (1UL << 0)) != 0) goto B43;
        if (x0 == 0) goto B59;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B59;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        if (x21 == 0) goto B59;
        CallIndirect(x9);
        if (x0 == 0) goto B59;
        goto B61;

    B43:
        if (x0 == 0) goto B59;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B59;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        if (x21 == 0) goto B59;
        CallIndirect(x9);
        if (x0 == 0) goto B59;

    B61:
        CallIndirect(x9);

    B51:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x21 == 0) goto B59;
        UnresolvedCall();
        if (x0 == 0) goto B59;
        UIPartsItemThumbnail.Setup(/* … */);
        if (x0 == 0) goto B59;
        UIPartsThumbnail.SetQuantity(/* … */);
        if (x0 == 0) goto B59;
        UIPartsThumbnail.set_VisibleInnerText(/* … */);

    B56:
        return;

    B57:
        if (x8 == 0) goto B59;
        if (x0 != 0) goto B31;

    B59:
        UnresolvedCall();
    }

    public void Show()
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        if (x0 == 0) goto B8;
        UnityEngine.Transform.set_localPosition(/* … */);
        DG.Tweening.ShortcutExtensions.DOLocalMoveX(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(Unresolved);

    B12:
        return;

    B8:
        UnresolvedCall();
    }

    public UniTask ShowRoutine()
    {
        // Async MoveNext: 552 bytes, 26 blocks, 10 conditional branches.
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.MonoBehaviour.StartCoroutine x1
        // Async call: UnityEngine.MonoBehaviour.StopCoroutine x1
        // Generated implementations: 2, 564 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private IEnumerator ShowRoutineCore()
    {
        // Generated implementations: 6, 320 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public MissionNotice.ShowState get_State()
    {
        return Result();
    }

}
