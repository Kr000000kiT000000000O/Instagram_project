using AutoMapper;
using JsonSeedingDatasetsExam.DTOs;
using JsonSeedingDatasetsExam.Models;

namespace JsonSeedingDatasetsExam.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {

        CreateMap<User, UserDto>().ReverseMap();
        CreateMap<User, UserDetailDto>()
            .ForMember(dest => dest.PostCount, opt => opt.MapFrom(src => src.Posts.Count))
            .ForMember(dest => dest.FollowerCount, opt => opt.MapFrom(src => src.Followers.Count))
            .ForMember(dest => dest.FollowingCount, opt => opt.MapFrom(src => src.Following.Count));

    
        CreateMap<Post, PostDto>().ReverseMap();
        CreateMap<Post, PostDetailDto>()
            .ForMember(dest => dest.User, opt => opt.MapFrom(src => src.User));

      
        CreateMap<Message, MessageDto>().ReverseMap();
        CreateMap<Message, MessageDetailDto>()
            .ForMember(dest => dest.Sender, opt => opt.MapFrom(src => src.Sender))
            .ForMember(dest => dest.Receiver, opt => opt.MapFrom(src => src.Receiver));

 
        CreateMap<Follower, FollowerDto>().ReverseMap();
        CreateMap<Follower, FollowerDetailDto>()
            .ForMember(dest => dest.FollowerUser, opt => opt.MapFrom(src => src.FollowerUser))
            .ForMember(dest => dest.FollowingUser, opt => opt.MapFrom(src => src.FollowingUser));
    }
}
