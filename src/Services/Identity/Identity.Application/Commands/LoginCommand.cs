using MediatR;
using Identity.Application.DTOs;
using Shared.Common.Application;

namespace Identity.Application.Commands;

public record LoginCommand(
    string Email,
    string Password
) : IRequest<Result<AuthResponseDto>>;
