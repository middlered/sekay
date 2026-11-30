// Sekai.Mysekai.SiteNameGroupView
namespace Sekai.Mysekai;

class SiteNameGroupView
{
    public SiteNameGroupView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnChangeSite(MasterMysekaiSite site, Func<UniTask> onChangeSite)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Mysekai.MysekaiUtility.ChangeSiteProcessAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B6:
        UnresolvedCall();
    }

    private void OnClickNameButton(int resourceId, string resourceType, int index, MasterMysekaiSite site, Func<UniTask> onChangeSite)
    {
        if (x4 == 0) goto B7;
        Mysekai.SiteMapUtility.IsReleasedMysekaiSite(/* … */);
        if (w0 == 0) goto B5;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B7;
        // cmp w8, w9
        if (ArmCondition.NE) goto B6;
        return;

    B5:
        TailCall(Sekai.Mysekai.SiteNameGroupView.ShowLockedInfoBalloon);

    B6:
        Mysekai.SiteNameGroupView.ShowLockedInfoBalloon(/* … */);
        TailCall(Sekai.Mysekai.SiteNameGroupView.ShowSiteChangeDialog);

    B7:
        UnresolvedCall();
    }

    public void Setup(int resourceId, string resourceType, List<int> mysekaiSiteIds, Func<UniTask> onChangeSite)
    {
        // Generated implementations: 2, 156 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B57;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B57;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B6:
        if (x0 == 0) goto B57;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B57;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B6;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x22 != 0) goto B15;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B57;
        if (x0 == 0) goto B51;
        goto B49;

    B18:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B49;
        goto B57;

    B20:
        if (x9 == 0) goto B57;
        // cmp x24, x10
        if (ArmCondition.HS) goto B56;
        // cmp x24, x8
        if (ArmCondition.GE) goto B30;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B57;
        UnresolvedCall();
        // cmp x24, x8
        if (ArmCondition.HS) goto B56;
        UnresolvedCall();
        if (x8 == 0) goto B57;
        Mysekai.SiteMapUtility.IsReleasedMysekaiSite(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        if (x25 == 0) goto B57;
        UI.UIPartsCommonBalloon.Hide(/* … */);
        if (x22 != 0) goto B43;
        goto B57;

    B30:
        if (x22 == 0) goto B57;
        _ = UnityEngine.Component.gameObject;
        if (x0 != 0) goto B18;
        goto B57;

    B33:
        if (x8 == 0) goto B57;
        Mysekai.SiteMapUtility.GetMysekaiSiteReleaseRank(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x27 == 0) goto B57;
        if (x0 == 0) goto B37;
        UnresolvedCall();
        if (x0 == 0) goto B53;

    B37:
        if (w8 == 0) goto B56;
        UnresolvedCall();
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        WordingManager.GetFormat(/* … */);
        if (x25 == 0) goto B57;
        UI.UIPartsCommonBalloon.Setup(/* … */);
        if (x22 == 0) goto B57;
        UI.UIPartsCommonButton.RemoveTapEffect(/* … */);
        UI.UIPartsCommonBalloon.Hide(/* … */);

    B43:
        if (x8 == 0) goto B57;
        if (x0 == 0) goto B57;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B57;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B57;
        UI.UIPartsCommonButton.SetText(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UI.UIPartsCommonButton.RemoveAllAndAddListener(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B57;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B57;

    B49:
        // cmp x24, x9
        if (ArmCondition.LT) goto B20;
        goto B52;

    B51:
        // cmp w8, #1
        if (ArmCondition.GE) goto B54;

    B52:
        Mysekai.SiteNameGroupView.SetupTutorialButtonEnable(/* … */);
        return;

    B53:
        UnresolvedCall();
        UnresolvedCall();

    B54:
        if (x8 == 0) goto B57;
        if (w8 != 0) goto B57;

    B56:
        UnresolvedCall();

    B57:
        UnresolvedCall();
    }

    private void SetupTutorialButtonEnable()
    {
        if (w8 == 0) goto B3;
        if (w8 != 0) goto B4;
        goto B5;

    B3:
        UnresolvedCall();
        if (w8 == 0) goto B5;

    B4:
        _ = Mysekai.MysekaiMenuUIContent.TutorialEnableMap;
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B5:
        return;

    B6:
        if (x8 == 0) goto B22;
        goto B9;

    B8:
        if (x8 == 0) goto B22;

    B9:
        // cmp w21, w9
        if (ArmCondition.GE) goto B5;
        if (x20 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B8;
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x0 == 0) goto B22;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B22;
        UI.CustomButton.ShowCover(/* … */);
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.DestroyInTransform(/* … */);
        goto B8;

    B22:
        UnresolvedCall();
    }

    private void ShowLockedInfoBalloon(int index)
    {
        if (x8 == 0) goto B12;
        goto B10;

    B2:
        if (x20 == 0) goto B12;

    B3:
        UI.UIPartsCommonBalloon.Hide(/* … */);
        if (x8 != 0) goto B10;
        goto B12;

    B5:
        // cmp x22, x21
        if (ArmCondition.NE) goto B2;
        if (x20 == 0) goto B12;
        _ = UI.UIPartsCommonBalloon.IsHide;
        if (w0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        UI.UIPartsCommonBalloon.Show(/* … */);
        if (x8 == 0) goto B12;

    B10:
        // cmp x21, x9
        if (ArmCondition.LT) goto B5;
        return;

    B12:
        UnresolvedCall();
    }

    private void ShowSiteChangeDialog(int resourceId, string resourceType, MasterMysekaiSite site, Func<UniTask> onChangeSite)
    {
        // Generated implementations: 1, 140 bytes total.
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
        if (x24 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Mysekai.MysekaiUtility.IsDropMaterialSite(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B15;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        if (x21 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B17;

    B12:
        if (w8 == 0) goto B16;
        UnresolvedCall();
        if (x20 == 0) goto B15;
        // cmp w19, #0
        TailCall(Sekai.Common2ButtonDialog.SetWordingText);

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
    }

}
