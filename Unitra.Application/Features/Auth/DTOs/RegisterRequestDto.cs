using System;
using System.Collections.Generic;
using System.Text;

namespace Unitra.Application.Features.Auth.DTOs
{
    public sealed record RegisterRequestDto(
        string FullName,
        string Email,
        string PhoneNumber,
        string Password,
        string Role);
}
