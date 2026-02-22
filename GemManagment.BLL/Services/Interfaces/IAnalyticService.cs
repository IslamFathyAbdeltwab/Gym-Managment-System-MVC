using GymManagment.BLL.ViewModels.AnalyticsViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.BLL.Services.Interfaces
{
    public interface IAnalyticService
    {
        AnalyticsViewModel Get();
    }
}
