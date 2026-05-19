using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetContracts.BindingModels;

public class PostBindingModel
{
    public string? Id { get; set; }

    public string? PostId => Id;

    public string? PostName { get; set; }

    public string? PostType { get; set; }

    public double Salary { get; set; }
}
