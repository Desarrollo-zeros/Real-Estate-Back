using MediatR;
using RealEstate.Application.Common.Models;

namespace RealEstate.Application.Properties.Commands.AddPropertyImage;

public record AddPropertyImageCommand(
    string Id,
    string File,
    bool Enabled = false
) : IRequest<Result<string>>;
