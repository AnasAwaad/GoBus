using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Auth;
public record TokenUserDto(string Id,string FirstName,string LastName,string Email);