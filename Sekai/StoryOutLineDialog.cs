// Sekai.StoryOutLineDialog
namespace Sekai;

class StoryOutLineDialog
{
    public StoryOutLineDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public static StoryOutLineDialog Create(Action onClickOK)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void Setup(StoryOutLineDialog.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B23;
        if (x0 == 0) goto B23;
        StoryFavorite.StoryFavoriteListCell.Setup(/* … */);
        if (x0 == 0) goto B23;
        StoryFavorite.StoryFavoriteListCell.HideOptions(/* … */);
        if (x0 == 0) goto B23;
        UI.CustomTextMesh.SetText(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B23;
        ScreenManager.GetLayerComponent<object>(/* … */);
        // cmp w21, #7
        if (x0 == 0) goto B16;
        if (ArmCondition.EQ) goto B20;
        // cmp w22, #8
        if (ArmCondition.EQ) goto B20;
        if (x8 == 0) goto B18;
        goto B19;

    B16:
        if (ArmCondition.EQ) goto B20;
        // cmp w22, #8
        if (ArmCondition.EQ) goto B20;

    B18:

    B19:
        System.String.op_Equality(/* … */);

    B20:
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        TailCall(UnityEngine.GameObject.SetActive);

    B23:
        UnresolvedCall();
    }

}
