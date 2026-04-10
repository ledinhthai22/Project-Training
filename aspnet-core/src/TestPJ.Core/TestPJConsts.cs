using TestPJ.Debugging;

namespace TestPJ;

public class TestPJConst
{
    public const string LocalizationSourceName = "TestPJ";

    public const string ConnectionStringName = "Default";

    public const bool MultiTenancyEnabled = true;


    /// <summary>
    /// Default pass phrase for SimpleStringCipher decrypt/encrypt operations
    /// </summary>
    public static readonly string DefaultPassPhrase =
        DebugHelper.IsDebug ? "gsKxGZ012HLL3MI5" : "c705620432624feb93d5b7c5e2d04bf9";
}
