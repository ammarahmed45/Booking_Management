using System;
using System.Collections.Generic;
using System.Text;

namespace BookIt.Application.Interface
{
    public interface IJwtService
    {
        Task<string> GenerateTokenAsync(string userId);
    }
}
