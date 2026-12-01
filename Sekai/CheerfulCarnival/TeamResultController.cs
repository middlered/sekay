// Sekai.CheerfulCarnival.TeamResultController
namespace Sekai.CheerfulCarnival;

class TeamResultController
{
    public TeamResultController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void AnimationSkip()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B26;

    B4:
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
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;

    B6:
        if (x0 == 0) goto B31;
        UnityEngine.Animator.GetCurrentAnimatorClipInfo(/* … */);
        if (x0 == 0) goto B26;
        if (w8 == 0) goto B32;
        _ = UnityEngine.AnimatorClipInfo.clip;
        if (x0 == 0) goto B31;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B31;
        UnityEngine.Animator.Play(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        SoundManager.Stop(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B27;

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;

    B16:
        SoundManager.PlaySEOneShot(/* … */);

    B17:
        if (x0 == 0) goto B19;
        CallIndirect(x9);

    B19:
        if (x0 == 0) goto B21;
        CallIndirect(x9);

    B21:
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        TailCall(UnityEngine.GameObject.SetActive);

    B26:
        return;

    B27:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B17;

    B29:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        goto B16;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
    }

    public void CacheTeamFlagTexture(Dictionary<int, Texture2D> teamFlagTex)
    {
        TailCall(Unresolved);
    }

    public void ClearRegisteredData()
    {
        UnresolvedCall();
        UnresolvedCall();
        return;
    }

    public void DeactivateContents()
    {
        TailCall(Sekai.CheerfulCarnival.TeamResultController.InitializeView);
    }

    private void EnableScreenButtonAfterSec(float sec)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<CP.Tween.Callback>(/* … */);
        UnresolvedCall();
        CallConstructor<CP.DelayCall>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B4;
        TailJumpIndirect(x2);

    B4:
        UnresolvedCall();
    }

    private void EnableSkipButtonForSec(float sec)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Tween.Callback>(/* … */);
        UnresolvedCall();
        CallConstructor<CP.DelayCall>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B6;
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();
    }

    private void InitializeView()
    {
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        ColorFader.PlayAlpha(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B19;
        TailCall(UnityEngine.GameObject.SetActive);

    B19:
        UnresolvedCall();
    }

    public void PlayAnimation()
    {
        // Generated implementations: 8, 1412 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B50;
        UnresolvedCall();
        _ = CheerfulCarnival.TeamResultController.NewestResultRewardData;
        if (x0 == 0) goto B50;
        _ = CheerfulCarnival.MasterCheerfulCarnivalResultReward.TermType;
        _ = CheerfulCarnival.MasterCheerfulCarnivalResultReward.ResultType;
        // cmp w0, #1
        // cmp w21, #2
        if (ArmCondition.EQ) goto B9;
        // cmp w21, #1
        if (ArmCondition.EQ) goto B14;
        if (w21 != 0) goto B49;
        if (x0 != 0) goto B15;
        goto B50;

    B14:
        if (x0 == 0) goto B50;

    B15:
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B50;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B50;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B50;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B50;
        // cmp w9, #0
        UnityEngine.Animator.CrossFade(/* … */);
        UnresolvedCall();
        CheerfulCarnival.TeamResultController.EnableScreenButtonAfterSec(/* … */);
        CheerfulCarnival.TeamResultController.EnableSkipButtonForSec(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B50;
        SoundManager.PlaySE(/* … */);
        goto B49;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        DG.Tweening.DOTween.Sequence(/* … */);
        if (w8 == 0) goto B21;
        if (x23 != 0) goto B25;
        goto B22;

    B21:
        UnresolvedCall();
        if (x23 != 0) goto B25;

    B22:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B25:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B28;
        if (x23 != 0) goto B32;
        goto B29;

    B28:
        UnresolvedCall();
        if (x23 != 0) goto B32;

    B29:
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B32:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B36;
        if (x23 == 0) goto B37;

    B34:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x26 != 0) goto B40;
        goto B50;

    B36:
        UnresolvedCall();
        if (x23 != 0) goto B34;

    B37:
        if (w9 != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x26 == 0) goto B50;

    B40:
        if (x8 == 0) goto B50;
        // cmp w9, w8
        if (x0 == 0) goto B50;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B50;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B50;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B50;
        _ = UnityEngine.Transform.localPosition;
        _ = UnityEngine.Transform.localPosition;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B50;
        FillNumber.Setup(/* … */);
        if (x0 == 0) goto B50;
        FillNumber.Setup(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);
        if (x0 == 0) goto B50;
        _ = UnityEngine.GameObject.transform;
        DG.Tweening.ShortcutExtensions.DOLocalMoveY(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendCallback(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        DG.Tweening.TweenExtensions.Play<object>(/* … */);

    B49:
        return;

    B50:
        UnresolvedCall();
    }

    public void Setup(MasterEvent eventData)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        CheerfulCarnival.TeamResultController.InitializeView(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        EventUtility.TryGetCheerfulCarnivalSummaryFrom(/* … */);
        if (w0 == 0) goto B37;
        EventUtility.GetOwnCheerfulCarnivalTeamId(/* … */);
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B38;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B38;
        if (x0 == 0) goto B38;
        MasterDataManager.GetCheerfulCarnivalTeam(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B38;
        if (x21 == 0) goto B38;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B38;
        if (x22 == 0) goto B38;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B38;
        ColorFader.PlayAlpha(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B38;
        if (x25 == 0) goto B38;
        CallIndirect(x9);
        if (x24 == 0) goto B38;
        CallIndirect(x9);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B38;
        if (x25 == 0) goto B38;
        CallIndirect(x9);
        if (x24 == 0) goto B38;
        CallIndirect(x9);
        if (x0 == 0) goto B38;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B38;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B38;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B38;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        _ = CheerfulCarnival.TeamResultController.NewestResultRewardData;
        if (x0 == 0) goto B37;
        _ = CheerfulCarnival.MasterCheerfulCarnivalResultReward.TermType;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B39;
        if (w0 != 0) goto B37;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        TimeUtility.TimestampToDateString(/* … */);
        if (x8 == 0) goto B38;
        goto B35;

    B39:
        if (w9 != 0) goto B41;
        UnresolvedCall();

    B41:
        TimeUtility.TimestampToDateString(/* … */);
        if (x8 == 0) goto B38;

    B35:
        TimeUtility.TimestampToDateString(/* … */);
        System.String.Format(/* … */);
        if (x20 == 0) goto B38;
        CallIndirect(x9);

    B37:
        return;

    B38:
        UnresolvedCall();
    }

    private void Start()
    {
        TailCall(Sekai.CheerfulCarnival.TeamResultController.InitializeView);
    }

    public bool get_HasResultRewardData()
    {
        return Result();
    }

    public MasterCheerfulCarnivalResultReward get_NewestResultRewardData()
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B10:
        return Result();
    }

    public Button.ButtonClickedEvent get_OnSelectedScreenButton()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public Button.ButtonClickedEvent get_OnSelectedSkipButton()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public MasterCheerfulCarnivalResultReward[] get_ResultRewardDatas()
    {
        return Result();
    }

    public GetUserTeamPointResponce.Data[] get_TeamPointDatas()
    {
        return Result();
    }

    public void set_ResultRewardDatas(MasterCheerfulCarnivalResultReward[] value)
    {
        if (x1 == 0) goto B4;
        if (x8 == 0) goto B3;
        UnresolvedCall();

    B3:
        return;

    B4:
        return;
    }

    public void set_TeamPointDatas(GetUserTeamPointResponce.Data[] value)
    {
        TailCall(Unresolved);
    }

}
