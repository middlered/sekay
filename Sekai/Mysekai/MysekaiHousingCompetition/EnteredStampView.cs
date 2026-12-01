// Sekai.Mysekai.MysekaiHousingCompetition.EnteredStampView
namespace Sekai.Mysekai.MysekaiHousingCompetition;

class EnteredStampView
{
    static EnteredStampView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public EnteredStampView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if (x8 == 0) goto B5;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B3;
        return;

    B3:
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.UITextureLoader.Unload);

    B5:
        UnresolvedCall();
    }

    public void InitializeAnimation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x19 == 0) goto B6;

    B3:
        TailCall(UnityEngine.Animator.Play);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x19 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if (x8 == 0) goto B5;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B3;
        return;

    B3:
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.UITextureLoader.Unload);

    B5:
        UnresolvedCall();
    }

    private void OnDisable()
    {
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose);
    }

    public UniTask PlayAnimationAsync()
    {
        // Async MoveNext: 1356 bytes, 89 blocks, 38 conditional branches.
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Animator.Play x1
        // Generated implementations: 2, 1368 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void RefreshIconSetting(int hashCode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        ColorUtility.GetPlayerColorList(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x22 == 0) goto B20;
        // cmp w21, #0
        // cmp w8, w9
        if (ArmCondition.HS) goto B21;
        if (x20 == 0) goto B20;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Random>(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B20;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B20;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x20 == 0) goto B20;
        CallIndirect(x9);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B20;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        _ = UnityEngine.UI.Graphic.rectTransform;
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x19 == 0) goto B20;
        TailCall(UnityEngine.Transform.set_rotation);

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
    }

    public void Setup(int hashCode)
    {
        Mysekai.MysekaiHousingCompetition.EnteredStampView.SetupIcon(/* … */);
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.EnteredStampView.RefreshIconSetting);
    }

    public void SetupEmpty()
    {
        if (x0 == 0) goto B6;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B6;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B6;
        TailCall(Sekai.UI.UITextureLoader.Unload);

    B6:
        UnresolvedCall();
    }

    private void SetupIcon()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B18;
        System.String.Equals(/* … */);
        if (w0 == 0) goto B10;
        if (x8 == 0) goto B18;
        if (w9 == 0) goto B21;
        System.String.Equals(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B21:
        UnresolvedCall();
        System.String.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (x8 == 0) goto B18;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        if (x0 == 0) goto B18;
        UI.UITextureLoader.Unload(/* … */);

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x19 == 0) goto B18;
        TailCall(Sekai.UI.UITextureLoader.Load);

    B18:
        UnresolvedCall();
    }

    private void UnloadIcon()
    {
        if (x8 == 0) goto B5;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B3;
        return;

    B3:
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.UITextureLoader.Unload);

    B5:
        UnresolvedCall();
    }

}
