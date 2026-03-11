using AutoMapper;
using GabrielasLibrary.Entities;
using LibraryApi.DTO;

namespace LibraryApi.Profiles;

public class BookProfile : Profile
{
    public BookProfile() 
    {
        CreateMap<BookDto, Book>().ReverseMap();
        CreateMap<BookForCreationDto, Book>().ReverseMap();
        CreateMap<BookForCreationDto, BookDto>().ReverseMap();
    }
}
