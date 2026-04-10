using TestPJ.Configuration.Dto;
using System.Threading.Tasks;

namespace TestPJ.Configuration;

public interface IConfigurationAppService
{
    Task ChangeUiTheme(ChangeUiThemeInput input);
}
