// Sekai.MusicAchievementsCell
namespace Sekai;

class MusicAchievementsCell
{
    public MusicAchievementsCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    public void ClickCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B16;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B9;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B14;
        if (x8 == 0) goto B16;
        if (w9 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);

    B9:
        if (w8 != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B16;
        TailCall(Sekai.MusicRewardDialog.Setup);

    B14:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (w8 != 0) goto B11;
        goto B10;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

    public UniTask PlayAnimation(CancellationToken ct)
    {
        // Async MoveNext: 1100 bytes, 66 blocks, 27 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: Sekai.SoundManager.PlaySEOneShot x1
        // Async call: UnityEngine.Behaviour.set_enabled x1
        // Generated implementations: 2, 1112 bytes total.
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

    public void Setup(bool isOpen, int rId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        if (x0 == 0) goto B6;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B3:
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        UnresolvedCall();
    }

    public void Setup(string text, bool isOpen, int rId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        if (x0 == 0) goto B19;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B5:
        if (x0 == 0) goto B19;
        UI.CustomTextMesh.SetText(/* … */);
        // cmp w19, #0
        PaletteUtility.GetColor(/* … */);
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        if (w9 == 0) goto B23;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B24;
        goto B18;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B24:
        if (w9 == 0) goto B26;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B14:
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        TailCall(UnityEngine.GameObject.SetActive);

    B26:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    public bool get_IsOpen()
    {
        return Result();
    }

    public void set_IsOpen(bool value)
    {
        return;
    }

}
