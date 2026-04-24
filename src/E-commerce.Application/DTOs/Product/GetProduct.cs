using E_commerce.Application.DTOs.Category;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.Application.DTOs.Product;

public class GetProduct : BaseProductDto
{
    public Guid Id { get; set; }

    public GetCategory? Category { get; set; }
}
