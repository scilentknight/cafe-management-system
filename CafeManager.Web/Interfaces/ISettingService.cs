using System.Collections.Generic;
using System.Threading.Tasks;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Interfaces;

public interface ISettingService
{
    Task<IEnumerable<SettingViewModel>> GetAllSettingsAsync();
    Task<bool> UpdateSettingAsync(SettingViewModel model);
}
