// Sekai.AnotherVocalShopResultDialog
namespace Sekai;

class AnotherVocalShopResultDialog
{
    public AnotherVocalShopResultDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    private void OnClick()
    {
        CP.Extensions.StringExtensions.ChangeNonBreakingSpace(/* … */);
        if (x19 == 0) goto B2;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Setup);

    B2:
        UnresolvedCall();
    }

    private void OnFinishLoadTexture(AssetManager.BundleElement element)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        // cmp w8, #8
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B9;
        if (x8 == 0) goto B8;
        // cmp x10, x9
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B7:
        return;

    B8:
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B9:
        UnresolvedCall();
    }

    public void SetupMusic(AnotherVocalShopCell cellData)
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

    B2:
        if (x0 == 0) goto B27;
        UI.UIPartsCommonBalloon.Initialize(/* … */);
        if (x20 == 0) goto B27;
        _ = UI.AnotherVocalShopCell.ImageTexture;
        if (x21 == 0) goto B27;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B27;
        _ = MasterMusicModel.Title;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        SoundManager.PlaySEOneShot(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if ((w9 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B36:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x21 == 0) goto B24;
        _ = MasterMusicVocalCharacterModel.CharacterId;
        if (x20 == 0) goto B25;
        UIPartsCharacterIcon.Setup(/* … */);
        goto B13;

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B23:
        return;

    B24:
        UnresolvedCall();
        goto B26;

    B25:
        UnresolvedCall();

    B26:

    B27:
        UnresolvedCall();
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;

    B37:
        // cmp w1, #1
        if (ArmCondition.NE) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B23;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
