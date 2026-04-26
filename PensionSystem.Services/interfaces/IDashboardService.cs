using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PensionSystem.Domain.Dtos;
public interface IDashboardService
{
    Task<DashboardSummaryDto> GetSummaryAsync();
}