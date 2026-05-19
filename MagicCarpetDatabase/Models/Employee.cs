using AutoMapper;
using MagicCarpetContracts.DataModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetDatabase.Models;

[AutoMap(typeof(EmployeeDataModel), ReverseMap = true)]
public class Employee
{
    public required string Id { get; set; }

    public required string FIO { get; set; }

    public string Email { get; set; }

    public string PostId { get; set; }

    public DateTime BirthDate { get; set; }

    public DateTime EmploymentDate { get; set; }

    public bool IsDeleted { get; set; }
    [NotMapped]
    public Post? Post { get; set; }
    [ForeignKey("EmployeeId")]
    public List<Salary>? Salaries { get; set; }
    [ForeignKey("EmployeeId")]
    public List<Sale>? Sales { get; set; }
    public Employee AddPost(Post? post)
    {
        Post = post;
        return this;
    }
}
