using TestPJ.Debugging;

namespace TestPJ;

public class TestPJConsts
{
    public const string LocalizationSourceName = "TestPJ";

    public const string ConnectionStringName = "Default";

    public const bool MultiTenancyEnabled = true;


    /// <summary>
    /// Default pass phrase for SimpleStringCipher decrypt/encrypt operations
    /// </summary>
    public static readonly string DefaultPassPhrase =
        DebugHelper.IsDebug ? "gsKxGZ012HLL3MI5" : "cecafc697ce24bcab987ddda355c6cef";
}
