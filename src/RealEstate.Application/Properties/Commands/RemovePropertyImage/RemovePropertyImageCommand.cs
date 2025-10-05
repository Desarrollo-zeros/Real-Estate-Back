using MediatR;
using RealEstate.Application.Common.Models;

namespace RealEstate.Application.Properties.Commands.RemovePropertyImage;

public record RemovePropertyImageCommand(string Id, string ImageId) : IRequest<Result>;
