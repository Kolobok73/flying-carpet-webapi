using MagicCarpetContracts.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetContracts.StoragesContracts;

public interface IAgencyStorageContract
{
    List<AgencyDataModel> GetList();
    AgencyDataModel GetElementById(string id);
    void AddElement(AgencyDataModel agencyDataModel);
    void UpdElement(AgencyDataModel agencyDataModel);
    void DelElement(string id);
    bool CheckComponents(SaleDataModel saleDataModel);
}
