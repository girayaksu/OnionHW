using AutoMapper;
using OnionHW.Application.DTOClasses;
using OnionHW.WebApi.RequestModels.Categories;
using OnionHW.WebApi.ResponseModels.Categories;

namespace OnionHW.WebApi.MappingProfiles
{
    public class VmMappingProfile : Profile
    {
        public VmMappingProfile()
        {
            CreateMap<CreateCategoryRequestModel, CategoryDto>();
            CreateMap<UpdateCategoryRequestModel,CategoryDto>();
            CreateMap<CategoryDto, CategoryResponseModel>();
        }
    }
}
