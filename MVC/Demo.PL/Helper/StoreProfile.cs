using AutoMapper;
using Demo.PL.ViewModels;

namespace Demo.PL.Helper
{
    public class StoreProfile : Profile
    {
        public StoreProfile()
        {
            #region Store View Model Maps
            CreateMap<Category, CategoryViewModel>().ReverseMap();
            CreateMap<Product, ProductViewModel>()
                .ForMember(viewModel => viewModel.CategoryName, option => option.MapFrom(product => product.Category.Name));
            CreateMap<ProductViewModel, Product>()
                .ForMember(product => product.Category, option => option.Ignore());
            #endregion
        }
    }
}
