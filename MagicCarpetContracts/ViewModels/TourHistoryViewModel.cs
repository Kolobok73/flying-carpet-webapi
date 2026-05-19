using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetContracts.ViewModels;

public class TourHistoryViewModel
{
    public required string TourName { get; set; }

    public double OldPrice { get; set; }

    public DateTime ChangeDate { get; set; }
}
