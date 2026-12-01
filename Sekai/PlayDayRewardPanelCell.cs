// Sekai.PlayDayRewardPanelCell
namespace Sekai;

class PlayDayRewardPanelCell
{
    public PlayDayRewardPanelCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void HideRewardInfoButton()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B5:
        UnresolvedCall();
    }

    public UniTask Play()
    {
        // Async MoveNext: 1012 bytes, 66 blocks, 27 conditional branches.
        // Async call: Sekai.UI.UIPartsGetStamp.Play x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1024 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SetNext(bool flag)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void SetOnClickRewardInfoButton(Action onClick)
    {
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    public void SetReceive()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        return;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.UIPartsThumbnail.set_Enabled);

    B8:
        UnresolvedCall();
    }

    public void Setup(MasterChallengeLivePlayDayReward[] rewards)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B26;
        UI.CustomButton.SetActive(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B26;
        if (w8 == 0) goto B27;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x22 == 0) goto B26;
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B26;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B26;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B20;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.GT) goto B20;
        if (x8 == 0) goto B26;
        if (w9 == 0) goto B27;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        UnresolvedCall();

    B20:
        if (x0 == 0) goto B26;
        // cmp w20, #1
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B26;
        // cmp w20, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        // cmp w20, #1
        ColorUtility.Create(/* … */);
        if (x19 == 0) goto B26;
        TailJumpIndirect(x2);

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
    }

    public void SkipAnimation()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.UIPartsGetStamp.Skip);

    B5:
        UnresolvedCall();
    }

}
