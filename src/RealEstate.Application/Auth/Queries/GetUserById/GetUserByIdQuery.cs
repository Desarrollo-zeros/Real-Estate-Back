using MediatR;
using RealEstate.Application.Common.Models;
using RealEstate.Application.DTOs;

namespace RealEstate.Application.Auth.Queries.GetUserById;

public record GetUserByIdQuery(string UserId) : IRequest<Result<UserDto>>;
