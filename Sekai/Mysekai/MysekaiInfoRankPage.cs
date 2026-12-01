// Sekai.Mysekai.MysekaiInfoRankPage
namespace Sekai.Mysekai;

class MysekaiInfoRankPage
{
    public MysekaiInfoRankPage()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(MysekaiInfoRankPageViewDataModel viewDataModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B22;
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B22;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.UIPartsMysekaiRankGauge.Setup(/* … */);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B22;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B22;
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B9:
        if (w8 == 0) goto B23;
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        WordingManager.GetFormat(/* … */);
        if (x21 == 0) goto B22;
        UI.CustomTextMesh.SetText(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        if (x0 == 0) goto B22;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B21:
        return;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetupFilmImage(Texture2D filmTexture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (x0 == 0) goto B7;
        // cmp w21, #0
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B7:
        UnresolvedCall();
    }

    private UniTask SetupPhotoAsync()
    {
        // Async MoveNext: 1108 bytes, 62 blocks, 21 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.MysekaiInfoUtility.GetSettingPhotoSeq x1
        // Async call: Sekai.Mysekai.MysekaiPhotoAlbumUtility.GetCacheOrDownloadPhotoThumbnailTexture x1
        // Async call: Sekai.UIPartsPhotoFramePreview.Hide x1
        // Async call: Sekai.UIPartsPhotoFramePreview.Setup x1
        // Async call: Sekai.UIPartsPhotoFramePreview.Show x1
        // Async call: Sekai.UserDataManager.GetUserMysekaiPhoto x1
        // Generated implementations: 2, 1120 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SetupTapeImage(Sprite tapeSprite)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (x21 != 0) goto B18;
        goto B17;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (x21 == 0) goto B17;

    B18:
        // tst w0, #1
        // cmp w8, #1
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if (ArmCondition.LT) goto B16;

    B9:
        if (x20 == 0) goto B17;
        UnityEngine.UI.Image.set_sprite(/* … */);
        UnityEngine.UI.Image.set_type(/* … */);
        UnityEngine.Behaviour.set_enabled(/* … */);
        // cmp w23, w8
        if (ArmCondition.LT) goto B9;
        goto B16;

    B12:
        if (ArmCondition.LT) goto B16;

    B14:
        if (x20 == 0) goto B17;
        UnityEngine.UI.Image.set_sprite(/* … */);
        UnityEngine.UI.Image.set_type(/* … */);
        UnityEngine.Behaviour.set_enabled(/* … */);
        // cmp w23, w8
        if (ArmCondition.LT) goto B14;

    B16:
        return;

    B17:
        UnresolvedCall();
    }

}
