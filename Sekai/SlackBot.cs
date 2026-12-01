// Sekai.SlackBot
namespace Sekai;

class SlackBot
{
    public SlackBot()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void PostCsv(byte[] csvBytes, string message, string filename, Action<string> onSuccess, Action<string> onError)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x22 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B8;

    B6:
        if (x8 == 0) goto B8;
        SlackBot.PostFileRoutine(/* … */);
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B8:
        return;
    }

    public void PostCsv(string token, string channelIdOrName, byte[] csvBytes, string message, string filename, Action<string> onSuccess, Action<string> onError)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B5;
        if (x8 == 0) goto B5;
        SlackBot.PostFileRoutine(/* … */);
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B5:
        return;
    }

    private IEnumerator PostFileRoutine(string token, string channelIdOrName, string fileExtension, string mimeType, byte[] bytes, string message, string filename, Action<string> onSuccess, Action<string> onError)
    {
        // Generated implementations: 6, 592 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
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
        return Result();
    }

    public void PostMessage(string message, Action<string> onSuccess, Action<string> onError)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        SlackBot.PostMessageRoutine(/* … */);
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);
    }

    public void PostMessage(string token, string channelIdOrName, string message, Action<string> onSuccess, Action<string> onError)
    {
        SlackBot.PostMessageRoutine(/* … */);
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);
    }

    private IEnumerator PostMessageRoutine(string token, string channelIdOrName, string message, Action<string> onSuccess, Action<string> onError)
    {
        // Generated implementations: 6, 460 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private IEnumerator PostRoutine(string uri, WWWForm form, Action<string> onSuccess, Action<string> onError)
    {
        // Generated implementations: 6, 764 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void PostSnippet(string content, string message, string filename, string title, Action<string> onSuccess, Action<string> onError)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        SlackBot.PostSnippetRoutine(/* … */);
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);
    }

    public void PostSnippet(string token, string channelIdOrName, string content, string message, string filename, string title, Action<string> onSuccess, Action<string> onError)
    {
        SlackBot.PostSnippetRoutine(/* … */);
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);
    }

    private IEnumerator PostSnippetRoutine(string token, string channelIdOrName, string content, string message, string filename, string title, Action<string> onSuccess, Action<string> onError)
    {
        // Generated implementations: 6, 664 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void PostTexture(Texture2D texture, string message, string filename, Action<string> onSuccess, Action<string> onError)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        UnityEngine.ImageConversion.EncodeToPNG(/* … */);
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.ImageConversion.EncodeToPNG(/* … */);
        if (x0 == 0) goto B8;

    B6:
        if (x8 == 0) goto B8;
        SlackBot.PostFileRoutine(/* … */);
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B8:
        return;
    }

    public void PostTexture(string token, string channelIdOrName, Texture2D texture, string message, string filename, Action<string> onSuccess, Action<string> onError)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.ImageConversion.EncodeToPNG(/* … */);
        if (x0 == 0) goto B5;
        if (x8 == 0) goto B5;
        SlackBot.PostFileRoutine(/* … */);
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B5:
        return;
    }

    public void PostTxt(byte[] txtBytes, string message, string filename, Action<string> onSuccess, Action<string> onError)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x22 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B8;

    B6:
        if (x8 == 0) goto B8;
        SlackBot.PostFileRoutine(/* … */);
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B8:
        return;
    }

    public void PostTxt(string token, string channelIdOrName, byte[] csvBytes, string message, string filename, Action<string> onSuccess, Action<string> onError)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B5;
        if (x8 == 0) goto B5;
        SlackBot.PostFileRoutine(/* … */);
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B5:
        return;
    }

    public static SlackBot get_Instance()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x19 == 0) goto B9;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

}
