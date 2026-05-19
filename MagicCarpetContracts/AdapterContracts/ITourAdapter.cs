using MagicCarpetContracts.AdapterContracts.OperationResponses;
using MagicCarpetContracts.BindingModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetContracts.AdapterContracts;

public interface ITourAdapter
{
    TourOperationResponse GetList(bool includeDeleted);

    TourOperationResponse GetHistory(string id);

    TourOperationResponse GetElement(string data);

    TourOperationResponse RegisterTour(TourBindingModel tourModel);

    TourOperationResponse ChangeTourInfo(TourBindingModel tourModel);

    TourOperationResponse RemoveTour(string id);
}
