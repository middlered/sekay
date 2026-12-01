// Sekai.CustomProfile.PreviewCardState
namespace Sekai.CustomProfile;

class PreviewCardState
{
    public PreviewCardState(ScreenLayerCustomProfileCardEditor owner)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public void OnEnter()
    {
        // Async MoveNext: 1212 bytes, 92 blocks, 29 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.CustomProfile.PreviewScreen.Show x1
        // Async call: Sekai.CustomProfile.ProfileCardView.GetContentOf x1
        // Async call: Sekai.CustomProfile.ProfileCardView.RebuildContentData x1
        // Async call: Sekai.CustomProfile.ProfileCardView.get_ContentCount x1
        // Async call: Sekai.CustomProfile.ProfileCardView.get_RectTransform x2
        // Async call: Sekai.CustomProfile.ProfileContentViewBase.get_IsValid x1
        // Async call: Sekai.CustomProfile.ScreenLayerCustomProfileCardEditor.DuplicateProfileCardView x1
        // Async call: Sekai.CustomProfile.ScreenLayerCustomProfileCardEditor.PushBackButtonCallback x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x2
        // Async call: UnityEngine.RectTransform.set_anchoredPosition x1
        // Async call: UnityEngine.Transform.set_localScale x1
        // Generated implementations: 3, 1256 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        CustomProfile.PreviewScreen.Hide(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        return;
    }

}
