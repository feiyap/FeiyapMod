namespace FeiyapCArk.Core.Content;

public static class AllContentRegistrar
{
    private static bool _done;

    public static void RegisterAll()
    {
        if (_done) return;
        _done = true;

        CommonContentRegistrar.RegisterAll();
        RemiliaContentRegistrar.RegisterAll();
        BossTenshiRegistrar.RegisterAll();
        TenshiCharRegistrar.RegisterAll();
        ReimuContentRegistrar.RegisterAll();
        PatchouliContentRegistrar.RegisterAll();
    }
}
