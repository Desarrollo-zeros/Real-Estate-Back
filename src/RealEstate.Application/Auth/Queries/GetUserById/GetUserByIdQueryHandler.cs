using AutoMapper;
using MediatR;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.Common.Models;
using RealEstate.Application.DTOs;

namespace RealEstate.Application.Auth.Queries.GetUserById;

public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, Result<UserDto>>
{
    private readonly IUserReadRepository _userRepository;
    private readonly IMapper _mapper;

    public GetUserByIdQueryHandler(IUserReadRepository userRepository, IMapper mapper)
    {
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<Result<UserDto>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
            if (user == null)
                return Result.Failure<UserDto>("User not found");

            var userDto = _mapper.Map<UserDto>(user);
            return Result.Success(userDto);
        }
        catch (Exception ex)
        {
            return Result.Failure<UserDto>($"Failed to retrieve user: {ex.Message}");
        }
    }
}
