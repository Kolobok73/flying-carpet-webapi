using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetContracts.ViewModels;

public class PostViewModel
{
    public required string Id { get; set; }

    public required string PostName { get; set; }

    public required string PostType { get; set; }

    public double Salary { get; set; }
}
