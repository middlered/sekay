// Sekai.MultiLivePlayerDeckCardView
namespace Sekai;

class MultiLivePlayerDeckCardView
{
    public MultiLivePlayerDeckCardView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnFinishLoadAssetBundle(AssetManager.BundleElement element)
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

    B2:
        if (x20 == 0) goto B37;
        // cmp w8, #8
        if (ArmCondition.NE) goto B36;
        // cmp w8, #5
        if (ArmCondition.HI) goto B7;
        TailJumpIndirect(x10);
        goto B19;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B37;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B39;

    B10:
        if (w8 == 0) goto B38;
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        goto B20;
        goto B19;
        goto B19;
        goto B19;
        goto B19;

    B19:

    B20:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B37;
        if (x8 == 0) goto B37;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        AssetBundleNames.GetMemberCutOutName(/* … */);
        if (x21 == 0) goto B37;
        AssetManager.LoadAssetBundle(/* … */);
        if (x8 == 0) goto B37;
        if (x22 == 0) goto B31;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        AssetBundleNames.GetMemberCutoutFileName(/* … */);
        if (x21 != 0) goto B34;
        goto B37;

    B31:
        // cmp w8, #0
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        AssetBundleNames.GetMemberCutoutFileName(/* … */);
        if (x21 == 0) goto B37;

    B34:
        AssetBundleLoader.LoadResourceMultipleSprite(/* … */);
        if (x19 == 0) goto B37;
        UnityEngine.UI.Image.set_sprite(/* … */);

    B36:
        return;

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(CardDeckCutOutViewDataBase data, MultiLivePlayerDeckCardView.Size size)
    {
        TailCall(Sekai.MultiLivePlayerDeckCardView.Setup);
    }

    public void Setup(CardDeckCutOutViewDataBase data, MultiLivePlayerDeckCardView.Size size, bool isActiveAllParts)
    {
        TailCall(Sekai.MultiLivePlayerDeckCardView.Setup);
    }

    public void Setup(CardDeckCutOutViewDataBase data, MultiLivePlayerDeckCardView.Size size, bool isRarityActive, bool isParamActive, bool isAttributeActive, bool isMasterLvActive)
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

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B42;
        CardViewDataBase.ExistsCard(/* … */);
        if (x0 == 0) goto B42;
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w25, w0
        if (ArmCondition.EQ) goto B7;
        if (x0 == 0) goto B42;
        UnityEngine.GameObject.SetActive(/* … */);

    B7:
        if (x0 == 0) goto B42;
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w25, w0
        if (ArmCondition.NE) goto B11;
        if (x0 == 0) goto B42;
        UnityEngine.GameObject.SetActive(/* … */);

    B11:
        if (w25 == 0) goto B32;
        if (x8 == 0) goto B42;
        if (x8 == 0) goto B34;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B42;
        if (x8 == 0) goto B42;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        AssetBundleNames.GetMemberCutOutName(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B42;
        AssetManager.DownloadAssetBundle(/* … */);
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        WordingManager.Get(/* … */);
        if (x25 == 0) goto B42;
        System.Text.StringBuilder.Append(/* … */);
        if (x8 == 0) goto B42;
        // cmp w9, #9
        if (ArmCondition.GT) goto B25;
        System.Text.StringBuilder.Append(/* … */);
        if (x8 == 0) goto B42;

    B25:
        System.Text.StringBuilder.Append(/* … */);
        if (x8 == 0) goto B42;
        CallIndirect(x9);
        if (x24 == 0) goto B42;
        // cmp w28, #0
        UIPartsCardInfoView.Refresh(/* … */);
        if (x0 == 0) goto B42;
        UIPartsCardInfoView.SetActiveRarity(/* … */);
        if (x0 == 0) goto B42;
        UIPartsCardInfoView.SetActiveParamText(/* … */);
        if (x0 == 0) goto B42;
        UIPartsCardInfoView.SetActiveAttribute(/* … */);
        if (x0 == 0) goto B42;
        UIPartsCardInfoView.SetActiveMasterLv(/* … */);

    B32:

    B33:
        return;

    B34:
        UnresolvedCall();
        if (x8 == 0) goto B42;
        UnresolvedCall();
        if (x19 == 0) goto B42;
        if (x0 == 0) goto B38;
        UnresolvedCall();
        if (x0 == 0) goto B44;

    B38:
        if (w8 == 0) goto B43;
        UnresolvedCall();
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        CP.LogUtility.LogError(/* … */);
        goto B33;

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
    }

    public RectTransform get_CardTransform()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        // cmp x9, x8

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

}
