// Sekai.DeleteBookMarkDialog
namespace Sekai;

class DeleteBookMarkDialog
{
    public DeleteBookMarkDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public void Setup(UserStoryEpisodeBookmark userStoryEpisodeBookmark)
    {
        // Generated implementations: 1, 140 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        // cmp w0, #0
        if (x21 == 0) goto B11;
        // cmp w8, #0x15
        if (ArmCondition.LT) goto B6;
        Extensions.StringExtensions.EllipsisUnder(/* … */);

    B6:
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        if (w8 == 0) goto B13;
        UnresolvedCall();
        if (x22 == 0) goto B11;
        UI.CustomTextMesh.SetWordingText(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        BookMarkUtility.GetCacheOrDownloadThumbnailTexture(/* … */);
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
    }

    public override bool get_EnableBlur()
    {
        return Result();
    }

}
