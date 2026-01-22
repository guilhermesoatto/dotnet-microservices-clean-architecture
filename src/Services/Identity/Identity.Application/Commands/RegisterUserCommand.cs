using MediatR;
using Identity.Application.DTOs;
using Shared.Common.Application;

namespace Identity.Application.Commands;

public record RegisterUserCommand(
    string Email,
    string Password,
    string FirstName,
    string LastName
) : IRequest<Result<AuthResponseDto>>;
