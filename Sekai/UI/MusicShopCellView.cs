// Sekai.UI.MusicShopCellView
namespace Sekai.UI;

class MusicShopCellView
{
    public MusicShopCellView()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B6;

    B5:
        TailCall(UnityEngine.MonoBehaviour..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B6:
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;
    }

    private void OnDestroy()
    {
        TailCall(Unresolved);
    }

    private void OnDisable()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.UITextureLoader.Unload);

    B2:
        UnresolvedCall();
    }

    private void OnEnable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (w8 == 0) goto B9;
        if (w8 == 0) goto B10;

    B5:
        if (w8 == 0) goto B11;

    B6:
        if (x19 == 0) goto B12;

    B7:
        TailCall(Sekai.UI.UITextureLoader.Load);

    B8:
        return;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B11:
        UnresolvedCall();
        if (x19 != 0) goto B7;

    B12:
        UnresolvedCall();
    }

    private void SetDifficultyInfo(MasterMusicDifficultyModel musicDifficulty)
    {
        if (x1 == 0) goto B4;
        if (x0 == 0) goto B6;
        UIPartsMusicDifficultyPlayLevel.Setup(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.UIPartsMusicDifficulty.Show);

    B4:
        if (x0 == 0) goto B6;
        TailCall(Sekai.UIPartsMusicDifficulty.Hide);

    B6:
        UnresolvedCall();
    }

    private void SetInfoView(MusicShopCellView.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B14;
        if (w8 == 0) goto B15;
        if (w8 == 0) goto B12;

    B15:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w8 == 0) goto B8;
        if (x21 != 0) goto B16;
        goto B14;

    B8:
        if (x21 == 0) goto B14;

    B16:
        UnresolvedCall();
        if (x20 == 0) goto B14;
        UI.UIPartsIconInfoView.SetInfoText(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.GameObject.SetActive);

    B12:
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.GameObject.SetActive);

    B14:
        UnresolvedCall();
    }

    public void Setup(MusicShopCellView.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;

    B4:
        if (w8 == 0) goto B16;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B6:
        if (x20 == 0) goto B35;
        if (w8 == 0) goto B19;
        if (w8 == 0) goto B20;

    B9:
        if (w8 == 0) goto B21;

    B10:
        if (x21 != 0) goto B22;
        goto B35;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B13:
        if (x20 == 0) goto B35;
        if (x0 == 0) goto B35;
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B17:
        if (x20 != 0) goto B23;
        goto B35;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B21:
        UnresolvedCall();
        if (x21 == 0) goto B35;

    B22:
        UI.UITextureLoader.Load(/* … */);

    B23:
        if (x0 == 0) goto B35;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B35;
        _ = MasterMusicModel.Title;
        if (x21 == 0) goto B35;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B35;
        UIPartsMVIconGroup.Setup(/* … */);
        if (x0 == 0) goto B35;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UI.MusicShopCellView.SetInfoView(/* … */);
        if (x0 == 0) goto B35;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x1 == 0) goto B33;
        if (x0 == 0) goto B35;
        UIPartsMusicDifficultyPlayLevel.Setup(/* … */);
        if (x0 == 0) goto B35;
        TailCall(Sekai.UIPartsMusicDifficulty.Show);

    B33:
        if (x0 == 0) goto B35;
        TailCall(Sekai.UIPartsMusicDifficulty.Hide);

    B35:
        UnresolvedCall();
    }

    public CustomButton get_Button()
    {
        return Result();
    }

    public Texture2D get_ImageTexture()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B5;
        // cmp x10, x9
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

}
