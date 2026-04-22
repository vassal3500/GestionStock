using AutoMapper;
using Core.Entities;
using Service.DTO;

namespace Service.Common.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Article mappings
            CreateMap<Article, ArticleDto>()
                .ForMember(dest => dest.EstEnAlerte, opt => opt.MapFrom(src => src.EstEnAlerteStock()))
                .ForMember(dest => dest.EstEnRupture, opt => opt.MapFrom(src => src.EstEnRupture()))
                .ForMember(dest => dest.ValeurStock, opt => opt.MapFrom(src => src.GetValeurStock()))
                .ForMember(dest => dest.Marge, opt => opt.MapFrom(src => src.GetMarge()))
                .ForMember(dest => dest.CategorieNom, opt => opt.MapFrom(src => src.Categorie != null ? src.Categorie.Nom : null))
                .ForMember(dest => dest.FournisseurNom, opt => opt.MapFrom(src => src.Fournisseur != null ? src.Fournisseur.Nom : null));

            CreateMap<ArticleCreateDto, Article>();
            CreateMap<ArticleUpdateDto, Article>();

            // Categorie mappings
            CreateMap<Categorie, CategorieDto>()
                .ForMember(dest => dest.NombreArticles, opt => opt.MapFrom(src => src.Articles != null ? src.Articles.Count : 0));
            CreateMap<CategorieCreateDto, Categorie>();
            CreateMap<CategorieUpdateDto, Categorie>();

            // MouvementStock mappings
            CreateMap<MouvementStock, MouvementStockDto>()
                .ForMember(dest => dest.ArticleCode, opt => opt.MapFrom(src => src.Article != null ? src.Article.Code : null))
                .ForMember(dest => dest.ArticleNom, opt => opt.MapFrom(src => src.Article != null ? src.Article.Nom : null));
            CreateMap<MouvementStockCreateDto, MouvementStock>();

            // StockAlerte mappings
            CreateMap<StockAlerte, StockAlerteDto>()
                .ForMember(dest => dest.ArticleCode, opt => opt.MapFrom(src => src.Article != null ? src.Article.Code : null))
                .ForMember(dest => dest.ArticleNom, opt => opt.MapFrom(src => src.Article != null ? src.Article.Nom : null));
        }
    }
}
