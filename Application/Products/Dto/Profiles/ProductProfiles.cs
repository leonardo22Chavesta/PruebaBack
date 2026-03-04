using AutoMapper;
using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Products.Dto.Profiles
{
    public class ProductProfiles : Profile
    {
        public ProductProfiles() {
            CreateMap<Product, ProductDto>().ReverseMap();
            CreateMap<Product, SaveProductDto>().ReverseMap();
        }
    }
}
