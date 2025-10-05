using MediatR;
using RealEstate.Application.Common.Models;
using RealEstate.Application.DTOs;

namespace RealEstate.Application.Auth.Queries.GetUserByEmail;

public record GetUserByEmailQuery(string Email) : IRequest<Result<UserDto>>;
